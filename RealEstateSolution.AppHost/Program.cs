var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.BlazorApp4>("blazorapp4");

builder.Build().Run();
