using Scalar.Aspire;


var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.Streamline_Api>("api");

var scalar = builder.AddScalarApiReference();

scalar.WithApiReference(api);

builder.Build().Run();