using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ModulbankContest.Api.Data;
using ModulbankContest.Api.Options;
using ModulbankContest.Api.Services;
using ModulbankContest.Api.Validators;
using Serilog;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.Configure<OperationsOptions>(
    builder.Configuration.GetSection(OperationsOptions.SectionName));
builder.Services.Configure<DatabaseOptions>(
    builder.Configuration.GetSection(DatabaseOptions.SectionName));

builder.Services.AddDbContext<OperationsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("OperationsDatabase")));

builder.Services.AddScoped<IOperationService, OperationService>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateOperationRequestValidator>();
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>()?.ApplyMigrationsOnStartup == true)
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<OperationsDbContext>();
    await dbContext.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
}

app.MapControllers();

app.Run();

public partial class Program;
