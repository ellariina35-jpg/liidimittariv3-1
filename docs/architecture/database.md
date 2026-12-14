[ Blazor UI Component (.razor) ]
              │ calls methods like GetCustomerAsync()
              ▼
     [ CustomerStore ]
              │ calls LINQ / EF Core
              ▼
       [ AppDbContext ]
              │ translates C# to SQL
              ▼
       [ SQLite database file ]

CustomerStore uses EF Core to persist customers, contacts and status history. Local development defaults to `local_dev.db`; Azure App Service defaults to `HOME/data/minicrm/customers.db`. The app applies EF Core SQLite migrations at startup. `ConnectionStrings:DefaultConnection` can override the SQLite location.

See the README's Data and deployment section for the one-time upgrade of pre-migration databases, persistent storage prerequisites, SQLite filesystem limitations and backups.
