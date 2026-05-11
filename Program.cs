using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using STB_API.Data;
using STB_API.Services;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}
builder.Configuration.AddEnvironmentVariables();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' manquante");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));


var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key manquante");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });


builder.Services.AddCors(options => {
    options.AddPolicy("AllowFlutter", policy => {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


builder.Services.AddHttpClient<OpenRouterService>(client =>
{
    var apiKey = builder.Configuration["OpenRouter:ApiKey"]
        ?? throw new InvalidOperationException("OpenRouter ApiKey manquante.");

    client.BaseAddress = new Uri("https://openrouter.ai/api/v1/");
    client.DefaultRequestHeaders.Authorization = 
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
    client.DefaultRequestHeaders.Add("HTTP-Referer", "https://stb-smart.tn");
    client.DefaultRequestHeaders.Add("X-Title", "STB Smart Assistant");
    
    var timeoutSeconds = int.Parse(builder.Configuration["OpenRouter:TimeoutSeconds"] ?? "30");
    client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
});


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

var app = builder.Build();



// 1. Awel 7aja el CORS bech el Browser ya9bel el request
app.UseCors("AllowFlutter"); 

// 2. Ba3dha Authentication
app.UseAuthentication();
app.UseAuthorization();

// 3. Ekher 7aja el Controllers
app.MapControllers();

app.Run();