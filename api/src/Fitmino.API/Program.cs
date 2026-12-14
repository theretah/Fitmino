using Fitmino.API;
using Fitmino.Application;
using Fitmino.Infrastructure;
using Fitmino.Infrastructure.Ai;
using Fitmino.Infrastructure.Ai.GptLuna;
using Fitmino.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>(optional: true);
}

var config = builder.Configuration;

//var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";

builder
    .Services.AddApplication()
    .AddInfrastrucure(config, AiEnum.GptLuna)
    .AddPersistence(
        configuration: config,
        connectionString: config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.")
    )
    .AddApiServices(config);

//builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.UseInPipeline();
await app.RunAsync();
