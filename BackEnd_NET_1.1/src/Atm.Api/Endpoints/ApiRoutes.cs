namespace Atm.Api.Endpoints;

/// <summary>
/// Every route of the API in one place. Controllers use these constants in their route attributes,
/// so a route is never repeated as a literal and the version segment stays the same everywhere.
/// </summary>
public static class ApiRoutes
{
    public const string Base = "api/v{version:apiVersion}";

    public const string Users = Base + "/users";
    public const string CurrentUser = "me";

    public const string Accounts = Base + "/accounts";
    public const string AccountTransactions = "{id:guid}/transactions";
    public const string AccountDeposits = "{id:guid}/deposits";
    public const string AccountWithdrawals = "{id:guid}/withdrawals";

    public const string Transfers = Base + "/transfers";
}
