using System.Text;
using Backend.Services;
using Backend.Settings;
using Backend.Data; // Ensure this is here!
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore; // Required for UseMySql
using DotNetEnv;

// Load environment variables from .env file
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// 1. Configure MySQL Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//if using mysql
//builder.Services.AddDbContext<QuizDbContext>(options =>
//  options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

//if using sqlite
builder.Services.AddDbContext<QuizDbContext>(options =>
    options.UseSqlite(connectionString));
// 2. Register Services
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<SeedService>();

// 3. Configure JWT settings from environment variables
builder.Services.Configure<JwtSettings>(options =>
{
    options.SecretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
        ?? builder.Configuration["Jwt:SecretKey"]!;
    options.Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
        ?? builder.Configuration["Jwt:Issuer"]!;
    options.Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
        ?? builder.Configuration["Jwt:Audience"]!;
    options.ExpiryInHours = int.Parse(Environment.GetEnvironmentVariable("JWT_EXPIRY_HOURS")
        ?? builder.Configuration["Jwt:ExpiryInHours"] ?? "24");
});

// 4. Configure JWT Authentication
var jwtSecretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
    ?? builder.Configuration["Jwt:SecretKey"]!;
var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
    ?? builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
    ?? builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSecretKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 5. Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// 6. AUTO-SEED DATA (Crucial for MySQL)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var seedService = services.GetRequiredService<SeedService>();
        await seedService.SeedDataAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while seeding: {ex.Message}");
    }
}

// 7. Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();