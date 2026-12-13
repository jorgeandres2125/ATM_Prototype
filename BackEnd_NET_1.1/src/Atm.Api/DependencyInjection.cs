using System.Text.Json.Serialization;
using Asp.Versioning;
using Microsoft.Data.SqlClient;
using Serilog;
using Atm.Api.Middlewares;

namespace Atm.Api;

/// <summary>
/// Composition of the HTTP layer: controllers and JSON options, URL versioning, OpenAPI, ProblemDetails, CORS and Serilog.
/// </summary>
public static class DependencyInjection
{
    public const string FrontendCorsPolicy = "Frontend";
    public const string LogsConnectionStringName = "AtmLogs";

    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
            .AddJsonOptions(options =>
            {
                options.AllowInputFormatterExceptionMessages = false;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
                options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
                options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
            });

        services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            })
            .AddOpenApi();

        services.AddProblemDetails(options => options.CustomizeProblemDetails = GlobalExceptionHandler.CompleteProblem);
        services.AddExceptionHandler<GlobalExceptionHandler>();

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options =>
            options.AddPolicy(FrontendCorsPolicy, policy =>
                policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

        AddLogsConnectionString(configuration);

        services.AddSerilog((provider, logger) => logger
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(provider));

        return services;
    }

    private static void AddLogsConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(Infrastructure.DependencyInjection.ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        var builder = new SqlConnectionStringBuilder(connectionString) { MinPoolSize = 0, MaxPoolSize = 1 };
        configuration[$"ConnectionStrings:{LogsConnectionStringName}"] = builder.ConnectionString;
    }
}
