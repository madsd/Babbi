var builder = DistributedApplication.CreateBuilder(args);

// External storage connection (Azurite started externally)
var storage = builder.AddConnectionString("Storage");

// API Service
var apiService = builder.AddProject<Projects.Babbi_ApiService>("apiservice")
    .WithReference(storage)
    .WithExternalHttpEndpoints();

// Web Frontend
builder.AddProject<Projects.Babbi_Web>("webfrontend")
    .WithReference(apiService)
    .WithExternalHttpEndpoints();

builder.Build().Run();
