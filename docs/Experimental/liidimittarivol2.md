namespace liidimittari.docs.Experimental
{
# MiniCRM (Liidimittari) vol.2

 *** vol2 only

MiniCRM vol2. is a lightweight Blazor CRM for managing customers and tracking opportunities through a seven-stage pre-sales pipeline. It provides customer search, contact details, status updates, and a summary of the sales pipeline.
It also includes an after-sales pipeline for tracking won customers, billing, and handover details, as well as a lost-deal follow-up feature.It has a REST API and can be connected to external tools for analysis.It has some experimental features to parent project. 

## Features

- Add, view, edit, search, and delete customer records.
- Store customer details including city, revenue, contacts, email addresses, and phone numbers.
- Track each customer through the pre-sales statuses:

  1. Not contacted
  2. Contacted
  3. Demo completed
  4. Offer made
  5. Waiting for customer
  6. Sale completed (won)
  7. Declined (lost)

- View customer counts by status on the Summary page


## Lost Deal & Follow Up (***)

- lost deal, optionally select a future re-engagement date. 
The status update is marked as needing action immediately, but the dashboard action count and reminder list include it only from that UTC calendar date. Mark the reminder complete on the dashboard after follow-up; the lost sales status remains unchanged. 
- Highlight contacted, offer-made and waiting-for-customer deals after 12 elapsed days in the current status. New customers' initial status is timestamped; older records without a reliable current-status timestamp are excluded rather than assigned a guessed date. Reload Summary to refresh the lists.

## After Sales Pipeline (***)

- After Sales automatically lists existing and newly won customers without moving or copying their CRM record. Record optional deal, billing and handover details, and add dated tracking updates with a user-defined stage and optional follow-up date. Updates remain in the customer record until the customer is deleted. Refresh the page to see newly won customers.

## Dotnet test 

-run 8 test bf build (dotnetcomponent & sqldatabase)
-run 7 test bf build (mcp+api+restapi (***))


## Analyysi työkalu tuki (***)

-voidaan yhdistää ja kysyä työkalussa
->rest apin kautta


## Language Support

- Use the app's English and Finnish UI translations.

## Technology

- ASP.NET Core Blazor with interactive server-side components
- .NET 10
- Bootstrap
- SQLite database with EF Core (disabled for vol2)
- Azure SQL database (***)
- MCP server (readonly) +ApiKey (***)
- REST API +ApiKey (***)
- Foundy agent (***)
- Azure deployment (***)

## Architecture and project documentation

- [Project plan and system overview](docs/architecture/projectplan.md)
- [Database model diagram DGML](docs/architecture/databasemodel.dgml)
- database plan and architecture [here](docs/architecture/databasemodel.md)
- sales pipeline architecture and documentation [here](docs/architecture/salespipeline.md)

## Parent project 
- [MiniCRM (Liidimittari)]

## GitHub

- Repository: [ellariina/Liidimittari vol2](https://github.com/ellariina/Liidimittari-Vol2)
- Report a bug or request a feature: [Open an issue](https://github.com/ellariina/Liidimittari-Vol2/issues/new/choose)
- Browse open pull requests: [Pull requests](https://github.com/ellariina/Liidimittari-Vol2/pulls)

Live project : [https://liidimittari.azurewebsites.net](https://liidimittari.azurewebsites.net)
}