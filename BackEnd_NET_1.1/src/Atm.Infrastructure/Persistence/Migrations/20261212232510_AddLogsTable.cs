using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Atm.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Table written by Serilog (Serilog.Sinks.MSSqlServer, autoCreateSqlTable false). It is not a domain entity, so it
    /// is not part of the DbContext. Its columns must match columnOptionsSection in appsettings.json; each full event is
    /// stored as JSON in LogEvent.
    /// </summary>
    public partial class AddLogsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TABLE dbo.Logs
                (
                    Id              INT IDENTITY(1, 1) NOT NULL,
                    TimeStamp       DATETIME2          NOT NULL,
                    Level           NVARCHAR(16)       NOT NULL,
                    Message         NVARCHAR(MAX)      NULL,
                    MessageTemplate NVARCHAR(MAX)      NULL,
                    Exception       NVARCHAR(MAX)      NULL,
                    LogEvent        NVARCHAR(MAX)      NULL,
                    CONSTRAINT PK_Logs PRIMARY KEY CLUSTERED (Id),
                    CONSTRAINT CK_Logs_LogEvent_IsJson CHECK (LogEvent IS NULL OR ISJSON(LogEvent) = 1)
                );
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS dbo.Logs;");
        }
    }
}
