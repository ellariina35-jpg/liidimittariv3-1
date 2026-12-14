# MiniCRM project plan and system overview

Last reviewed: 2026-11-16

## Purpose

MiniCRM (Liidimittari) is a small customer relationship management app for keeping customer and contact information together and tracking prospective sales through a defined pre-sales process. Its purpose is to give a team a shared, simple view of customer details, follow-up history, and pipeline progress.

This document describes what the app currently does, how its main pieces fit together, operational constraints to know before deployment, and work that remains. The **Current features** section describes behavior present in the code; items under **Next steps** are recommendations, not claims that those features already exist.

## Who it is for

- Staff who need to create and maintain customer records.
- Users who need to record sales-stage changes and follow-up actions.
- Operators maintaining the app and its database, including its Azure App Service deployment.

The app is currently a lightweight CRM, not a full sales automation or multi-tenant system.

## Current features

### Navigation and dashboard

- Home/dashboard, Customers, Add customer, and Summary pages.
- Dashboard totals for customers, active pipeline customers (stages 1-5), and status-history entries marked as needing action.
- English and Finnish user-interface text, with revenue and dates formatted for the selected language.

### Customer records

- Create, view, edit, and delete customers.
- Customer fields include name, city, revenue, and sales status.
- A customer can have multiple contacts. Each contact can include a name, title, email address, and multiple phone numbers.
- Customer name, city, and a primary contact name are required when creating a customer. Input and entity validation also enforce configured field limits.
- Customer search matches customer name, city, revenue text, displayed status, contact name, title, email, and phone numbers.

### Sales pipeline and activity history

There are **seven statuses total**. The first five are active pipeline stages; the last two are terminal outcomes (won or lost). The dashboard's active-pipeline count includes only those five in-progress stages. The statuses are:

1. Not contacted
2. Contacted
3. Demo completed
4. Offer made
5. Waiting for customer
6. Sale completed (won)
7. Declined (lost)

Status changes follow the transition rules in the application: normal progress moves forward one stage at a time; a customer may be marked declined from stages 2-5; won or declined are terminal stages. Saving a status change requires a note and creates a history entry with the time, status, note, user name when available, and a needs-action flag. Ordinary edits to customer details do not create a status-history entry.

The Summary page shows total customers, active-pipeline customers, won and lost counts, and counts for each status. The dashboard's needs-action metric counts history entries marked for action; it is not a task list and does not automatically clear when work is completed.

## How the application works

- **Blazor UI:** Razor components provide navigation, forms, search, dashboard, and summary screens.
- **CustomerStore:** application service that reads and writes customer data, validates records, and applies status-transition rules.
- **AppDbContext / EF Core:** maps customers, contacts, and status history to SQLite tables and applies schema migrations.
- **SQLite:** persists records between requests and app restarts. The app creates a database context for individual operations through `IDbContextFactory`.
- **Translations:** `translations.json` provides English and Finnish labels; English text is used as a fallback for missing translations.

Customer, contact, and status-history records are related: deleting a customer also deletes its related contacts and history entries.

## Database and Azure deployment: important notes

- Local development defaults to `local_dev.db`. Azure App Service defaults to `HOME/data/minicrm/customers.db`, outside the deployed application directory. `ConnectionStrings:DefaultConnection` can override the database path.
- The database path must be a persistent, writable file path. Production requires an absolute path; temporary and in-memory SQLite databases are rejected.
- EF Core migrations run during application startup. Back up the database before schema changes or deployments that may apply a migration.
- Older databases created with the former `EnsureCreated` approach need a one-time manual upgrade. The app intentionally stops rather than trying to alter such a database automatically. Follow the upgrade procedure in the [README](../../README.md).
- The README's SQLite CLI `.backup` command creates a consistent database copy; `.backup` is a command, not a required file extension. Use it for migration/recovery backups rather than copying a live database file, especially if WAL files may contain uncheckpointed data.
- Persistent storage is not a backup. Configure a separate, regular backup process and test restoring a backup. The repository does not currently configure automatic Azure database backups.
- Azure App Service uses SQLite rollback-journal mode because WAL is not supported on its network filesystems. Correct locking and durability still depend on the backing filesystem.
- Keep the SQLite deployment to one app instance. SQLite on shared network storage is not a distributed database. For multiple instances, higher write concurrency, or stronger managed backup/recovery guarantees, plan a move to a server database such as Azure SQL.
- The GitHub Actions workflow builds and deploys to the configured Azure Web App when changes reach `main` (and supports manual dispatch). Deployment success does not by itself prove the database is persistent, backed up, recoverable, or protected by authentication.

## Security and privacy

- The app includes Azure App Service Easy Auth integration for identifying a user when the expected App Service identity header is present. Authentication is configured in Azure, not by the deployment workflow itself. Verify App Service Authentication is enabled and requires authentication before exposing the app or entering real customer information.
- There are no application roles or per-customer permissions at present. Treat access as shared access for any user allowed into the app.
- Customer records can contain personal and commercially sensitive information. Do not put real customer data in source control, sample issues, logs, or documentation. Restrict database and backup access, and use secure storage for backups.
- Review privacy, retention, and access requirements for the organization before production use.

## Next steps

Prioritize these before relying on the app for real business data:

1. **Verify production access control:** configure and test Azure App Service Authentication, including unauthenticated access, sign-in, and user identity display.
2. **Establish tested backups:** choose a backup destination separate from App Service storage, automate a suitable backup cadence, define retention, restrict access, and perform a restore test.
3. **Prove deployment recovery:** verify a customer record survives an App Service restart and a deployment, and rehearse recovery from a backup.
4. **Decide on the database scale path:** retain single-instance SQLite for a small workload, or plan Azure SQL (or another managed relational database) before requiring multiple instances or more demanding concurrency.

Possible product improvements after those operational basics:

- A real follow-up task workflow with due dates, completion, and filtering, rather than only a needs-action flag on status history.
- Role-based permissions and an explicit audit trail for record edits and deletions.
- Automated tests for validation, status transitions, customer persistence, and backup/restore procedures.
- Import/export and reporting needs identified by users.

## Related documentation

- [README: setup, deployment, and database upgrade instructions](../../README.md)
- [Database architecture overview](database.md)
- [Database model diagram](AppDbContext.dgml)
