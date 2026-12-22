# Invoice API

ASP.NET Core Web API that reads invoice data from SQL Server and exposes Swagger documentation.

The API works with:

- An **existing** `ShopBridgeDb` database
- A **new** SQL Server database created from `init.sql`

It supports multiple customers/invoices and multiple line items on each invoice. The API is stateless, so more than one user can call it at the same time.

## Prerequisites

- Visual Studio with the ASP.NET workload
- .NET 8 SDK
- SQL Server with Windows authentication

## Database setup

### Existing database

If `ShopBridgeDb` already exists, keep the tables `Invoices` and `InvoiceItems`. Run `init.sql` to add any missing sample invoices and line items. Existing rows are not overwritten.

### New database

1. Open SQL Server Management Studio or `sqlcmd`.
2. Run `init.sql`.
3. Confirm the database `ShopBridgeDb` exists and contains sample invoices.

Example:

```powershell
sqlcmd -S "YOUR-SERVER\INSTANCE" -E -C -i init.sql
```

## Connection string

Update `appsettings.json` for the reviewer's SQL Server instance:

```json
"DefaultConnection": "Server=YOUR-SERVER\\INSTANCE;Database=ShopBridgeDb;Integrated Security=SSPI;TrustServerCertificate=True;"
```

Current local value:

```text
Server=DESKTOP-6L3PB70\MSSQLSERVER02;Database=ShopBridgeDb;Integrated Security=SSPI;TrustServerCertificate=True;
```

## Run in Visual Studio

1. Open `InvoiceApi.sln`.
2. Confirm the connection string in `appsettings.json`.
3. Press F5. Swagger opens at `https://localhost:7213/swagger`.

HTTP is also available at `http://localhost:5094/swagger`.

## Endpoints

| Method | Path | Description |
| --- | --- | --- |
| GET | `/api/health` | Checks API and database connectivity |
| GET | `/api/invoices` | Lists all invoices with item count and total |
| GET | `/api/invoice` | Returns the first invoice, including every line item |
| GET | `/api/invoice/{id}` | Returns one invoice by id |

## Error handling

| Status | When it happens |
| --- | --- |
| 400 | Invoice id is zero or negative |
| 404 | Invoice id does not exist, or the database has no invoices |
| 503 | `/api/health` cannot connect to SQL Server |
| 500 | Unexpected server or database error |

Error responses use Problem Details with `title` and `detail`.

## Sample data

- Invoice 1, John Doe: Widget A, Widget B, Widget C
- Invoice 2, Jane Smith: Gadget A, Gadget B
- Invoice 3, Acme Corp: Service Fee, Support Plan
