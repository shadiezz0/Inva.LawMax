using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Data;
using Inva.LawMax.MultiTenancy;

namespace Inva.LawMax;

/// <summary>
/// LawMax application configuration module
/// Provides service registration and application pipeline configuration
/// </summary>
public static class LawMaxModule
{
    /// <summary>
    /// Configure services for the LawMax application
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Application configuration</param>
    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Add controllers
        services.AddControllers();

        // Add Entity Framework
        services.AddDbContext<LawMaxDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection") 
                ?? "Server=(localdb)\\mssqllocaldb;Database=LawMaxDb;Trusted_Connection=true;MultipleActiveResultSets=true"));

        // Add Multi-tenancy services
        services.AddScoped<ITenantResolver, DomainTenantResolver>();

        // Add AutoMapper (for future use)
        services.AddAutoMapper(typeof(LawMaxModule));

        // Configure CORS for Angular
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });

        // Configure Swagger/OpenAPI
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
            { 
                Title = "LawMax API", 
                Version = "v1",
                Description = "Law Case Management System API with Multi-tenancy Support",
                Contact = new Microsoft.OpenApi.Models.OpenApiContact
                {
                    Name = "LawMax Support",
                    Email = "support@lawmax.com"
                }
            });
            
            // Add tenant header parameter to all operations
            c.AddSecurityDefinition("Tenant", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Name = "X-Tenant",
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
                Description = "Tenant identifier for multi-tenancy (tenant1, tenant2, tenant3)"
            });
            
            c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Tenant"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }

    /// <summary>
    /// Configure the application pipeline
    /// </summary>
    /// <param name="app">Application builder</param>
    /// <param name="env">Web host environment</param>
    public static void ConfigureApplication(WebApplication app, IWebHostEnvironment env)
    {
        // Configure the HTTP request pipeline
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "LawMax API V1");
                c.RoutePrefix = string.Empty; // Set Swagger UI at app's root
                c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
                c.DefaultModelsExpandDepth(-1); // Hide models section
            });
        }

        app.UseHttpsRedirection();
        app.UseCors();

        // Add tenant middleware for multi-tenancy
        app.UseMiddleware<TenantMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        // Initialize databases
        InitializeDatabases(app.Services, app.Configuration);

        Console.WriteLine("?? LawMax API started successfully!");
        Console.WriteLine("?? Swagger UI available at: https://localhost:7000");
        Console.WriteLine("?? Multi-tenancy enabled with tenants: tenant1, tenant2, tenant3");
    }

    /// <summary>
    /// Initialize main and tenant databases
    /// </summary>
    /// <param name="services">Service provider</param>
    /// <param name="configuration">Application configuration</param>
    private static void InitializeDatabases(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<LawMaxDbContext>();
        
        // Create main database
        context.Database.EnsureCreated();
        Console.WriteLine("? Main database created successfully");
        
        // Create tenant databases if multi-tenancy is enabled
        var enableMultiTenancy = configuration.GetValue<bool>("TenantSettings:EnableMultiTenancy");
        if (enableMultiTenancy)
        {
            var tenants = configuration.GetSection("TenantSettings:Tenants").Get<List<TenantInfo>>() ?? new List<TenantInfo>();
            foreach (var tenant in tenants)
            {
                if (!string.IsNullOrEmpty(tenant.ConnectionString))
                {
                    try
                    {
                        var optionsBuilder = new DbContextOptionsBuilder<LawMaxDbContext>();
                        optionsBuilder.UseSqlServer(tenant.ConnectionString);
                        using var tenantContext = new LawMaxDbContext(optionsBuilder.Options);
                        tenantContext.Database.EnsureCreated();
                        Console.WriteLine($"? Tenant database created: {tenant.DisplayName}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"? Failed to create tenant database for {tenant.DisplayName}: {ex.Message}");
                    }
                }
            }
        }
    }
}