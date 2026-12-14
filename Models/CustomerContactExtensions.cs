namespace liidimittari.Models;

public static class CustomerContactExtensions
{
    extension(CustomerContact customerContact)
    {
        public CustomerContact CloneForStorePersistence() =>
            new()
            {
                Id = customerContact.Id,
                Name = customerContact.Name,
                Title = customerContact.Title,
                Email = customerContact.Email,
                PhoneNumbers = customerContact.PhoneNumbers.ToList()
            };
    }
}
