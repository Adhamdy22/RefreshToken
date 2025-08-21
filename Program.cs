
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RefreshToken.Data;
using RefreshToken.DTOS;
using RefreshToken.Extensions;
using RefreshToken.Models;
using RefreshToken.Services;
using System.Text;





var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Configuration - Load JWT options
var jwtSettingsSection = builder.Configuration.GetSection("JWT");
var jwtSettings = jwtSettingsSection.Get<JWTOptions>();
builder.Services.Configure<JWTOptions>(jwtSettingsSection);

// 2️⃣ Database - Configure EF Core + Identity
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Adham")));

builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 3️⃣ DI - Register Auth service
builder.Services.AddScoped<IAuthService, AuthService>();


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
        ClockSkew = TimeSpan.Zero,
    };
});
// 5️⃣ Authorization
builder.Services.AddAuthorization();

// 6️⃣ Swagger - Enable JWT auth support in Swagger
builder.Services.AddSwaggerGen();

// 7️⃣ Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors("AllowAngular"); // Add this BEFORE app.UseAuthentication();

// 8️⃣ Middleware pipeline
app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 9️⃣ Seed Roles
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedRolesAsyncHelpers.SeedRolesAsync(services);
}

app.Run();
