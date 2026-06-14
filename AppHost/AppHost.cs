var builder = DistributedApplication.CreateBuilder(args);

// Spin up a PostgreSQL container and create the order_management database.
// Aspire injects the connection string into the API via environment variables automatically.
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()   // persist data between runs
    .AddDatabase("order-management");

builder.AddProject<Projects.OrderManagement_Api>("api")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.Build().Run();
