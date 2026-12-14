using liidimittari.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TestContext = Xunit.TestContext;

namespace MiniCRMTests;

public class CustomerMigrationTests
{
    [Fact]
    public async Task Upgrade_PreservesCustomersAndRelatedData_AndBackfillsCreationTime()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync(cancellationToken);
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync("20261112124719_InitialCreate", cancellationToken);

        var customerId = Guid.NewGuid();
        var contactId = Guid.NewGuid();
        var updateId = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO Customers (Id, CustomerName, City, Revenue, ProcessStatus) VALUES ({customerId}, {"Existing"}, {"Helsinki"}, {"1200.0"}, {1})", cancellationToken);
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO CustomerContact (Id, Name, Title, Email, PhoneNumbers, CustomerId) VALUES ({contactId}, {"Contact"}, {"Manager"}, {"contact@example.com"}, {"[]"}, {customerId})", cancellationToken);
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO CustomerStatusUpdate (Id, CreatedAt, Status, Note, CreatedBy, NeedsAction, CustomerId) VALUES ({updateId}, {"2026-01-02 12:00:00"}, {1}, {"Existing note"}, {"User"}, {false}, {customerId})", cancellationToken);

        var beforeMigration = DateTime.UtcNow.AddSeconds(-1);
        await db.Database.MigrateAsync(cancellationToken);
        var afterMigration = DateTime.UtcNow;

        var customer = await db.Customers.Include(c => c.Contacts).Include(c => c.StatusUpdates).SingleAsync(cancellationToken);
        Assert.Equal(customerId, customer.Id);
        Assert.Equal("Existing", customer.CustomerName);
        Assert.Equal("Helsinki", customer.City);
        Assert.Equal(1200m, customer.Revenue);
        Assert.Equal("Unknown", customer.CreatedBy);
        Assert.InRange(customer.CreatedAt, beforeMigration, afterMigration);
        Assert.Equal(contactId, Assert.Single(customer.Contacts).Id);
        Assert.Equal("Existing note", Assert.Single(customer.StatusUpdates).Note);

        db.Customers.Add(new Customer { Id = Guid.NewGuid(), CustomerName = "New" });
        await db.SaveChangesAsync(cancellationToken);
        Assert.Equal(2, await db.Customers.CountAsync(cancellationToken));

        await using var check = connection.CreateCommand();
        check.CommandText = "PRAGMA foreign_key_check";
        await using var reader = await check.ExecuteReaderAsync(cancellationToken);
        Assert.False(await reader.ReadAsync(cancellationToken));
    }

    [Fact]
    public async Task Migrate_CreatesNewDatabase()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync(cancellationToken);
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var db = new AppDbContext(options);

        await db.Database.MigrateAsync(cancellationToken);
        db.Customers.Add(new Customer { Id = Guid.NewGuid(), CustomerName = "New" });
        await db.SaveChangesAsync(cancellationToken);

        Assert.Equal("New", (await db.Customers.SingleAsync(cancellationToken)).CustomerName);
        Assert.Empty(await db.Database.GetPendingMigrationsAsync(cancellationToken));
    }
}
