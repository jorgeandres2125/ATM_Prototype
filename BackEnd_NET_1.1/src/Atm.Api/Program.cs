using Serilog;
using Atm.Api;
using Atm.Application;
using Atm.Infrastructure;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services
        .AddPresentation(builder.Configuration)
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    var app = builder.Build();

    app.UseSerilogRequestLogging();
    app.UseExceptionHandler();
    app.UseStatusCodePages();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi().WithDocumentPerVersion();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "ATM API v1"));
    }
    else
    {
        app.UseHttpsRedirection();
    }

    app.UseCors(Atm.Api.DependencyInjection.FrontendCorsPolicy);
    app.MapControllers();

    app.Run();
}
catch (Exception exception) when (exception is not HostAbortedException)
{
    Log.Fatal(exception, "The API stopped because of an unhandled error during startup.");
    Environment.ExitCode = 1;
}
finally
{
    Log.CloseAndFlush();
}
