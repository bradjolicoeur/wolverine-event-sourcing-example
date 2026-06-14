using JasperFx;
using JasperFx.Events.Daemon;
using JasperFx.Events.Projections;
using Marten;
using Marten.Events.Projections;
using OrderManagement.Api.Infrastructure;
using OrderManagement.Api.Projections;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);

// Aspire service defaults: OpenTelemetry, health checks, service discovery
builder.AddServiceDefaults();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// When running via the Aspire AppHost, the connection string is injected automatically
// via environment variable (ConnectionStrings__order-management).
// The fallback is used when running the API directly without Aspire.
builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("order-management")
        ?? builder.Configuration.GetConnectionString("Postgres")
        ?? throw new InvalidOperationException(
            "No connection string found. Run via Aspire AppHost or set ConnectionStrings:Postgres in appsettings."));

    // Development only — create or update schema objects automatically.
    // Use AutoCreate.None in production and run migrations explicitly via the CLI.
    opts.AutoCreateSchemaObjects = AutoCreate.CreateOrUpdate;

    // Inline projection — OrderSummary is updated synchronously during SaveChangesAsync.
    // Queries against OrderSummary are always consistent with the event stream.
    opts.Projections.Add<OrderSummaryProjection>(ProjectionLifecycle.Inline);

    // Async projection — OrderTimeline runs in the background via Wolverine's daemon.
    // Small lag after write; doesn't slow down command processing.
    opts.Projections.Add<OrderTimelineProjection>(ProjectionLifecycle.Async);

    // Performance optimization: use the identity map when loading aggregates for write.
    opts.Projections.UseIdentityMapForAggregates = true;
})
// Lightweight sessions skip the identity map for document reads — better perf for queries.
.UseLightweightSessions()
// Starts the async projection daemon.
// Solo = single process (dev/test). Use HotCold for multi-node production deployments.
.AddAsyncDaemon(DaemonMode.Solo)
// Wires Wolverine's durable outbox into Marten's PostgreSQL database.
// Events appended to Marten and messages published through Wolverine commit atomically.
.IntegrateWithWolverine();

builder.Host.UseWolverine(opts =>
{
    // Automatically wraps any handler or endpoint that uses IDocumentSession
    // with transactional middleware — calls SaveChangesAsync after the handler completes.
    opts.Policies.AutoApplyTransactions();

    // Wolverine discovers handlers and endpoints in this assembly automatically.
    opts.Discovery.IncludeAssembly(typeof(Program).Assembly);
});

builder.Services.AddWolverineHttp();

var app = builder.Build();

app.MapDefaultEndpoints(); // Aspire health check and liveness endpoints

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HttpExceptionMiddleware.OnException methods are code-generated into every
// endpoint's try/catch by Wolverine at startup — no runtime overhead.
app.MapWolverineEndpoints(opts =>
    opts.AddMiddleware(typeof(HttpExceptionMiddleware)));

// RunJasperFxCommands enables the CLI (dotnet run -- db-apply, describe, etc.)
// and falls through to app.RunAsync() when no command-line argument is given.
return await app.RunJasperFxCommands(args);

public partial class Program { }
