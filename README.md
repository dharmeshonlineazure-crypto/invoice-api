# Invoice API

ASP.NET Core Web API that reads invoice data from SQL Server (`ShopBridgeDb`) and exposes Swagger documentation.

## Prerequisites

- Visual Studio with ASP.NET workload
- .NET 8 SDK
- SQL Server instance `DESKTOP-6L3PB70\MSSQLSERVER02`
- Database `ShopBridgeDb` with Windows authentication
- Tables and sample data from `init.sql` (already created locally)

## Run in Visual Studio

1. Open `InvoiceApi.sln`.
2. Confirm the connection string in `appsettings.json`.
3. Press F5. Swagger opens at `https://localhost:7213/swagger`.
4. Call `GET /api/invoice`.

HTTP is also available at `http://localhost:5094/swagger`.

## Endpoint

`GET /api/invoice`

Returns the invoice customer, line items, and total.
