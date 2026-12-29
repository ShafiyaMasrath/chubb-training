using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("WebApplication2Context")
    ?? throw new InvalidOperationException(
        "Connection string 'WebApplication2Context' not found.");

builder.Services.AddDbContext<WebApplication2Context>(options =>
    options.UseSqlServer(connectionString)
           .UseLazyLoadingProxies()
           .LogTo(Console.WriteLine, LogLevel.Information));

// Add services
builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();