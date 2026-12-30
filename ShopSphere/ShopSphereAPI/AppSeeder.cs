using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopSphereDAL.Data;
using ShopSphereDAL.Models;

namespace ShopSphereAPI;

public static class AppSeeder
{
    private static readonly (string Name, string Description)[] CatalogCategories =
    {
        ("Audio & Desk", "Headphones and desk accessories."),
        ("Input Devices", "Keyboards and other computer input devices."),
        ("Displays", "Desktop monitors and display equipment."),
        ("Docks & Lighting", "USB-C hubs, docks, and desk lighting.")
    };

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, IHostEnvironment environment)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (!environment.IsDevelopment()) return;
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("ShopSphereSeeder");
        try { await db.Database.MigrateAsync(); }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Development seeding skipped because the ShopSphere database is unavailable or migrations could not be applied.");
            return;
        }

        foreach (var (name, description) in CatalogCategories)
        {
            if (!await db.Categories.AnyAsync(c => c.Name == name))
                db.Categories.Add(new Category { Name = name, Description = description });
        }
        await db.SaveChangesAsync();

        var categoryIds = await db.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);
        var examples = new (string Name, string Sku, string Description, decimal PreviousUsdPrice, decimal Price, string Category, string ImageUrl, int Stock)[]
        {
                ("Studio Wireless Headphones", "SKU-AUD-402", "Wireless over-ear headphones for focused listening at work or home.", 189m, 5000m, "Audio & Desk", "/images/headphones.png", 24),
                ("Tactile 75% Mechanical Keyboard", "SKU-KEY-108", "Compact mechanical keyboard with tactile switches.", 145m, 5000m, "Input Devices", "/images/keyboard.png", 18),
                ("UltraSharp 27\" 4K Display", "SKU-MON-201", "27-inch 4K monitor for a clear, detailed desktop workspace.", 429m, 120000m, "Displays", "/images/monitor.png", 9),
                ("Precision Wireless Mouse", "SKU-MOU-114", "Ergonomic wireless mouse with a quiet scroll wheel.", 79m, 5000m, "Input Devices", "/images/mouse.png", 22),
                ("Adjustable LED Desk Lamp", "SKU-LMP-509", "Adjustable task lamp with warm, even desk lighting.", 119m, 4000m, "Docks & Lighting", "/images/lamp.png", 14),
                ("USB-C 8-in-1 Aluminum Hub", "SKU-DOC-315", "Multiport aluminum USB-C hub for a cleaner desk setup.", 64m, 3000m, "Docks & Lighting", "", 32)
        };
        foreach (var item in examples)
        {
            var product = await db.Products.SingleOrDefaultAsync(p => p.Sku == item.Sku);
            if (product == null)
            {
                product = new Product
                {
                    Name = item.Name,
                    Sku = item.Sku,
                    Description = item.Description,
                    Price = item.Price,
                    CategoryId = categoryIds[item.Category],
                    ImageUrl = item.ImageUrl
                };
                db.Products.Add(product);
                db.Inventory.Add(new Inventory { Product = product, AvailableQuantity = item.Stock });
                db.InventoryTransactions.Add(new InventoryTransaction
                {
                    Product = product,
                    QuantityChange = item.Stock,
                    TransactionType = "InitialStock",
                    Reason = "Development sample data"
                });
            }
            else
            {
                var oldConvertedPrice = Math.Round(item.PreviousUsdPrice * 124.91m, 0);
                if (product.Price == item.PreviousUsdPrice || product.Price == oldConvertedPrice)
                {
                    product.Price = item.Price;
                }

                if (string.IsNullOrWhiteSpace(product.ImageUrl) && !string.IsNullOrWhiteSpace(item.ImageUrl))
                {
                    product.ImageUrl = item.ImageUrl;
                }
            }
        }
        await db.SaveChangesAsync();

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        string[] roleNames = { "Admin", "Staff", "Customer" };
        foreach (var role in roleNames)
        {
            if (await roles.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await roles.CreateAsync(new IdentityRole(role));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Could not create the {role} role: {string.Join("; ", result.Errors.Select(error => error.Description))}");
            }
        }

        var email = configuration["DevelopmentAdmin:Email"]
            ?? configuration["SeedAdmin:Email"]
            ?? configuration["SHOPSPHERE_ADMIN_EMAIL"];
        var password = configuration["DevelopmentAdmin:Password"]
            ?? configuration["SeedAdmin:Password"]
            ?? configuration["SHOPSPHERE_ADMIN_PASSWORD"];
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            await EnsureAdminAccountAsync(users, email.Trim(), password, logger);
        }

        var staffEmail = configuration["SeedStaff:Email"] ?? configuration["SHOPSPHERE_STAFF_EMAIL"];
        var staffPassword = configuration["SeedStaff:Password"] ?? configuration["SHOPSPHERE_STAFF_PASSWORD"];
        if (!string.IsNullOrWhiteSpace(staffEmail) && !string.IsNullOrWhiteSpace(staffPassword))
        {
            var staff = await users.FindByEmailAsync(staffEmail);
            if (staff == null)
            {
                staff = new ApplicationUser { UserName = staffEmail, Email = staffEmail, EmailConfirmed = true, DisplayName = "ShopSphere Staff" };
                var result = await users.CreateAsync(staff, staffPassword);
                if (!result.Succeeded)
                {
                    logger.LogError("Configured development Staff account was not created: {Errors}",
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                    staff = null;
                }
            }
            if (staff != null && !await users.IsInRoleAsync(staff, "Staff"))
                await users.AddToRoleAsync(staff, "Staff");
        }
    }

    private static async Task EnsureAdminAccountAsync(
        UserManager<ApplicationUser> users,
        string email,
        string password,
        ILogger logger)
    {
        var admins = await users.GetUsersInRoleAsync("Admin");
        var admin = await users.FindByEmailAsync(email);
        if (admin == null && admins.Count > 0)
        {
            admin = admins.OrderBy(user => user.CreatedUtc).First();
            admin.Email = email;
            admin.UserName = email;
            admin.EmailConfirmed = true;
            admin.IsActive = true;

            var updateResult = await users.UpdateAsync(admin);
            EnsureIdentityOperationSucceeded(updateResult, "Could not update the development Admin account", logger);
        }

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = "ShopSphere Admin",
                IsActive = true
            };

            var createResult = await users.CreateAsync(admin, password);
            EnsureIdentityOperationSucceeded(createResult, "Could not create the development Admin account", logger);
        }
        else
        {
            admin.Email = email;
            admin.UserName = email;
            admin.EmailConfirmed = true;
            admin.IsActive = true;
            admin.LockoutEnd = null;
            admin.AccessFailedCount = 0;

            var updateResult = await users.UpdateAsync(admin);
            EnsureIdentityOperationSucceeded(updateResult, "Could not update the development Admin account", logger);

            var resetToken = await users.GeneratePasswordResetTokenAsync(admin);
            var passwordResult = await users.ResetPasswordAsync(admin, resetToken, password);
            EnsureIdentityOperationSucceeded(passwordResult, "Could not reset the development Admin password", logger);
        }

        foreach (var otherAdmin in admins.Where(user => user.Id != admin.Id))
        {
            var removeResult = await users.RemoveFromRoleAsync(otherAdmin, "Admin");
            EnsureIdentityOperationSucceeded(removeResult, "Could not remove a duplicate development Admin role assignment", logger);
        }

        if (!await users.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await users.AddToRoleAsync(admin, "Admin");
            EnsureIdentityOperationSucceeded(roleResult, "Could not assign the Admin role", logger);
        }
    }

    private static void EnsureIdentityOperationSucceeded(IdentityResult result, string operation, ILogger logger)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join("; ", result.Errors.Select(error => error.Description));
        logger.LogError("{Operation}: {Errors}", operation, errors);
        throw new InvalidOperationException($"{operation}: {errors}");
    }
}



