using Microsoft.EntityFrameworkCore;
using RealTimeOrderNotification.API.Middleware;
using RealTimeOrderNotification.Application;
using RealTimeOrderNotification.Infrastructure;
using RealTimeOrderNotification.Infrastructure.Notifications;
using RealTimeOrderNotification.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ?? Clean Architecture Service Registration ??
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ?? Middleware Pipeline ??
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Auto-apply migrations in development
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

// Serve the SignalR test page (wwwroot/signalr-test.html)
app.UseStaticFiles();

app.UseHttpsRedirection();
app.MapControllers();

// ?? SignalR Hub Endpoint ??
// Clients connect to /hubs/order-notifications for real-time in-app notifications
app.MapHub<OrderNotificationHub>("/hubs/order-notifications");

app.Run();
