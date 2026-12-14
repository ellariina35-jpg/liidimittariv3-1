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

## Language Support

- Use the app's English and Finnish UI translations.


## Data and deployment

Customers, contacts and status history are saved in SQLite through EF Core. 