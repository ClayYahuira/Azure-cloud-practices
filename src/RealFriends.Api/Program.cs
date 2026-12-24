using Microsoft.EntityFrameworkCore;
using RealFriends.Api.Data;
using RealFriends.Api.Endpoints;
using Azure.Storage.Queues;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("sql"),
        sql => sql.EnableRetryOnFailure(maxRetryCount: 10));
});

builder.Services.AddSingleton(new QueueClient(
    builder.Configuration.GetConnectionString("storage"),
    "send-code",
    new QueueClientOptions {MessageEncoding = QueueMessageEncoding.Base64 }));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    var queue = app.Services.GetRequiredService<QueueClient>();
    await queue.CreateIfNotExistsAsync();
}

app.UseHttpsRedirection();
app.MapHealthChecks("/health");
app.MapGet("/version", (IConfiguration c) => Results.Ok(new { version = c["APP_VERSION"] ?? "unset" }));

app.MapLoginEndpoints();
app.Run();