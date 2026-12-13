using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Atm.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000001001"),
                column: "Balance",
                value: 5000.00m);

            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000001002"),
                column: "Balance",
                value: 1500.00m);

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "Balance", "CreatedAt", "Name", "Number", "UserId" },
                values: new object[,]
                {
                    { new Guid("019b1a2c-0000-7000-8000-000000001003"), 10000.00m, new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Investment", "1003", new Guid("019b1a2c-0000-7000-8000-000000000001") },
                    { new Guid("019b1a2c-0000-7000-8000-000000001004"), 750.00m, new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Travel", "1004", new Guid("019b1a2c-0000-7000-8000-000000000001") }
                });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "Id", "AccountId", "Amount", "BalanceAfter", "CounterpartyAccountId", "CreatedAt", "TransferId", "Type" },
                values: new object[,]
                {
                    { new Guid("019b1a2c-0000-7000-8000-000000002001"), new Guid("019b1a2c-0000-7000-8000-000000001001"), 5000.00m, 5000.00m, null, new DateTime(2026, 12, 12, 0, 5, 0, 0, DateTimeKind.Utc), null, "Deposit" },
                    { new Guid("019b1a2c-0000-7000-8000-000000002002"), new Guid("019b1a2c-0000-7000-8000-000000001002"), 1500.00m, 1500.00m, null, new DateTime(2026, 12, 12, 0, 5, 0, 0, DateTimeKind.Utc), null, "Deposit" },
                    { new Guid("019b1a2c-0000-7000-8000-000000002003"), new Guid("019b1a2c-0000-7000-8000-000000001003"), 10000.00m, 10000.00m, null, new DateTime(2026, 12, 12, 0, 5, 0, 0, DateTimeKind.Utc), null, "Deposit" },
                    { new Guid("019b1a2c-0000-7000-8000-000000002004"), new Guid("019b1a2c-0000-7000-8000-000000001004"), 750.00m, 750.00m, null, new DateTime(2026, 12, 12, 0, 5, 0, 0, DateTimeKind.Utc), null, "Deposit" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000002001"));

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000002002"));

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000002003"));

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000002004"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000001003"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000001004"));

            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000001001"),
                column: "Balance",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("019b1a2c-0000-7000-8000-000000001002"),
                column: "Balance",
                value: 0m);
        }
    }
}
