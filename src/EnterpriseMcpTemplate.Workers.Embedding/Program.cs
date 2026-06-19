using EnterpriseMcpTemplate.Application;
using EnterpriseMcpTemplate.Infrastructure;
using EnterpriseMcpTemplate.Workers.Embedding;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<EmbeddingBackfillWorker>();

var host = builder.Build();
await host.RunAsync();
