var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.Labs_ApiService>("apiservice");

builder.AddProject<Projects.Labs_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService);

builder.Build().Run();
