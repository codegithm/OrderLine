using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;
using OrderLineItemsApi.Application.Extensions;
using OrderLineItemsApi.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// CORS Configuration - Allow frontend to call API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",    // Next.js dev server
                "https://localhost:3000",
                "http://localhost:3001",    // Docker frontend
                "https://localhost:3001",
                "http://localhost:5000",    // API self-reference (for Swagger)
                "https://localhost:5000"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithExposedHeaders("X-Total-Count"); // Expose pagination header to frontend
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Orders.Read", policy => policy.RequireRole("Orders.Read"));
    options.AddPolicy("Orders.Write", policy => policy.RequireRole("Orders.Write"));
    options.AddPolicy("Orders.Admin", policy => policy.RequireRole("Orders.Admin"));
});


builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "OrderLineItems API", Version = "v1" });

    var instance = builder.Configuration["AzureAd:Instance"] ?? "https://login.microsoftonline.com/";
    var tenantId = builder.Configuration["AzureAd:TenantId"] ?? string.Empty;
    var clientId = builder.Configuration["AzureAd:ClientId"] ?? string.Empty;

    var authUrl = new Uri($"{instance}{tenantId}/oauth2/v2.0/authorize");
    var tokenUrl = new Uri($"{instance}{tenantId}/oauth2/v2.0/token");

    options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = authUrl,
                TokenUrl = tokenUrl,
                Scopes = new Dictionary<string, string>
                {
                    [$"api://{clientId}/.default"] = "Access API as user"
                }
            }
        }
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [ new OpenApiSecurityScheme { Reference = new OpenApiReference{ Type = ReferenceType.SecurityScheme, Id = "oauth2" } } ] =
            new[] { $"api://{clientId}/.default" }
    });
});

// Add Application and Infrastructure services
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// CORS must be FIRST - before any other middleware to ensure headers on errors too
app.UseCors("AllowFrontend");

// Global exception handler to ensure CORS headers are sent even on errors
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        
        var error = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        var exception = error?.Error;
        
        var isDevelopment = app.Environment.IsDevelopment() || 
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        
        var response = new
        {
            error = "An error occurred",
            message = isDevelopment ? exception?.Message : "Internal server error",
            details = isDevelopment ? exception?.StackTrace : null
        };
        
        await context.Response.WriteAsJsonAsync(response);
    });
});

// Configure the HTTP request pipeline.
// Enable Swagger in all environments for easier debugging
app.UseSwagger();
app.UseSwaggerUI(o =>
{
    var clientId = builder.Configuration["AzureAd:ClientId"] ?? string.Empty;
    o.SwaggerEndpoint("/swagger/v1/swagger.json", "OrderLineItems API v1");
    o.OAuthClientId(clientId);
    o.OAuthUsePkce();
    o.OAuthScopes($"api://{clientId}/.default");
});

// Only use HTTPS redirection when not in container (check for ASPNETCORE_URLS without https)
var urls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "";
if (!urls.Contains("http://+:8080") && !urls.Contains("http://+:80"))
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// Health endpoint
app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));

// Apply EF Core migrations and seed data (controlled by environment)
await app.ApplyMigrationsAndSeedAsync();

app.Run();
