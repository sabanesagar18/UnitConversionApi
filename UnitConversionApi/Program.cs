using System.Reflection;
using Microsoft.OpenApi.Models;
using UnitConversionApi.Filters;
using UnitConversionBusiness;
using UnitConversionBusiness.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// =============================================================================
// Service Registration
// =============================================================================

// Register business services
builder.Services.AddScoped<IUnitConversionService, UnitConversionService>();

// Register filters
builder.Services.AddScoped<GlobalExceptionFilter>();
builder.Services.AddScoped<ModelValidationFilter>();
builder.Services.AddScoped<RequestLoggingFilter>();

// Configure controllers with filters
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
    options.Filters.Add<ModelValidationFilter>();
    options.Filters.Add<RequestLoggingFilter>();
});

// Disable automatic 400 response for invalid models (we handle it with our filter)
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

// =============================================================================
// Swagger Configuration
// =============================================================================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Unit Conversion API",
        Version = "v1",
        Description = "A RESTful API for converting values between different units of measurement.",
        Contact = new OpenApiContact
        {
            Name = "API Support",
            Email = "support@example.com"
        }
    });

    // Include XML comments for Swagger documentation
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// =============================================================================
// CORS Configuration (for real-world scenarios)
// =============================================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// =============================================================================
// Build Application
// =============================================================================

var app = builder.Build();

// =============================================================================
// Middleware Pipeline
// =============================================================================

// Enable Swagger in all environments (can be restricted in production)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Unit Conversion API v1");
    options.RoutePrefix = "swagger";
});

// HTTPS redirection
app.UseHttpsRedirection();

// CORS
app.UseCors("AllowAll");

// Authorization (even if not used, good to have in pipeline)
app.UseAuthorization();

// Map controllers
app.MapControllers();

// =============================================================================
// Application Startup
// =============================================================================

app.Logger.LogInformation("Unit Conversion API started at {Time}", DateTime.UtcNow);

app.Run();
