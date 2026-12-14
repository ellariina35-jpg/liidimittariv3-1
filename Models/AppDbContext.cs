using Microsoft.EntityFrameworkCore;

namespace liidimittari.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ids are generated in code, so EF must treat entities with a key as new when added.
        modelBuilder.Entity<Customer>().Property(customer => customer.Id).ValueGeneratedNever();
        modelBuilder.Entity<CustomerContact>().Property(contact => contact.Id).ValueGeneratedNever();
        modelBuilder.Entity<CustomerStatusUpdate>().Property(update => update.Id).ValueGeneratedNever();

        modelBuilder.Entity<Customer>()
            .HasMany(customer => customer.Contacts)
            .WithOne()
            .HasForeignKey("CustomerId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Customer>()
            .HasMany(customer => customer.StatusUpdates)
            .WithOne()
            .HasForeignKey("CustomerId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}