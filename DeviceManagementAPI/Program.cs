using Microsoft.Data.SqlClient;
using DeviceManagementAPI.Middlewares;
using DeviceManagementAPI.Services;
using DeviceManagementAPI.Services.Interfaces;
using DeviceManagementAPI.Controllers;
using DeviceManagementAPI.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Enable CORS for React 
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// DB Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddScoped(sp => new SqlConnection(connectionString));

// Repositories
//builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
//builder.Services.AddScoped<ISignalMeasurementRepository, SignalMeasurementRepository>();

// Register controllers for DI (so Minimal API can inject them)
builder.Services.AddScoped<AssetController>();

var app = builder.Build();

// Error Handling Middleware
app.UseGlobalExceptionHandler();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");

app.UseHttpsRedirection();

app.UseAuthorization();


app.MapGet("/asset", async (AssetController ctrl) =>
{
    return Results.Ok(await ctrl.GetAllAssets());
});

app.MapGet("/asset/{id:int}", async (int id, AssetController ctrl) =>
{
    var asset = await ctrl.GetAssetById(id);
    return asset is null ? Results.NotFound() : Results.Ok(asset);
});

app.MapPost("/asset", async (AssetRequestDTO dto, AssetController ctrl) =>
{
    return Results.Ok(await ctrl.AddAsset(dto));
});

app.MapPut("/asset/{id:int}", async (int id, AssetRequestDTO dto, AssetController ctrl) =>
{
    var updated = await ctrl.UpdateAsset(id, dto);
    return updated ? Results.NoContent() : Results.NotFound();
});

app.MapDelete("/asset/{id:int}", async (int id, AssetController ctrl) =>
{
    var deleted = await ctrl.DeleteAsset(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});


app.Run();
