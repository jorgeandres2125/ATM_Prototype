using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Atm.Application.Abstractions.Repositories;
using Atm.Domain.DomainServices;
using Atm.Domain.RepositoryInterfaces;
using Atm.Infrastructure.Persistence;
using Atm.Infrastructure.Repositories.EntityFramework;
using Atm.Infrastructure.Users;

namespace Atm.Infrastructure;

/// <summary>
/// Registers persistence on SQL Server and the current user. It fails at startup when a required setting is missing.
/// </summary>
public static class DependencyInjection
{
    public const string ConnectionStringName = "AtmDb";
    public const string CurrentUserIdKey = "CurrentUser:Id";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"The connection string 'ConnectionStrings:{ConnectionStringName}' is missing. " +
                $"Set it with 'dotnet user-secrets' or the ConnectionStrings__{ConnectionStringName} environment variable.");
        }

        if (!Guid.TryParse(configuration[CurrentUserIdKey], out var currentUserId) || currentUserId == Guid.Empty)
        {
            throw new InvalidOperationException($"The setting '{CurrentUserIdKey}' must be a non-empty GUID.");
        }

        services.AddDbContext<AtmDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAccountRepository, AccountEFRepository>();
        services.AddScoped<ITransactionRepository, TransactionEFRepository>();
        services.AddScoped<IAtmReadRepository, AtmReadEFRepository>();
        services.AddSingleton<ICurrentUser>(new CurrentUser(currentUserId));

        return services;
    }
}
