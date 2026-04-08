var builder = DistributedApplication.CreateBuilder(args);

var prometheus = builder.AddContainer("prometheus", "prom/prometheus")
    .WithBindMount("../prometheus/prometheus.yml", "/etc/prometheus/prometheus.yml")
    .WithEndpoint(9090, 9090, name: "prometheus-http", scheme: "http");

builder.AddContainer("grafana", "grafana/grafana")
    .WithBindMount("../grafana/provisioning", "/etc/grafana/provisioning")
    .WithEndpoint(3000, 3000, name: "grafana-http", scheme: "http")
    .WithEnvironment("GF_AUTH_ANONYMOUS_ENABLED", "true")
    .WithEnvironment("GF_AUTH_ANONYMOUS_ORG_ROLE", "Admin")
    .WaitFor(prometheus);

var apiService = builder.AddProject<Projects.AspireAppDemo_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.AspireAppDemo_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
