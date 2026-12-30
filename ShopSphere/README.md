# ShopSphere

ShopSphere is an academic e-commerce, sales, and inventory application built with ASP.NET Core MVC, a REST API, a business layer, and an EF Core data layer. It targets .NET 10 and SQL Server. The storefront follows the supplied visual direction in [`ShopSpharePageDesigns`](ShopSpharePageDesigns/shopsphere_design_system.md).

Catalog, order, payment, and sales amounts use Bangladeshi taka (BDT / ৳). Development startup applies pending database migrations and updates the sample catalog. Existing USD demo amounts are converted once using the Bangladesh Bank reference rate of BDT 124.91 per USD from December 24, 2026.

## Projects

- `ShopSphereMVC`: Razor storefront and Admin/Staff UI. It communicates with the API over HTTP and does not reference the DAL.
- `ShopSphereAPI`: REST API, JWT authentication, Scalar API reference, Identity setup, role authorization, and dependency composition.
- `ShopSphereBLL`: business rules and workflows for products, inventory, carts, orders, payments, deliveries, sales, dashboards, and user administration.
- `ShopSphereDAL`: Identity and commerce entities, EF Core context/migrations, and repository implementation.

## Requirements

- .NET SDK 10.0
- SQL Server or SQL Server LocalDB
- EF Core packages and the EF command line tool use version `10.0.15`, matching the supplied TicketManagement project.
- If the tool is not installed: `dotnet tool install --global dotnet-ef --version 10.0.15`

## Configure the database

The Development API connection uses the local SQL Server Express `SQLEXPRESS` instance, matching the supplied TicketManagement project. This local instance does not force encryption, so Development uses `Encrypt=False`. The SQL Server installation folder is not used as a connection address. Override the connection with user-secrets if your instance name differs:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=ShopSphere;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;MultipleActiveResultSets=true" --project ShopSphereAPI
```

Apply the committed migration:

```powershell
dotnet ef database update --project ShopSphereDAL --startup-project ShopSphereAPI
```

The API seeds sample categories, products, inventory, and Identity roles in Development after the database is reachable. `ShopSphereDAL/Migrations/InitialCreate.sql` is available as a SQL preview. For later schema changes:

```powershell
dotnet ef migrations add DescribeChange --project ShopSphereDAL --startup-project ShopSphereAPI --output-dir Migrations
dotnet ef database update --project ShopSphereDAL --startup-project ShopSphereAPI
```

## Development accounts

In Development, the API seeds one Admin account when credentials are configured with .NET User Secrets. The local `appsettings.Development.json` file is ignored by Git. Set credentials on each development machine:

```powershell
dotnet user-secrets set "DevelopmentAdmin:Email" "admin@gmail.com" --project ShopSphereAPI
dotnet user-secrets set "DevelopmentAdmin:Password" "<your-local-admin-password>" --project ShopSphereAPI
```

To create a Staff account, sign in with the Admin account, open **Admin → Users & staff**, fill in the display name, email, and a temporary password, then select **Create staff**. Staff can sign in with those credentials and open the staff dashboard. Customers can register through the site.

The API creates and stores a random Development JWT signing key under the ignored `ShopSphereAPI/App_Data/DataProtectionKeys/` folder, so tokens remain valid across API restarts on that machine. You can override it with User Secrets if needed:

```powershell
dotnet user-secrets set "Jwt:SigningKey" "<random-secret-at-least-32-bytes-long>" --project ShopSphereAPI
```

For non-Development environments, provide `Jwt:SigningKey` through a protected secret store and configure `Jwt:Issuer` and `Jwt:Audience`. Do not commit secrets.

## Build and run

In Visual Studio, select the shared **ShopSphere** launch profile to start both the API and MVC projects. The MVC project calls the API on `http://localhost:5242`; starting only MVC leaves catalog, login, and admin requests without an API.

```powershell
dotnet restore ShopSphere.sln
dotnet build ShopSphere.sln
```

In Visual Studio, set the solution startup action to start both `ShopSphereAPI` and `ShopSphereMVC`. If you run one at a time, start the API first and then MVC. The API uses port `5242`; MVC uses port `5100`.

Start the API and MVC site in separate terminals, using the Development launch profiles:

```powershell
dotnet run --project ShopSphereAPI
dotnet run --project ShopSphereMVC
```

The API is at `http://localhost:5242` (Scalar at `/scalar`). The MVC site is at `http://localhost:5100`. MVC's API base URL is configured as `http://localhost:5242/` in `ShopSphereMVC/appsettings.json`; update that value if the API uses another address.

## Included workflows

- Public product catalog and product detail pages, category filtering, search, and sorting.
- Customer registration/login, profile, guest and signed-in carts, checkout, demo payment, order history, and payment/delivery tracking.
- Admin product/category management, inventory adjustments and transaction history, order/delivery management, payment status management, sales reports, dashboard, and user/Staff administration.
- Staff order, delivery, and inventory workflows.
- API-side role and ownership checks, DTO validation, Scalar bearer-token support, antiforgery protection on MVC forms, and business-rule validation.

The demo payment workflow records simulated payment state; it does not connect to a payment processor. Product images are local design assets. Delivery scheduling/status changes are administrative workflow fields, not carrier integration.

## API reference

See [`docs/API-CONTRACT.md`](docs/API-CONTRACT.md) for endpoint groups, access rules, and sample request shapes. The running Scalar API reference is the detailed interactive guide.
