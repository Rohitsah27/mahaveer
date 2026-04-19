using MahaveerReliefAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:5001");

// ✅ Allow larger file uploads (up to 20MB)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.ValueLengthLimit = 20 * 1024 * 1024;
    options.MultipartBodyLengthLimit = 20 * 1024 * 1024; // 20MB
    options.MemoryBufferThreshold = 20 * 1024 * 1024;
});

var environment = builder.Environment;

// Load configuration
builder.Configuration
    .SetBasePath(environment.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Log env
Console.WriteLine($"🚀 Environment: {environment.EnvironmentName}");

// JSON options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = environment.IsDevelopment();
    });

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString);

    if (environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});

// ⭐ FIXED: GLOBAL CORS (working 100% for all environments)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Swagger only in Dev
if (environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
}

var app = builder.Build();

// Dev pipeline
if (environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Mahaveer Relief API v1");
        options.RoutePrefix = "api-docs";
    });

    Console.WriteLine("📚 Swagger available at: /api-docs");
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// ⭐ FIXED: CORS MUST BE HERE (before routing)
app.UseCors("AllowAll");

// Routing + Auth
app.UseRouting();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// ⭐ FIXED: Static files for images (attached_assets)
var attachedAssetsPath = Path.Combine(builder.Environment.ContentRootPath, "..", "client", "attached_assets");

// Production path (Linux)
if (!Directory.Exists(attachedAssetsPath))
{
    attachedAssetsPath = "/var/www/mahaveer-relief/frontend/attached_assets";
}

if (!Directory.Exists(attachedAssetsPath))
{
    Directory.CreateDirectory(attachedAssetsPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(attachedAssetsPath),
    RequestPath = "/attached_assets"
});

// Health
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthyy",
    environment = environment.EnvironmentName,
    timestamp = DateTime.UtcNow
}));

// Info
app.MapGet("/api/info", () => Results.Ok(new
{
    name = "Mahaveer Relief API",
    version = "1.0.0",
    environment = environment.EnvironmentName
}));

app.Run("http://0.0.0.0:5001");
