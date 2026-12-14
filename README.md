# MiniCRM (Liidimittari)

MiniCRM is a lightweight Blazor CRM for managing customers and tracking opportunities through a seven-stage pre-sales pipeline. It provides customer search, contact details, status updates, and a summary of the sales pipeline.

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
- View customer counts by status on the Summary page.
- Use the app's English and Finnish UI translations.

## Technology

- ASP.NET Core Blazor with interactive server-side components
- .NET 10
- Bootstrap
- SQLite database with EF Core

Inter is hosted locally under `wwwroot/fonts/inter` and is distributed under the SIL Open Font License included there. The app does not need Google Fonts to load it.


## Language Support

- Use the app's English and Finnish UI translations.


## Architecture and project documentation

- [Project plan and system overview](docs/architecture/projectplan.md)
- [Database model diagram (DGML)](docs/architecture/AppDbContext.dgml)
- database plan and architecture [here](docs/architecture/databasemodel.md)
- sales pipeline architecture and documentation [here](docs/architecture/salespipeline.md)

## Experimental features
- [Liidimittari vol2](docs/Experimental/liidimittarivol2.md)


## Data and deployment

Customers, contacts and status history are saved in SQLite through EF Core. 
Configure Azure App Service EasyAuth with a Microsoft Entra app registration set to **single tenant** (accounts in this organizational directory only) and require authentication. Set the App Service application setting `ENTRA_TENANT_ID` to that directory's tenant ID. The app rejects App Service startup if this setting is missing or invalid, and rejects requests whose EasyAuth principal has no matching tenant claim. This check is defense in depth; the application depends on EasyAuth being enabled and configured to validate users and issue the principal headers. Signed-in users can log out from the header; the link uses the EasyAuth logout endpoint and returns to the Microsoft Entra sign-in flow (`/.auth/login/aad`).


## Dotnet test 

-run 8 test bf build (dotnetcomponent & sqldatabase)


## GitHub

- Repository: [Startide-AI/MiniCRM](https://github.com/Startide-AI/MiniCRM)
- Report a bug or request a feature: [Open an issue](https://github.com/Startide-AI/MiniCRM/issues/new/choose)
- Browse open pull requests: [Pull requests](https://github.com/Startide-AI/MiniCRM/pulls)

Please include steps to reproduce when reporting a bug. Do not include real customer information in issues or pull requests.
