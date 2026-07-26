using HabitBreaker.Application.Interfaces;
using HabitBreaker.Application.Services;
using HabitBreaker.ConsoleApp;
using HabitBreaker.ConsoleApp.Commands;
using HabitBreaker.ConsoleApp.Input;
using HabitBreaker.ConsoleApp.Menus;
using HabitBreaker.ConsoleApp.Output;
using HabitBreaker.Domain.Settings;
using HabitBreaker.Infrastructure.Persistence;
using HabitBreaker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("HabitBreaker") ?? throw new InvalidOperationException("Connection string 'HabitBreaker' was not found.");

//builder.Services.Configure<HabitSettings>(builder.Configuration.GetSection("HabitSettings"));

var settings = new HabitSettings();

builder.Configuration
    .GetSection(nameof(HabitSettings))
    .Bind(settings);

builder.Services.AddSingleton(settings);

builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddTransient<IHabitRepository, SqliteHabitRepository>();
builder.Services.AddTransient<IHabitService, HabitService>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddTransient<CreateHabitCommand>();
builder.Services.AddTransient<ListHabitsCommand>();

builder.Services.AddSingleton<IConsoleInput, ConsoleInput>();
builder.Services.AddSingleton<IConsoleOutput, ConsoleOutput>();
builder.Services.AddSingleton<MenuCommands>();

builder.Services.AddTransient<MainMenu>();
builder.Services.AddTransient<ConsoleApplication>();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);



using IHost host = builder.Build();

await InitializeDatabaseAsync(host.Services);

ConsoleApplication application = host.Services.GetRequiredService<ConsoleApplication>();

await application.RunAsync();

static async Task InitializeDatabaseAsync(IServiceProvider services)
{
    var factory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();

    await using var context = await factory.CreateDbContextAsync();

    //await context.Database.MigrateAsync();
    await context.Database.EnsureCreatedAsync();
}