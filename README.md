# Inventory Manager (ASP.NET Core MVC)

Back-office inventory management web application built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core (Code First)**, **SQL Server**, **Bootstrap 5**, and **Fetch AJAX**.

## Features

- **Dashboard**: Real-time totals for Products, Suppliers, Categories, and Brands, plus the top 5 low-stock products (`StockQuantity <= 5`) ordered by quantity ascending then Id.
- **Products (Standard MVC CRUD)**: Full-page `Index`, `Details`, `Create`, `Edit`, and `Delete` views with stock status badges (`Out of stock`, `Low stock`, `In stock`), combined server-side search (Name/SKU) and filters (Category, Supplier), pagination (5 per page), and **CSV export** of the full filtered result set.
- **Suppliers (Standard MVC CRUD)**: Full-page `Index`, `Details`, `Create`, `Edit`, and `Delete` views with server-side search (Name/Email), pagination, linked product count on Details, direct link to filter Products by supplier, and restricted delete protection.
- **Categories & Brands (AJAX CRUD)**: Full `Index` pages backed by Razor partials and Bootstrap modals using Fetch AJAX for Details, Create, Edit, Delete, live search, and pagination without full page reloads.
- **Security & Data Integrity**: Input view models, server-side `ModelState` validation, Antiforgery token validation on all `POST` actions (including AJAX), unique indexes (`Product.SKU`, `Category.Name`, `Brand.Name`), `decimal(18,2)` pricing, and `DeleteBehavior.Restrict` foreign keys.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (SQL Server Express, Developer Edition, or LocalDB)
- Optional: `dotnet-ef` CLI tool (`dotnet tool install --global dotnet-ef`)

## SQL Server Configuration

1. Open `appsettings.json` (or configure `appsettings.Development.json` / User Secrets so credentials stay out of source control).
2. Update `ConnectionStrings:DefaultConnection` to match your SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=InventoryManagerDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## Database Migrations & Seeding

The project includes the initial EF Core migration in `Migrations/` and an automatic idempotent seeder (`Data/DbSeeder.cs`) that runs on application startup.

To apply migrations manually via CLI before running:

```bash
dotnet ef database update
```

On startup, `DbSeeder.SeedAsync` automatically applies any pending migrations and seeds:
- **6 Categories** (5 referenced + 1 unreferenced)
- **6 Brands** (5 referenced + 1 unreferenced)
- **6 Suppliers** (5 referenced + 1 unreferenced)
- **13 Products** (including 1 out-of-stock item with quantity `0` and 3 low-stock items with quantities `2`, `4`, and `5`)

## Running the Project

```bash
dotnet restore
dotnet run
```

Open the local URL displayed in the console (for example `http://localhost:5050`).

## Screenshots

Add your screenshots to a `screenshots/` folder and link them below before final submission:

- `screenshots/dashboard.png` — Dashboard overview and low-stock table
- `screenshots/products-search-pagination.png` — Products list with active search/filters and pagination
- `screenshots/ajax-validation-error.png` — Categories or Brands AJAX Create/Edit modal displaying server validation errors
