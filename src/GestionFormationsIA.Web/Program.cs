using GestionFormationsIA.Web.Data;
using GestionFormationsIA.Web.Models;
using GestionFormationsIA.Web.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
var useInMemory = builder.Configuration.GetValue<bool>("UseInMemoryDatabase");
var databaseProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (useInMemory) options.UseInMemoryDatabase("GestionFormationsIA-SmokeTests");
    else if (databaseProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        var sqliteConnection = builder.Configuration.GetConnectionString("SqliteConnection")
            ?? throw new InvalidOperationException("La chaîne de connexion SqliteConnection est absente.");
        options.UseSqlite(sqliteConnection);
    }
    else if (databaseProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        var sqlServerConnection = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("La chaîne de connexion DefaultConnection est absente.");
        options.UseSqlServer(sqlServerConnection);
    }
    else throw new InvalidOperationException($"Le fournisseur de base de données '{databaseProvider}' n'est pas pris en charge.");
});
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();
if (useInMemory) builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
else
{
    var dataProtectionKeysPath = builder.Configuration["DataProtectionKeysPath"];
    if (!string.IsNullOrWhiteSpace(dataProtectionKeysPath))
    {
        builder.Services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
            .SetApplicationName("GestionFormationsIA");
    }
}
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.Configure<AnamOptions>(builder.Configuration.GetSection("Anam"));
builder.Services.AddScoped<IAvatarService, AvatarService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");
if (!builder.Configuration.GetValue<bool>("DisableHttpsRedirection")) app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port)) app.Urls.Add($"http://0.0.0.0:{port}");
app.Run();

public partial class Program { }
