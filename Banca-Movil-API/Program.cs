using System.Text.Json;
using Banca_Movil_API.Context;
using Banca_Movil_API.Infrastructure.TapTap;
using Banca_Movil_API.Options;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile(
    $"appsettings.{builder.Environment.EnvironmentName}.local.json",
    optional: true,
    reloadOnChange: true);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower;
    });

builder.Services.AddOpenApi();

builder.Services.AddDbContext<ActualCoreBoroContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseMySql(connectionString, ServerVersion.Parse("5.7.44-mysql"));
});

builder.Services.AddMediatR(typeof(Program).Assembly);

builder.Services.Configure<TapTapOptions>(builder.Configuration.GetSection(TapTapOptions.SectionName));
builder.Services.AddSingleton<ITapTapCatalogStore, FileTapTapCatalogStore>();
builder.Services.AddScoped<TapTapCatalogSyncService>();
builder.Services.AddHttpClient<TapTapStoreApiClient>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<TapTapOptions>>().Value;
    client.Timeout = TimeSpan.FromSeconds(Math.Clamp(options.HttpTimeoutSeconds, 10, 300));
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Banca-Movil-API/1.0");
});

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference("/docs", options =>
{
    options.WithTitle("Banca-Movil-API");
    options.WithOpenApiRoutePattern("/openapi/{documentName}.json");
});

app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/docs"));

app.Run();
