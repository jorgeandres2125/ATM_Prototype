using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Atm.Application.Abstractions.Services;
using Atm.Application.ApplicationServices;
using Atm.Application.UseCases;

namespace Atm.Application;

/// <summary>
/// Registers the use cases, the application services that expose them, the validators and the Mapster configuration.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.TryAddSingleton(TimeProvider.System);

        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        var mappingConfig = new TypeAdapterConfig
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };
        mappingConfig.Scan(assembly);
        mappingConfig.Compile();
        services.AddSingleton(mappingConfig);
        services.AddScoped<IMapper, ServiceMapper>();

        services.AddScoped<AccountTransactionRecorder>();
        services.AddScoped<DepositUseCase>();
        services.AddScoped<WithdrawUseCase>();
        services.AddScoped<TransferUseCase>();
        services.AddScoped<GetAccountsUseCase>();
        services.AddScoped<GetTransactionsUseCase>();
        services.AddScoped<GetCurrentUserUseCase>();

        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransferService, TransferService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
