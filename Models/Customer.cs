using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace liidimittari.Models;

public sealed class Customer
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [MaxLength(200)]
    public string CreatedBy { get; set; } = "Unknown";
    [MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;
    [MaxLength(200)]
    public string City { get; set; } = string.Empty; // Paikkakunta
    public decimal Revenue { get; set; }                     // Liikevaihto
    public CustomerProcessStatus ProcessStatus { get; set; }

    public List<CustomerContact> Contacts { get; set; } = [];
    public List<CustomerStatusUpdate> StatusUpdates { get; set; } = [];

    [NotMapped]
    public string ContactName
    {
        get => Contacts.FirstOrDefault()?.Name ?? string.Empty;
        set => EnsurePrimaryContact().Name = value ?? string.Empty;
    }

    [NotMapped]
    public string ContactTitle
    {
        get => Contacts.FirstOrDefault()?.Title ?? string.Empty;
        set => EnsurePrimaryContact().Title = value ?? string.Empty;
    }

    [NotMapped]
    public string ContactEmail
    {
        get => Contacts.FirstOrDefault()?.Email ?? string.Empty;
        set => EnsurePrimaryContact().Email = value ?? string.Empty;
    }

    [NotMapped]
    public string ContactPhone
    {
        get => Contacts.FirstOrDefault()?.PhoneNumbers.FirstOrDefault() ?? string.Empty;
        set
        {
            var contact = EnsurePrimaryContact();
            if (contact.PhoneNumbers.Count == 0) contact.PhoneNumbers.Add(value ?? string.Empty);
            else contact.PhoneNumbers[0] = value ?? string.Empty;
        }
    }

    private CustomerContact EnsurePrimaryContact()
    {
        if (Contacts.Count == 0) Contacts.Add(new CustomerContact());
        return Contacts[0];
    }
}

public sealed class CustomerContact
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;
    public List<string> PhoneNumbers { get; set; } = [];
}

public sealed class CustomerStatusUpdate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public CustomerProcessStatus Status { get; set; }
    [MaxLength(1000)]
    public string Note { get; set; } = string.Empty;
    [MaxLength(200)]
    public string CreatedBy { get; set; } = string.Empty;
    public bool NeedsAction { get; set; }
}
