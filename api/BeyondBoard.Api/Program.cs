using System.Text;
using BeyondBoard.Api.Controllers;
using BeyondBoard.Api.Data;
using BeyondBoard.Api.Models;
using BeyondBoard.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// --- Databasen ---
// Anslutningssträngen kommer lokalt från user-secrets, i Azure från App Service
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        // Försök igen vid tillfälliga fel, t.ex. när Azure-databasen vaknar ur paus
        sql => sql.EnableRetryOnFailure()));

// --- Identity: användare, hashade lösenord och kontolåsning ---
builder.Services.AddIdentityCore<AppUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;                    // låses efter 5 fel
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15); // i 15 minuter
    })
    .AddEntityFrameworkStores<AppDbContext>();

// --- JWT: kontrollera token i varje anrop ---
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Behåll claim-namnen som de står i token ("sub", "name")
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,            // utgångna token godkänns inte
            ValidateIssuerSigningKey = true,    // signaturen måste stämma
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            NameClaimType = "name"
        };

        // Token ligger i en httpOnly-cookie, inte i Authorization-headern
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies[AuthController.CookieName];
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<TokenService>();

// --- CORS: bara frontenden får anropa API:et, med cookies ---
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins(builder.Configuration["Frontend:Origin"]!)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));   // krävs för att cookien ska följa med

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
}
// Lägger in användare från Seed:Users om de finns i konfigurationen
// (user-secrets lokalt, appinställningar i Azure). Befintliga användare hoppas över.
await DataSeeder.SeedUsersAsync(app.Services, app.Configuration);

app.UseHttpsRedirection();

//Visa React-appens byggda filer (index.html, JS, CSS) från wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("Frontend");
app.UseAuthentication();   // vem är du? (läser token)
app.UseAuthorization();    // får du göra det här? ([Authorize])
app.MapControllers();
//Adresser som inte är API eller en flik skickas till React (tex, /tavla /dokument/3)
app.MapFallbackToFile("index.html");
app.Run();