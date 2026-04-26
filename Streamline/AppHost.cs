using Scalar.Aspire;


var builder = DistributedApplication.CreateBuilder(args);


// services
var postgres = builder.AddPostgres("appdb").WithDataVolume();
var redis = builder.AddRedis("appCache").WithRedisInsight().WithDataVolume();
var mongodb = builder.AddMongoDB("appMongo").WithMongoExpress().WithDataVolume();

// api resources
var api = builder.AddProject<Projects.Streamline_Api>("api")
    .WithReference(postgres)
    .WithReference(redis)
    .WithReference(mongodb)
    .WaitFor(postgres)
    .WaitFor(redis)
    .WaitFor(mongodb);

var scalar = builder.AddScalarApiReference();

scalar.WithApiReference(api);

builder.Build().Run();