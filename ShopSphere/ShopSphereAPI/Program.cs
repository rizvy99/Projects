using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using ShopSphereAPI;
using ShopSphereBLL.Service;
using ShopSphereDAL.Data;
using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost\\SQLEXPRESS;Database=ShopSphere;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
var configuredSigningKey = builder.Configuration["Jwt:SigningKey"];
string signingKey;
if (!string.IsNullOrWhiteSpace(configuredSigningKey))
{
    signingKey = configuredSigningKey;
}
else if (builder.Environment.IsDevelopment())
{
    var keyDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtectionKeys");
    Directory.CreateDirectory(keyDirectory);
    var signingKeyPath = Path.Combine(keyDirectory, "jwt-signing-key.txt");
    if (File.Exists(signingKeyPath))
    {
        signingKey = File.ReadAllText(signingKeyPath).Trim();
    }
    else
    {
        signingKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        File.WriteAllText(signingKeyPath, signingKey);
    }
}
else
{
    throw new InvalidOperationException("Configure Jwt:SigningKey in the environment or a secret store.");
}
if (Encoding.UTF8.GetByteCount(signingKey) < 32)
    throw new InvalidOperationException("Jwt:SigningKey must contain at least 32 bytes.");
builder.Configuration["Jwt:SigningKey"] = signingKey;
var issuer = builder.Configuration["Jwt:Issuer"] ?? "ShopSphereAPI";
var audience = builder.Configuration["Jwt:Audience"] ?? "ShopSphereMVC";

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
    connectionString,
    sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()));
if (builder.Environment.IsDevelopment())
{
    var keyDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtectionKeys");
    Directory.CreateDirectory(keyDirectory);
    builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keyDirectory)).SetApplicationName("ShopSphereAPI");
}
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IDeliveryService, DeliveryService>();
builder.Services.AddScoped<ISalesService, SalesService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
builder.Services.AddScoped<IUserAdminService, UserAdminService>();
builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "ShopSphere API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter the access token returned by POST /api/auth/login."
    });
    options.OperationFilter<ShopSphereAPI.Mappings.AuthorizeOperationFilter>();
});

var app = builder.Build();
app.UseMiddleware<ApiExceptionMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.MapScalarApiReference(options => options
        .WithTitle("ShopSphere API")
        .WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json"));
}
else
{
    app.UseHsts();
}
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.StartAsync();
try
{
    await AppSeeder.SeedAsync(app.Services, app.Configuration, app.Environment);
}
catch (Exception exception)
{
    app.Logger.LogError(exception, "ShopSphere development data could not be seeded.");
}

await app.WaitForShutdownAsync();

public partial class Program;



