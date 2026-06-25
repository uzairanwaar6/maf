var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.MinimalAgent>("minimalagent");

builder.Build().Run();
