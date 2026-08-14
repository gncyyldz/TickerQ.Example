using Microsoft.EntityFrameworkCore;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.EntityFrameworkCore.DbContextFactory;
using TickerQ.EntityFrameworkCore.DependencyInjection;
using TickerQ.Example.Configurations;
using TickerQ.Example.Features.Requests;
using TickerQ.Utilities;
using TickerQ.Utilities.Entities;
using TickerQ.Utilities.Interfaces.Managers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTickerQ(options =>
{
    options.AddOperationalStore(efConfiguration =>
    {
        efConfiguration.UseTickerQDbContext<TickerQDbContext>(optionsAction =>
        {
            optionsAction.UseSqlServer(builder.Configuration.GetConnectionString("SQLServer"), sqlServerOptionsAction => sqlServerOptionsAction.MigrationsAssembly(typeof(Program).Assembly.GetName().Name));
        });
    });

    options.AddDashboard(configure => configure.WithBasicAuth(username: "admin", password: "admin"));
    options.AddOperationalStore(configurator => configurator.UseTickerQDbContext<TickerQDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SQLServer"))));
});

var app = builder.Build();

app.MapPost("/orders/schedule-email", async (SendOrderEmailRequest sendOrderEmailRequest, ITimeTickerManager<TimeTickerEntity> timeTickerManager) =>
{
    var result = await timeTickerManager.AddAsync(new TimeTickerEntity
    {
        Function = FunctionNames.SendOrderEmail,
        ExecutionTime = DateTime.UtcNow.AddSeconds(15),
        Request = TickerHelper.CreateTickerRequest(sendOrderEmailRequest)
    });

    return Results.Ok(new
    {
        sendOrderEmailRequest.OrderId,
        jobId = result.Result?.Id
    });
});

app.MapGet("/orders/cleanup-orders", async (ITimeTickerManager<TimeTickerEntity> timeTickerManager) =>
{
    var result = await timeTickerManager.AddAsync(new TimeTickerEntity
    {
        Function = FunctionNames.CleanupOrders,
        ExecutionTime = DateTime.UtcNow.AddSeconds(15)
    });

    return Results.Ok(new
    {
        jobId = result.Result?.Id
    });
});

app.MapPost("/orders/schedule-email/persistence", async (SendOrderEmailRequest sendOrderEmailRequest, ITimeTickerManager<TimeTickerEntity> timeTickerManager) =>
{
    var result = await timeTickerManager.AddAsync(new TimeTickerEntity
    {
        Function = FunctionNames.SendOrderEmail,
        ExecutionTime = DateTime.UtcNow.AddSeconds(5),
        Request = TickerHelper.CreateTickerRequest(sendOrderEmailRequest),
        Retries = 3,
        RetryIntervals = new[] { 30, 120, 600 }
    });

    return Results.Ok(new
    {
        sendOrderEmailRequest.OrderId,
        jobId = result.Result?.Id
    });
});

app.UseTickerQ();

app.Run();
