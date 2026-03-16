
var builder = DistributedApplication.CreateBuilder(args);

var vectordb = builder
    .AddQdrant("vectordb")
    .WithDataVolume();

var apiservice = builder.AddProject<Projects.AspireIfus_ApiService>("aspireifus-apiservice")
    .WithHttpHealthCheck("/health")
        .WithReference(vectordb)
        .WaitFor(vectordb);

builder.AddProject<Projects.AspireIfus_WebApp>("aspireifus-webapp")
        .WithExternalHttpEndpoints()
        .WithUrlForEndpoint("https", url => url.DisplayText = "Aspire Ifus (HTTPS)")
        .WithUrlForEndpoint("http", url => url.DisplayText = "Aspire Ifus (HTTP)")
        .WithReference(apiservice)
        .WaitFor(apiservice);

builder.Build().Run();
