using System.Reflection;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using PaintCatalogue_WebAPI.DataModel;
using PaintCatalogue_WebAPI.Dtos.Validators;
using PaintCatalogue_WebAPI.Middleware;
using PaintCatalogue_WebAPI.Options;
using PaintCatalogue_WebAPI.Options.Validators;
using PaintCatalogue_WebAPI.Repositories;
using PaintCatalogue_WebAPI.Repositories.Contracts;
using PaintCatalogue_WebAPI.Services;
using PaintCatalogue_WebAPI.Services.Contracts;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

namespace PaintCatalogue_WebAPI.Extensions;

public static class CatalogueServiceCollectionExtensions
{
    internal const string FrontendCorsPolicy = "FrontendCorsPolicy";
    
    public static IServiceCollection AddCatalogueCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
        if (allowedOrigins is null || allowedOrigins.Length == 0)
        {
            throw new InvalidOperationException(
                "CORS configuration 'Cors:AllowedOrigins' is missing or empty in configuration.");
        }

        services.AddCors(options =>
        {
            options.AddPolicy(FrontendCorsPolicy, policy =>
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }
    
    public static IServiceCollection AddCataloguePersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is missing or empty in configuration.");
        }

        services.AddDbContext<DataModelContext>(options =>
            options.UseSqlite(connectionString));

        services.AddRepositories();

        return services;
    }
    
    public static IServiceCollection AddRepositories(this IServiceCollection services) => services
        .AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>))
        .AddScoped<IPaintRepository, PaintRepository>()
        .AddScoped<IBrandRepository, BrandRepository>()
        .AddScoped<IPigmentRepository, PigmentRepository>();

    public static IServiceCollection AddCatalogueServices(this IServiceCollection services) => services
        .AddScoped<IBrandService, BrandService>()
        .AddScoped<IPaintService, PaintService>()
        .AddScoped<IPigmentService, PigmentService>();


    public static IServiceCollection AddValidatedOptions(this IServiceCollection services)
    {
        services.AddSingleton<IValidateOptions<CacheOptions>, CacheOptionsValidator>();
        services.AddSingleton<IValidateOptions<CatalogueAccessOptions>, CatalogueAccessOptionsValidator>();

        services.AddOptions<CacheOptions>()
            .BindConfiguration(CacheOptions.SectionName)
            .ValidateOnStart();

        services.AddOptions<CatalogueAccessOptions>()
            .BindConfiguration(CatalogueAccessOptions.SectionName)
            .ValidateOnStart();
        
        return services;
    }
    
    public static IServiceCollection AddCatalogueMappingAndValidation(this IServiceCollection services)
    {
        services.AddAutoMapper(_ => { }, Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssemblyContaining<PaintValidator>();
        services.AddFluentValidationAutoValidation();

        return services;
    }

    public static IServiceCollection AddCatalogueExceptionHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }

    public static IServiceCollection AddCatalogueOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Paint Catalogue API",
                    Description = "An ASP.NET Core RESTful API for cataloging art paints, brands, " +
                                  "and their specific properties."
                };

                return Task.CompletedTask;
            });
        });

        return services;
    }
}