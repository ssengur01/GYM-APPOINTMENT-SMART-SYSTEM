using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SporSalonuRandevuSistemi.API.Middleware;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Optimize JSON serialization
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// Add Response Compression for faster data transfer
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
    options.MimeTypes = Microsoft.AspNetCore.ResponseCompression.ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/json", "text/plain", "text/html", "text/css", "application/javascript", "image/svg+xml" });
});

// Configure GZIP compression level
builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // XML dokümantasyon dosyasını ekle
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Add HttpContextAccessor for TenantService
builder.Services.AddHttpContextAccessor();

// Add Memory Cache
builder.Services.AddMemoryCache();

// Configure Database with performance optimizations
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.MigrationsAssembly("SporSalonuRandevuSistemi.Infrastructure");
            sqlOptions.CommandTimeout(30); // 30 seconds timeout
            sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
        });
    
    // Enable query splitting for better performance with multiple includes
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
});

// Configure Multi-Tenancy
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.ITenantService, TenantService>();

// Configure Repositories
builder.Services.AddScoped(typeof(SporSalonuRandevuSistemi.Infrastructure.Repositories.IRepository<>), 
    typeof(SporSalonuRandevuSistemi.Infrastructure.Repositories.Repository<>));
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.ITenantRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.TenantRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.ITrainerRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.TrainerRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.ICustomerRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.CustomerRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IRoomRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.RoomRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IShiftRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.ShiftRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IHolidayRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.HolidayRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IEducationPackageRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.EducationPackageRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IAppointmentRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.AppointmentRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.ICompensationRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.CompensationRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IBonusRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.BonusRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IBonusRuleRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.BonusRuleRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IEmailReminderRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.EmailReminderRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IEmailSettingsRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.EmailSettingsRepository>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Infrastructure.Repositories.IEmailTemplateRepository, 
    SporSalonuRandevuSistemi.Infrastructure.Repositories.EmailTemplateRepository>();

// Configure Cache Service
builder.Services.AddSingleton<SporSalonuRandevuSistemi.Application.Interfaces.ICacheService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.MemoryCacheService>();

// Configure Services
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.ITenantManagementService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.TenantManagementService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.ITrainerService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.TrainerService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.ICustomerService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.CustomerService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IRoomService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.RoomService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IShiftDefinitionService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.ShiftDefinitionService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IHolidayService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.HolidayService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IShiftRotationService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.ShiftRotationService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IShiftAssignmentService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.ShiftAssignmentService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IEducationPackageService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.EducationPackageService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IAppointmentValidationService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.AppointmentValidationService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IAppointmentService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.AppointmentService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IAutomaticSchedulingService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.AutomaticSchedulingService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.ICompensationService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.CompensationService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IBonusRuleService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.BonusRuleService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IBonusCalculationService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.BonusCalculationService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IAvailabilityService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.AvailabilityService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.ICalendarService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.CalendarService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IPrimReportingService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.PrimReportingService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.ICustomerReportingService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.CustomerReportingService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IEncryptionService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.EncryptionService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IEmailSettingsService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.EmailSettingsService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IEmailTemplateService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.EmailTemplateService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IEmailService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.EmailService>();
builder.Services.AddScoped<SporSalonuRandevuSistemi.Application.Interfaces.IEmailReminderService, 
    SporSalonuRandevuSistemi.Infrastructure.Services.EmailReminderService>();

// Configure Background Services
// Email sistemi geçici olarak devre dışı (müşteri talebi)
// builder.Services.AddHostedService<SporSalonuRandevuSistemi.Infrastructure.Services.EmailReminderBackgroundService>();

// Auto-complete past appointments - Temporarily disabled due to connection pool issues
// builder.Services.AddHostedService<SporSalonuRandevuSistemi.Infrastructure.Services.AppointmentAutoCompleteService>();

// Configure Authentication
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IAuthorizationService, AuthorizationService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer not configured");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience not configured");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Configure Authorization Policies
builder.Services.AddAuthorization(options =>
{
    // SuperAdmin policy - can only access tenant management and platform settings
    options.AddPolicy("SuperAdminOnly", policy =>
        policy.RequireRole("SuperAdmin"));

    // StudioAdmin policy - can access all resources within their tenant
    options.AddPolicy("StudioAdminOnly", policy =>
        policy.RequireRole("StudioAdmin"));

    // Trainer policy - can access their own appointments and shifts
    options.AddPolicy("TrainerOnly", policy =>
        policy.RequireRole("Trainer"));

    // Customer policy - can access their own appointments and packages
    options.AddPolicy("CustomerOnly", policy =>
        policy.RequireRole("Customer"));

    // StudioAdmin or higher (excludes Customer and Trainer)
    options.AddPolicy("StudioAdminOrHigher", policy =>
        policy.RequireRole("SuperAdmin", "StudioAdmin"));

    // Any authenticated user within a tenant (excludes SuperAdmin)
    options.AddPolicy("TenantUser", policy =>
        policy.RequireRole("StudioAdmin", "Trainer", "Customer"));
});

// Configure CORS
builder.Services.AddCors(options =>
{
    // Development policy - allows all origins
    options.AddPolicy("Development", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });

    // Production policy - specific origins only
    options.AddPolicy("Production", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
            ?? new[] { "http://45.13.190.241", "http://localhost" };
        
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .SetIsOriginAllowedToAllowWildcardSubdomains();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// Swagger - Production'da da açık (test için)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Spor Salonu API v1");
    c.RoutePrefix = "swagger"; // swagger/ URL'sinde açılır
});

// HTTPS redirect removed for HTTP-only production deployment
// Uncomment if using HTTPS/SSL certificates
// app.UseHttpsRedirection();

// Enable Response Compression
app.UseResponseCompression();

// Use environment-specific CORS policy
var corsPolicy = app.Environment.IsProduction() ? "Production" : "Development";
app.UseCors(corsPolicy);

app.UseAuthentication();
app.UseAuthorization();

// Use tenant resolution middleware after authentication
app.UseTenantResolution();

// Health check endpoint
app.MapGet("/health", async (ApplicationDbContext db) =>
{
    try
    {
        // Check database connectivity
        var canConnect = await db.Database.CanConnectAsync();
        
        if (canConnect)
        {
            return Results.Ok(new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow,
                database = "connected"
            });
        }
        else
        {
            return Results.Json(
                new
                {
                    status = "unhealthy",
                    timestamp = DateTime.UtcNow,
                    database = "disconnected",
                    error = "Database connection failed"
                },
                statusCode: 503
            );
        }
    }
    catch (Exception ex)
    {
        return Results.Json(
            new
            {
                status = "unhealthy",
                timestamp = DateTime.UtcNow,
                database = "error",
                error = ex.Message
            },
            statusCode: 503
        );
    }
}).AllowAnonymous();

app.MapControllers();

// Auto-apply migrations on startup (optional - can be disabled in production)
var autoMigrate = builder.Configuration.GetValue<bool>("AutoMigrate", false);
if (autoMigrate)
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        try
        {
            Console.WriteLine("Applying database migrations...");
            dbContext.Database.Migrate();
            Console.WriteLine("Database migrations applied successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error applying migrations: {ex.Message}");
        }
    }
}

// Seed initial data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<SporSalonuRandevuSistemi.Infrastructure.Services.DatabaseSeeder>>();
    
    try
    {
        var seeder = new SporSalonuRandevuSistemi.Infrastructure.Services.DatabaseSeeder(dbContext, logger);
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error seeding database: {ex.Message}");
    }
}

app.Run();

// Make the implicit Program class accessible for testing
public partial class Program { }
