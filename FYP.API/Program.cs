
using FYP.API.Data;
using FYP.API.Hubs;
using FYP.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSignalR();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<FYPDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add services
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<AdminInitializer>();

// Configure JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opts =>
    {
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["AppSettings:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["AppSettings:Audience"],
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:Token"]!)
            ),
            ValidateIssuerSigningKey = true
        };
    });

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
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });


builder.Services.AddOpenApi();


var app = builder.Build();
app.UseCors("AllowReactApp");
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<FYPDbContext>();

        // 1. Apply any pending database migrations (Mandatory for deployment)
        context.Database.Migrate();

        // 2. Seed the Administrator if they don't exist
        var initializer = services.GetRequiredService<AdminInitializer>();
        await initializer.SeedAdminUser();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during database migration or seeding.");
        // In a real application, you might want to stop startup here.
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
// Authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Routes and Hubs
app.MapHub<FYP.API.Hubs.SignalingHub>("/hubs/signaling");
app.MapControllers();


var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";

// Listen on all network interfaces (0.0.0.0) on the specified port
app.Run($"http://0.0.0.0:{port}");
