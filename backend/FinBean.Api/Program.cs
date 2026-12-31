using FinBean.Api.Middlewares;
using FinBean.Api.OpenApi;
using FinBean.Api.Options.HeaderOptions;
using FinBean.Authentication;
using FinBean.Core;
using FinBean.Database;
using FinBean.Exceptions.Middlewares;
using FinBean.Logging;
using FinBean.Logging.Utilities;
using Scalar.AspNetCore;

await using var logger = ConsoleLoggerUtility.GetNewConsoleLogger();

try
{
    logger.Information("Starting web host");
    var builder = WebApplication.CreateBuilder(args);

    logger.Information("Add header options");
    builder.Services.AddHeaderOptions();

    logger.Information("Add logging");
    builder.Services.AddAppLogging();

    logger.Information("Add database");
    builder.Services.AddDatabaseOptions().AddDatabaseContext().AddDatabaseRepositories();

    logger.Information("Add authentication");
    builder.Services.AddKeycloakOptions().AddKeycloakAuthentication().AddCurrentUserService();

    logger.Information("Add services");
    builder.Services.AddCoreServices();

    logger.Information("Add problem details");
    builder.Services.AddProblemDetails().AddExceptionHandler<ExceptionHandlerMiddleware>();

    logger.Information("Add controllers");
    builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    logger.Information("Add openapi");
    builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

    logger.Information("Build app");
    var app = builder.Build();

// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options =>
            options.AddPreferredSecuritySchemes(BearerSecuritySchemeTransformer.SchemeName));
    }

    logger.Information("Run add middlewares");
    app.UseMiddleware<CorrelationIdMiddleware>();

    app.UseExceptionHandler();
    app.UseStatusCodePages();

    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();


    app.MapControllers();

    logger.Information("Run app");
    app.Run();
}
catch (HostAbortedException)
{
    // Thrown on purpose by EF Core tooling (dotnet ef ...) after it has built the host.
    logger.Information("Host aborted by tooling");
}
catch (Exception exception)
{
    logger.Error(exception, "Host terminated unexpectedly");
    Environment.ExitCode = 1;
}