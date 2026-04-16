using HotelManagement.API.Data;
using HotelManagement.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ─── JWT Settings ───────────────────────────────────────────────────────────
var jwtKey    = builder.Configuration["Jwt:Key"]    ?? "SuperSecretHotelManagementKey2024!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "HotelManagement.API";
var jwtAud    = builder.Configuration["Jwt:Audience"] ?? "HotelManagement.Client";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtIssuer,
            ValidAudience            = jwtAud,
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// ─── CORS (allow Angular dev server) ────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// ─── Application Services ────────────────────────────────────────────────────
builder.Services.AddSingleton<InMemoryDataStore>();
builder.Services.AddScoped<IHotelService,   HotelService>();
builder.Services.AddScoped<IRoomService,    RoomService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IAuthService,    AuthService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ─── Swagger with JWT support ────────────────────────────────────────────────
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Hotel Management API",
        Version     = "v1",
        Description = "Full-featured Hotel Management REST API with JWT auth and in-memory data store.",
        Contact     = new OpenApiContact { Name = "Hotel Management Team" }
    });

    // Allow pasting the bearer token directly in Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Enter your JWT token — e.g. eyJhbGc..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ─── Configuration ───────────────────────────────────────────────────────────
builder.Services.AddSingleton(new Dictionary<string, string>
{
    { "Jwt:Key",      jwtKey    },
    { "Jwt:Issuer",   jwtIssuer },
    { "Jwt:Audience", jwtAud    }
});

var app = builder.Build();

// ─── Middleware pipeline ─────────────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hotel Management API v1");
    c.RoutePrefix = string.Empty;   // Swagger at root: http://localhost:5001
    c.DocumentTitle = "Hotel Management API";
});

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
