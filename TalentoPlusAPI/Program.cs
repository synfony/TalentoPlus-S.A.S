using Microsoft.EntityFrameworkCore;
using TalentoPlusAPI.Models;
using TalentoPlusAPI.Repositories;
using TalentoPlusAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.OpenApi.Models; // For Swagger security definition
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options; // Added this using statement

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(); // Add this line to enable controllers
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "TalentoPlusAPI", Version = "v1" });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});

// Configure DbContext with PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? 
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register Repositories
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IDepartamentoRepository, DepartamentoRepository>();
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();

// Register Services
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp")); // Register SmtpSettings
builder.Services.AddTransient<EmailService>(); // Register EmailService as Transient
builder.Services.AddScoped<JwtService>(); // Register JwtService as Scoped

// Configure JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Key"] ?? 
                throw new InvalidOperationException("JWT Secret Key not found in configuration.");
var key = Encoding.ASCII.GetBytes(jwtSecret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization(); // Add authorization service

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "TalentoPlusAPI v1");
        options.RoutePrefix = string.Empty; // Set Swagger UI to serve at the app's root
    });
}

app.UseHttpsRedirection();

app.UseAuthentication(); // Must be before UseAuthorization
app.UseAuthorization();  // Must be after UseAuthentication

app.MapControllers(); // Map controllers

// Data Seeding for Departments
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Ensure the database is created and migrations are applied
        // context.Database.Migrate(); // Uncomment if you want to apply migrations automatically on startup

        if (!context.Departamentos.Any())
        {
            context.Departamentos.AddRange(
                new Departamento { Nombre = "Recursos Humanos" },
                new Departamento { Nombre = "Tecnología" },
                new Departamento { Nombre = "Ventas" },
                new Departamento { Nombre = "Marketing" },
                new Departamento { Nombre = "Contabilidad" }
            );
            context.SaveChanges();
            Console.WriteLine("Seeded default departments.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();
