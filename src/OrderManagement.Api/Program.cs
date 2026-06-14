using JasperFx;
using JasperFx.Events.Daemon;
using JasperFx.Events.Projections;
using Marten;
using Marten.Events.Projections;
using OrderManagement.Api.Projections;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("Postgres")
        ?? throw new InvalidOperationException("Connection string 'Postgres' is missing."));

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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapWolverineEndpoints();

// RunJasperFxCommands enables the CLI (dotnet run -- db-apply, describe, etc.)
// and falls through to app.RunAsync() when no command-line argument is given.
return await app.RunJasperFxCommands(args);

public partial class Program { }
