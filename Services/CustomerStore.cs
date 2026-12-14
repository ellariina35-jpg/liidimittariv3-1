using System.ComponentModel.DataAnnotations;
using System.Globalization;
using liidimittari.Models;
using Microsoft.EntityFrameworkCore;

namespace liidimittari.Services;

public enum CustomerSortOption
{
    Name,
    Company,
    CreatedAt,
    Status
}

public sealed class CustomerStore(IDbContextFactory<AppDbContext> factory)
{
    public async Task<List<Customer>> GetAllAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Customers
            .AsNoTracking()
            .Include(customer => customer.Contacts)
            .Include(customer => customer.StatusUpdates)
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Customers
            .AsNoTracking()
            .Include(customer => customer.Contacts)
            .Include(customer => customer.StatusUpdates)
            .FirstOrDefaultAsync(customer => customer.Id == id);
    }

    public async Task<bool> TryAddFromFormAsync(Customer draft)
    {
        if (string.IsNullOrWhiteSpace(draft.CustomerName) ||
            string.IsNullOrWhiteSpace(draft.ContactName) ||
            string.IsNullOrWhiteSpace(draft.City))
        {
            return false;
        }

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = draft.CreatedBy.Trim(),
            CustomerName = draft.CustomerName.Trim(),
            City = draft.City.Trim(),
            Revenue = draft.Revenue,
            ContactName = draft.ContactName.Trim(),
            ContactTitle = draft.ContactTitle.Trim(),
            ContactEmail = draft.ContactEmail.Trim(),
            ContactPhone = draft.ContactPhone.Trim(),
            ProcessStatus = draft.ProcessStatus
        };

        if (!IsValid(customer))
        {
            return false;
        }

        await using var db = await factory.CreateDbContextAsync();
        await db.Customers.AddAsync(customer);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var customer = await db.Customers.FindAsync(id);
        if (customer is null)
        {
            return false;
        }

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
        return true;
    }

    private static bool IsValid(Customer customer) =>
        Validator.TryValidateObject(customer, new ValidationContext(customer), null, true) &&
        customer.Contacts.All(c =>
            Validator.TryValidateObject(c, new ValidationContext(c), null, true) &&
            c.PhoneNumbers.All(PhoneNumberRules.IsValid)) &&
        customer.StatusUpdates.All(s => Validator.TryValidateObject(s, new ValidationContext(s), null, true));

    public async Task<bool> UpdateAsync(Customer updated)
    {
        if (!IsValid(updated))
        {
            return false;
        }

        await using var db = await factory.CreateDbContextAsync();
        var existing = await db.Customers
            .Include(customer => customer.Contacts)
            .Include(customer => customer.StatusUpdates)
            .FirstOrDefaultAsync(customer => customer.Id == updated.Id);

        if (existing is null || !existing.ProcessStatus.CanTransitionTo(updated.ProcessStatus))
        {
            return false;
        }

        existing.CustomerName = updated.CustomerName.Trim();
        existing.City = updated.City.Trim();
        existing.Revenue = updated.Revenue;
        existing.ProcessStatus = updated.ProcessStatus;

        foreach (var contact in existing.Contacts.ToList())
        {
            var updatedContact = updated.Contacts.FirstOrDefault(candidate => candidate.Id == contact.Id);
            if (updatedContact is null)
            {
                existing.Contacts.Remove(contact);
                continue;
            }

            contact.Name = updatedContact.Name;
            contact.Title = updatedContact.Title;
            contact.Email = updatedContact.Email;
            contact.PhoneNumbers = updatedContact.PhoneNumbers.ToList();
        }

        foreach (var contact in updated.Contacts.Where(candidate =>
                     existing.Contacts.All(current => current.Id != candidate.Id)))
        {
            existing.Contacts.Add(contact.CloneForStorePersistence());
        }

        foreach (var statusUpdate in updated.StatusUpdates.Where(candidate =>
                     existing.StatusUpdates.All(current => current.Id != candidate.Id)))
        {
            existing.StatusUpdates.Add(new CustomerStatusUpdate
            {
                Id = statusUpdate.Id,
                CreatedAt = statusUpdate.CreatedAt,
                Status = statusUpdate.Status,
                Note = statusUpdate.Note,
                CreatedBy = statusUpdate.CreatedBy,
                NeedsAction = statusUpdate.NeedsAction
            });
        }

        await db.SaveChangesAsync();
        return true;
    }

    public static IEnumerable<Customer> SortCustomers(
        IEnumerable<Customer> customers,
        CustomerSortOption sortBy,
        CultureInfo culture)
    {
        var nameComparer = StringComparer.Create(culture, ignoreCase: true);

        return sortBy switch
        {
            CustomerSortOption.Name => customers
                .OrderBy(customer => customer.ContactName, nameComparer)
                .ThenBy(customer => customer.CustomerName, nameComparer),
            CustomerSortOption.CreatedAt => customers
                .OrderByDescending(customer => customer.CreatedAt)
                .ThenBy(customer => customer.CustomerName, nameComparer),
            CustomerSortOption.Status => customers
                .OrderBy(customer => customer.ProcessStatus)
                .ThenBy(customer => customer.CustomerName, nameComparer),
            _ => customers.OrderBy(customer => customer.CustomerName, nameComparer)
        };
    }

    public IEnumerable<Customer> Search(
        IEnumerable<Customer> customers,
        string searchText,
        Func<CustomerProcessStatus, string> getStatusDisplay)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return customers;
        }

        return customers.Where(customer =>
            customer.CustomerName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
            customer.CreatedBy.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
            customer.City.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
            customer.Revenue.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
            getStatusDisplay(customer.ProcessStatus).Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
            customer.Contacts.Any(contact =>
                contact.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                contact.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                contact.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                contact.PhoneNumbers.Any(phone => phone.Contains(searchText, StringComparison.OrdinalIgnoreCase))));
    }
}
