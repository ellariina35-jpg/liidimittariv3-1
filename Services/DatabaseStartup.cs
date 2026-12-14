using liidimittari.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace liidimittari.Services;

public static class DatabaseStartup
{
    public static string ResolveConnectionString(WebApplicationBuilder builder, bool isAppService)
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            if (isAppService)
            {
                connectionString = GetAppServiceConnectionString(builder.Environment.ContentRootPath);
            }
            else if (builder.Environment.IsDevelopment())
            {
                connectionString = "Data Source=local_dev.db";
            }
            else
            {
                throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection with an absolute SQLite database path.");
            }
        }

        var sqliteConnection = new SqliteConnectionStringBuilder(connectionString);
        if (sqliteConnection.Mode == SqliteOpenMode.Memory ||
            string.IsNullOrWhiteSpace(sqliteConnection.DataSource) ||
            string.Equals(sqliteConnection.DataSource, ":memory:", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The SQLite connection must use a file database, not a temporary or in-memory database.");
        }

        if ((isAppService || !builder.Environment.IsDevelopment()) &&
            !Path.IsPathFullyQualified(sqliteConnection.DataSource))
        {
            throw new InvalidOperationException("The production SQLite connection must use an absolute file path.");
        }

        return connectionString;
    }

    public static async Task InitializeAsync(WebApplication app, bool isAppService)
    {
        using var scope = app.Services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        await db.Database.OpenConnectionAsync();

        if (isAppService)
        {
            // WAL is not supported on App Service network filesystems.
            await using var command = db.Database.GetDbConnection().CreateCommand();
            command.CommandText = "PRAGMA journal_mode=DELETE;";
            var journalMode = (string?)await command.ExecuteScalarAsync();
            if (!string.Equals(journalMode, "delete", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Unable to set SQLite rollback journal mode; current mode is '{journalMode}'.");
            }
        }

        await using var tableCheck = db.Database.GetDbConnection().CreateCommand();
        tableCheck.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name IN ('Customers', 'CustomerContact', 'CustomerStatusUpdate')";
        if (Convert.ToInt32(await tableCheck.ExecuteScalarAsync()) > 0 &&
            !(await db.Database.GetAppliedMigrationsAsync()).Any())
        {
            throw new InvalidOperationException("This database predates EF migrations. Back it up and follow the existing database upgrade instructions in the README before starting the app.");
        }

        await db.Database.MigrateAsync();
    }

    private static string GetAppServiceConnectionString(string contentRootPath)
    {
        var home = Environment.GetEnvironmentVariable("HOME");
        if (string.IsNullOrWhiteSpace(home) || !Path.IsPathFullyQualified(home))
        {
            throw new InvalidOperationException("Azure App Service HOME must be an absolute path to persistent storage.");
        }

        var databasePath = Path.Combine(home, "data", "minicrm", "customers.db");
        var legacyPaths = new[]
        {
            Path.Combine(contentRootPath, "local_dev.db"),
            Path.Combine(Environment.CurrentDirectory, "local_dev.db"),
            Path.Combine(home, "site", "wwwroot", "local_dev.db")
        };
        if (!File.Exists(databasePath) && legacyPaths.Any(File.Exists))
        {
            throw new InvalidOperationException(
                "An existing local_dev.db was found. Back it up and follow the database upgrade and deployment instructions in the README before starting the app.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
        return new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();
    }
}
