# Web ATM

A web ATM for a single user with several bank accounts. You can deposit, withdraw and transfer money between your own accounts, see each balance and the total balance, and review a paged transaction history per account.

Built for the GAP coding exercise. The backend is a .NET 10 REST API on SQL Server, and the frontend is an Angular 20 single-page app.

![Dashboard](FrontEnd_Angular_1.1/atm-web/docs/screenshots/01-dashboard-1440.png)

## Contents

- [Features](#features)
- [Tech stack](#tech-stack)
- [Repository layout](#repository-layout)
- [Getting started](#getting-started)
- [API reference](#api-reference)
- [Error responses](#error-responses)
- [Logging and incidents](#logging-and-incidents)
- [Architecture](#architecture)

## Features

- **Accounts:** one seeded user with four accounts. Each account shows its balance, and the header shows the total balance.
- **Deposit and withdraw:** a withdrawal larger than the balance is rejected; the balance never goes negative.
- **Transfer:** money moves between two of your own accounts. Both balances change in one database transaction, or neither does.
- **History:** a paged list of transactions per account, newest first, 10 or 20 per page. Each entry shows its type, amount, resulting balance and the other account in a transfer.
- **Validation:** amounts must be greater than zero, have at most 2 decimal places, and a transfer cannot target its own source. These rules are enforced in the UI, in the API validators and again in the domain.
- **Concurrency:** two operations that change the same account at the same time cannot corrupt the balance. The second one gets `409 Conflict` and saves nothing.
- **Errors:** errors appear in a centered dialog. An amber title bar means you broke a business rule; a red one means a technical or connection problem.

| Transfer and history | Business rule error | Technical error |
| --- | --- | --- |
| ![Transfer](FrontEnd_Angular_1.1/atm-web/docs/screenshots/07-transfer-success-history-1440.png) | ![Rule violation](FrontEnd_Angular_1.1/atm-web/docs/screenshots/13-dialog-rule-violation-1440.png) | ![Technical error](FrontEnd_Angular_1.1/atm-web/docs/screenshots/15-dialog-technical-error-1440.png) |

All screenshots are in [`FrontEnd_Angular_1.1/atm-web/docs/screenshots`](FrontEnd_Angular_1.1/atm-web/docs/screenshots).

## Tech stack

| Area | Technology |
| --- | --- |
| Backend | .NET 10, ASP.NET Core controllers, Clean Architecture in 4 projects |
| Validation | FluentValidation, plus domain guards |
| Mapping | Mapster (`ProjectToType` for reads) |
| Persistence | Entity Framework Core 10 on SQL Server, optimistic concurrency with `rowversion` |
| API | URL versioning (`/api/v1`) with Asp.Versioning, OpenAPI document and Swagger UI |
| Logging | Serilog to the console and to a SQL Server table, with each event stored as JSON |
| Frontend | Angular 20: standalone components, zoneless, `OnPush`, signals |
| UI | Angular Material 20 and Tailwind CSS 4, dark design system |

## Repository layout

```
ATM/
├── BackEnd_NET_1.1/
│   ├── Atm.slnx
│   ├── Directory.Build.props          net10.0, nullable, warnings as errors
│   ├── Directory.Packages.props       central package versions
│   ├── dotnet-tools.json              local dotnet-ef tool
│   ├── user-secrets.template.json     shape of the API settings, without real values
│   └── src/
│       ├── Atm.Domain/                entities, rules, exceptions, ports
│       ├── Atm.Application/           services, DTOs, validators, mappings
│       ├── Atm.Infrastructure/        EF Core, repositories, migrations
│       └── Atm.Api/                   controllers, error handling, composition root
└── FrontEnd_Angular_1.1/
    └── atm-web/
        ├── docs/screenshots/
        └── src/app/
            ├── core/                  errors, HTTP interceptor, notifications, layout shell
            ├── shared/                page header
            └── features/atm/          domain, application, infrastructure, presentation
```

## Getting started

### Prerequisites

| Tool | Version |
| --- | --- |
| .NET SDK | 10.0 or later (verified with SDK 11.0.101 targeting `net10.0`) |
| SQL Server | 2016 or later, or SQL Server Express LocalDB (verified with LocalDB 2019 and SQL Server 2025) |
| Node.js | `^20.19.0`, `^22.12.0` or `>=24.0.0` (verified with Node 24.16 and npm 11.16) |

The Angular CLI runs through `npx`, so you don't need a global install.

### 1. Configure the backend

The API's settings are not stored in the repository: the database connection string, the current user, the allowed frontend origins and the Serilog sinks. They are delivered in a separate file, with instructions to load them. Configure them before you continue.

> **About the demo database.** During development the API ran against a shared SQL Server 2025 database hosted on SmarterASP.NET. **That database is temporary** and will be removed. To keep running the app after that, point the connection string at your own SQL Server or LocalDB, then create the schema with the next step.

### 2. Create the database

From `BackEnd_NET_1.1`:

```bash
dotnet tool restore
dotnet ef database update --project src/Atm.Infrastructure --startup-project src/Atm.Api
```

This applies three migrations:

| Migration | What it does |
| --- | --- |
| `InitialCreate` | Creates `Users`, `Accounts` and `Transactions`, and the seeded user with accounts 1001 and 1002 |
| `AddLogsTable` | Creates `dbo.Logs`, the table the Serilog sink writes to |
| `AddSampleAccounts` | Adds accounts 1003 and 1004, and a seeded opening deposit for all four accounts |

The seeded user's Id is `019b1a2c-0000-7000-8000-000000000001`; the API's current-user setting must use it. Every opening balance comes from a recorded deposit, so each balance always matches its history.

| Account | Name | Opening balance |
| --- | --- | --- |
| 1001 | Savings | 5,000.00 |
| 1002 | Checking | 1,500.00 |
| 1003 | Investment | 10,000.00 |
| 1004 | Travel | 750.00 |

### 3. Run the API

From `BackEnd_NET_1.1`:

```bash
dotnet run --project src/Atm.Api --launch-profile http
```

| URL | What it is |
| --- | --- |
| `http://localhost:15300/api/v1` | API base URL |
| `http://localhost:15300/swagger` | Swagger UI (Development only) |
| `http://localhost:15300/openapi/v1.json` | OpenAPI document (Development only) |

[`src/Atm.Api/Atm.Api.http`](BackEnd_NET_1.1/src/Atm.Api/Atm.Api.http) has one ready-made request per endpoint, including error cases, for Visual Studio or VS Code.

### 4. Configure and run the frontend

The frontend holds no secrets: an Angular app runs in the browser, so anything in its configuration is public by design. Its only setting is the API base URL, in [`src/environments/environment.ts`](FrontEnd_Angular_1.1/atm-web/src/environments/environment.ts):

```ts
export const environment = {
  apiBaseUrl: 'http://localhost:15300/api/v1',
};
```

If the API runs on another URL, change `apiBaseUrl`. The API only accepts browser calls from the origins in its CORS setting; the default is `http://localhost:4200`.

From `FrontEnd_Angular_1.1/atm-web`:

```bash
npm install
npm start
```

Open `http://localhost:4200`. The API must be running.

To build for production, run `npx ng build`. The output goes to `dist/atm-web`.

> npm 11 may print an `allow-scripts` warning about `msgpackr-extract`. It is an optional native package used by the build cache; the app builds and runs without it.

## API reference

Every route is versioned under `/api/v1`. JSON uses camelCase, enums travel as text, and amounts are decimal numbers with at most 2 decimals.

| Method | Route | Body | Success | Errors |
| --- | --- | --- | --- | --- |
| GET | `/users/me` | — | 200 user, accounts and total balance | 404 |
| GET | `/accounts?page=1&pageSize=20` | — | 200 page of the user's accounts | 400 |
| GET | `/accounts/{id}/transactions?page=1&pageSize=20` | — | 200 page of transactions, newest first | 400, 404 |
| POST | `/accounts/{id}/deposits` | `{ "amount": 100.00 }` | 201 transaction | 400, 404, 409 |
| POST | `/accounts/{id}/withdrawals` | `{ "amount": 50.00 }` | 201 transaction | 400, 404, 409, 422 |
| POST | `/transfers` | `{ "sourceAccountId", "destinationAccountId", "amount" }` | 201 debit and credit transactions | 400, 404, 409, 422 |

- A transaction's `balanceAfter` is the account balance right after it, so no extra call is needed.
- An account that does not exist or belongs to another user returns `404`, so the response does not reveal whether it exists.
- `page` defaults to 1. `pageSize` defaults to 20, with a maximum of 100.
- Unknown JSON fields are rejected with `400`.

## Error responses

Every error follows ProblemDetails (RFC 9457) and has the same shape. That includes errors that are not caused by an exception, such as malformed JSON or an unknown route.

```json
{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "Insufficient funds",
  "status": 422,
  "detail": "Insufficient funds. Available balance: 5000.00; requested amount: 999999.00.",
  "instance": "/api/v1/accounts/019b1a2c-0000-7000-8000-000000001001/withdrawals",
  "code": "InsufficientFunds",
  "incidentId": "01a26d67-764d-7c1f-922b-945143093fcf",
  "traceId": "00-0bd1570be352cdfb1829f48f108a0d53-2cd2459474b4e791-00"
}
```

| Status | `code` | When | `detail` |
| --- | --- | --- | --- |
| 400 | `ValidationFailed` | Invalid input; `errors` lists each field | The rule each field breaks |
| 404 | `NotFound` | The account does not exist or is not yours | What was not found |
| 409 | `Conflict` | A concurrent change to the same account, or a database integrity rule | What to do next, for example "Reload it and try again" |
| 422 | `InsufficientFunds`, `InvalidTransfer` | A business rule is broken | The rule and the values involved |
| 500 | `InternalError` | An unexpected failure | A short message that asks for the incident ID; no internal details |

The frontend shows rule violations (400, 404, 422) with an amber title bar, and technical or connection errors (409, 5xx, no connection) with a red one. Technical errors include the incident ID and a button to copy it.

## Logging and incidents

Serilog writes to the console and to `dbo.Logs`.

Every error response is logged exactly once, with the same `incidentId` the client received:

| Error | Level | What the entry contains |
| --- | --- | --- |
| 4xx caused by an exception | Warning | The full exception: type, message, stack trace and inner exceptions, such as the `SqlException` behind a 409 |
| 5xx | Error | Same as above |
| Error response without an exception | Warning | The error details, without an exception |

Each entry carries `IncidentId`, `ErrorCode`, `StatusCode`, `RequestMethod`, `RequestPath`, `TraceId` and `ErrorDetail`. The whole event, including the exception, is stored as JSON in `LogEvent`. Every money operation is also logged at Information level, with the account, transaction, type and amount.

To find the incident a user reports:

```sql
SELECT TimeStamp, Level, Message, Exception, LogEvent
FROM dbo.Logs
WHERE JSON_VALUE(LogEvent, '$.Properties.IncidentId') = '01a26d67-764d-7c1f-922b-945143093fcf';
```

The sink writes in batches every 5 seconds, so a new entry can take a few seconds to appear.

## Architecture

### Backend: Clean Architecture

```
Atm.Api  ──►  Atm.Application  ──►  Atm.Domain
   │                ▲
   └──►  Atm.Infrastructure ──┘   (implements the ports)
```

| Project | Responsibility |
| --- | --- |
| `Atm.Domain` | Organized by DDD building block: `Aggregates/` (`Account`), `Entities/` (`Entity`, `Transaction`, `User`), `ValueObjects/` (`Money`, `TransferReceipt`), `DomainServices/` (`FundsTransfer`, `ICurrentUser`), `Factories/` (`AccountFactory`, `UserFactory`, `TransactionFactory`, `Guard`) and `RepositoryInterfaces/` (`IAccountRepository`, `ITransactionRepository`, `IUnitOfWork`), plus `Enums/` and `Exceptions/`. No package dependencies. |
| `Atm.Application` | `UseCases/` (one class per operation: deposit, withdraw, transfer, accounts, history, current user), `ApplicationServices/` (`AccountService`, `TransferService`, `UserService`, which expose the use cases to the API), `Commands/` and `Queries/` (inputs), `DTOs/` (outputs), `Validators/` (FluentValidation), `Mappings/` (Mapster), `Abstractions/` (service interfaces and the read port `IAtmReadRepository`) and `Exceptions/`. |
| `Atm.Infrastructure` | `AtmDbContext`, entity configurations, EF repositories, `UnitOfWork`, migrations and seed data. |
| `Atm.Api` | `Controllers/` (thin controllers), `Endpoints/` (`ApiRoutes`, every route as a constant), `HttpRequests/` (request models), `Middlewares/` (`GlobalExceptionHandler`) and `Enums/` (`ErrorCodeEnum`), plus versioning, OpenAPI, CORS, Serilog and the composition root. |

### Frontend: feature-based Clean Architecture

| Folder | Responsibility |
| --- | --- |
| `features/atm/domain` | Models, enums and the `AtmRepository` port. No Angular dependencies. |
| `features/atm/application` | `AtmStateService`: screen state in signals and the money operations. Depends only on ports. |
| `features/atm/infrastructure` | `AtmHttpRepository`, which implements `AtmRepository` with `HttpClient`. |
| `features/atm/presentation` | The page and its components (`AccountList`, `OperationPanel`, `TransactionHistory`). They read signals and call the state service. |
| `core/` | The `ApiError` model, the HTTP error interceptor, the `Notifier` port with `MaterialNotifier` (error dialog and success snack bar), and the layout shell. |

The ports are bound to their implementations in one place each: `provideAtm()` on the route for the repository and state, and `app.config.ts` for notifications.


```bash
dotnet build BackEnd_NET_1.1/Atm.slnx                   # warnings are treated as errors
cd FrontEnd_Angular_1.1/atm-web && npx ng build
```
