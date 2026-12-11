using Scalar.AspNetCore;
using Serilog;
using SupplyHub.Api.Infrastructure;
using SupplyHub.Application;
using SupplyHub.Infrastructure;

// A simple logger for startup, before configuration is loaded
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting SupplyHub API");

    var builder = WebApplication.CreateBuilder(args);

    // ---------- Services ----------
    builder.Services.AddSerilog((services, lc) => lc
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.AddProblemDetails(options =>
    {
        // Add the correlation ID to EVERY ProblemDetails response: 400s, 404s, 409s, 500s
        options.CustomizeProblemDetails = ctx =>
        {
            ctx.ProblemDetails.Instance = $"{ctx.HttpContext.Request.Method} {ctx.HttpContext.Request.Path}";
            ctx.ProblemDetails.Extensions["correlationId"] = ctx.HttpContext.TraceIdentifier;
        };
    });
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    var app = builder.Build();

    // ---------- Pipeline (ORDER MATTERS) ----------
    app.UseMiddleware<CorrelationIdMiddleware>();   // 1. every request gets an ID first
    app.UseSerilogRequestLogging();                 // 2. one summary log line per request
    app.UseExceptionHandler();                      // 3. catches exceptions from everything below

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "SupplyHub API failed to start");
}
finally
{
    Log.CloseAndFlush();   // make sure buffered logs are written before the process exits
}