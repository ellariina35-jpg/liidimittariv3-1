using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using liidimittari.Models;
using liidimittari.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MiniCRMTests;

public class CustomerLogicAndSecurityTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;

    public CustomerLogicAndSecurityTests()
    {
        // Real relational SQLite in-memory DB (stays alive while _connection is open)
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
    }

    [Fact]
    public async Task SearchAndFilter_ReturnsMatchingCustomersOnly()
    {
        // Arrange
        _db.Customers.AddRange(
            new Customer { Id = Guid.NewGuid(), CustomerName = "Example Company A", City = "Test City A", Revenue = 12000m, ProcessStatus = CustomerProcessStatus.OfferMade },
            new Customer { Id = Guid.NewGuid(), CustomerName = "Example Company B", City = "Test City B", Revenue = 8500m, ProcessStatus = CustomerProcessStatus.Contacted }
        );
        await _db.SaveChangesAsync();

        // Act
        var matches = await _db.Customers
            .Where(c => c.CustomerName.Contains("Example") && c.ProcessStatus == CustomerProcessStatus.OfferMade)
            .ToListAsync();

        // Assert
        Assert.Single(matches);
        Assert.Equal("Test City A", matches[0].City);
        Assert.Equal(12000m, matches[0].Revenue);
    }

    [Fact]
    public async Task TryAddFromFormAsync_PersistsCreatorAndCreationTime()
    {
        var factory = new TestDbContextFactory(
            new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
        var store = new CustomerStore(factory);
        var beforeSave = DateTime.UtcNow;

        var added = await store.TryAddFromFormAsync(new Customer
        {
            CustomerName = "Example Created Company",
            City = "Test City",
            ContactName = "Test Contact",
            ContactPhone = "0401234567",
            CreatedBy = "creator@example.com"
        });

        Assert.True(added);
        var customer = Assert.Single(await store.GetAllAsync());

        Assert.Equal("creator@example.com", customer.CreatedBy);
        Assert.InRange(customer.CreatedAt, beforeSave, DateTime.UtcNow);
    }

    [Fact]
    public void SortCustomers_OrdersByNameCreationCompanyAndStatus()
    {
        var annaAtZeta = new Customer
        {
            Id = Guid.NewGuid(),
            CustomerName = "Zeta Company",
            ContactName = "Anna",
            CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            ProcessStatus = CustomerProcessStatus.Contacted
        };
        var zoeAtAcme = new Customer
        {
            Id = Guid.NewGuid(),
            CustomerName = "Acme Company",
            ContactName = "Zoe",
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            ProcessStatus = CustomerProcessStatus.NotContacted
        };
        var mikaAtBeta = new Customer
        {
            Id = Guid.NewGuid(),
            CustomerName = "Beta Company",
            ContactName = "Mika",
            CreatedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
            ProcessStatus = CustomerProcessStatus.OfferMade
        };
        var customers = new[] { annaAtZeta, zoeAtAcme, mikaAtBeta };
        var culture = CultureInfo.GetCultureInfo("en-US");

        Assert.Equal(
            new[] { annaAtZeta.Id, mikaAtBeta.Id, zoeAtAcme.Id },
            CustomerStore.SortCustomers(customers, CustomerSortOption.Name, culture).Select(customer => customer.Id));
        Assert.Equal(
            new[] { zoeAtAcme.Id, mikaAtBeta.Id, annaAtZeta.Id },
            CustomerStore.SortCustomers(customers, CustomerSortOption.Company, culture).Select(customer => customer.Id));
        Assert.Equal(
            new[] { mikaAtBeta.Id, annaAtZeta.Id, zoeAtAcme.Id },
            CustomerStore.SortCustomers(customers, CustomerSortOption.CreatedAt, culture).Select(customer => customer.Id));
        Assert.Equal(
            new[] { zoeAtAcme.Id, annaAtZeta.Id, mikaAtBeta.Id },
            CustomerStore.SortCustomers(customers, CustomerSortOption.Status, culture).Select(customer => customer.Id));
    }

    [Fact]
    public async Task StatusUpdate_RecordsCreatedByAuditAndUpdatesCustomerStage()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var customer = new Customer
        {
            Id = customerId,
            CustomerName = "Example Audit Company",
            Revenue = 5000m,
            ProcessStatus = CustomerProcessStatus.NotContacted
        };
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        // Act
        customer.ProcessStatus = CustomerProcessStatus.SaleCompletedWon;
        customer.StatusUpdates.Add(new CustomerStatusUpdate
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            Status = CustomerProcessStatus.SaleCompletedWon,
            Note = "Deal signed",
            NeedsAction = false,
            CreatedBy = "testuser@example.com"
        });
        await _db.SaveChangesAsync();

        // Assert
        var savedCustomer = await _db.Customers
            .Include(saved => saved.StatusUpdates)
            .SingleAsync(saved => saved.Id == customerId);
        var auditEntry = Assert.Single(savedCustomer.StatusUpdates);

        Assert.Equal(CustomerProcessStatus.SaleCompletedWon, savedCustomer.ProcessStatus);
        Assert.Equal("testuser@example.com", auditEntry.CreatedBy);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("wrong-key-123", false)]
    [InlineData("valid-secret-key", true)]
    public void ApiKeyValidation_RejectsMissingOrInvalidKeys(string? providedKey, bool expectedValid)
    {
        const string configuredKey = "valid-secret-key";

        bool isValid = !string.IsNullOrEmpty(providedKey) &&
                       CryptographicOperations.FixedTimeEquals(
                           Encoding.UTF8.GetBytes(providedKey),
                           Encoding.UTF8.GetBytes(configuredKey));

        Assert.Equal(expectedValid, isValid);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(CreateDbContext());
        }
    }
}