using HomeDirectAPI.Data;
using Microsoft.EntityFrameworkCore;
// FIX: Added missing using statements for compilation (ILogger, Exception, and Linq)
using Microsoft.Extensions.Logging; 
using System;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        // FIX: Explicitly specifying the port (3306) and using the confirmed credentials.
        "server=localhost;port=3306;database=homedirectdb;user=root;password=;",
        new MySqlServerVersion(new Version(10, 4, 28)) // match your server version
    )
);

// Enable CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Angular app URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// -------------------------------------------------------------
// Database Health Check and Migration Application (CRITICAL STEP)
// NOTE: This block is COMMENTED OUT to prevent startup crashes.
// -------------------------------------------------------------
// using (var scope = app.Services.CreateScope())
// {
//     var services = scope.ServiceProvider;
//     try
//     {
//         var context = services.GetRequiredService<AppDbContext>();
//         // Applying pending migrations (creates DB if it doesn't exist)
//         context.Database.Migrate(); 
//         // Optional: Log success
//         app.Logger.LogInformation("Database migration successful.");
//     }
//     catch (Exception ex)
//     {
//         // Log the error. The application can still start, but controllers 
//         // using the DB will fail. This is better than crashing startup.
//         var logger = services.GetRequiredService<ILogger<Program>>();
//         logger.LogError(ex, "An error occurred during database migration or connection.");
//         // Re-throw the error if you want startup to fail loudly for development
//         // throw; 
//     }
// }
// -------------------------------------------------------------

// Swagger for development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS **before** authorization
app.UseCors("AllowAngularApp");

app.UseAuthorization();

// Enable controller routes
app.MapControllers();

// Optional test route (kept for reference)
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

// Single app.Run() call
app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}