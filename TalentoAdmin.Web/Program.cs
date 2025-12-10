using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TalentoAdmin.Web.Data;
using TalentoAdmin.Web.Models;
using TalentoAdmin.Web.Repositories; // Add this using statement
using TalentoAdmin.Web.Services; // Add this using statement
using QuestPDF.Infrastructure; // Add this for LicenseType

var builder = WebApplication.CreateBuilder(args);

// Configure QuestPDF license
QuestPDF.Settings.License = LicenseType.Community; // Add this line

// 1. Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Use PostgreSQL instead of SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configure Identity with ApplicationUser and Roles
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false; // Set to false for easier development
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 4;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Register Repositories
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();

// Register the ExcelImportService
builder.Services.AddScoped<ExcelImportService>();

// Removed AIService registration

// Add support for Controllers and Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 2. Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// 3. Map routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 4. Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    
    // Seed Roles
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Administrator" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Seed Departments
    if (!context.Departments.Any())
    {
        context.Departments.AddRange(
            new Department { Name = "Tecnología" },
            new Department { Name = "Recursos Humanos" },
            new Department { Name = "Contabilidad" },
            new Department { Name = "Ventas" },
            new Department { Name = "Marketing" }
        );
        await context.SaveChangesAsync();
    }
}

app.Run();
