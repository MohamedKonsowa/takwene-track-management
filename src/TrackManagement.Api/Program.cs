using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TrackManagement.Api.Middleware;
using TrackManagement.Application;
using TrackManagement.Infrastructure;
using TrackManagement.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services
    .AddControllers(options =>
    {
        // Without this, a broken JSON body also returns a confusing "The request field is required." error.
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options =>
    {
        // Enums are sent and received as text: "draft", "pending", ...
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        // Don't put raw serializer error text (which contains internal class names) in 400 responses.
        options.AllowInputFormatterExceptionMessages = false;
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Creates the SQLite database and applies all migrations (including seed data) on startup.
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.UseMiddleware<ExceptionMiddleware>();
app.MapControllers();

app.Run();
