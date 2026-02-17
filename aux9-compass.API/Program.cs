using aux9_compass.API.Auth;
using aux9_compass.API.AutoMapperProfile;
using aux9_compass.API.BAL;
using aux9_compass.API.Helpers;
using aux9_compass.API.Interfaces;
using aux9_compass.API.Interfaces.Helpers;
using aux9_compass.API.Middleware;
using aux9_compass.API.Swagger;
using aux9_compass.DAL;
using aux9_compass.DAL.Interfaces;
using aux9_compass.DAL.Models;
using aux9_compass.DAL.Respositories;
using Ganss.Xss;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IO.Compression;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// Firebase
try
{
    FirebaseConfig.Init(config);
}
catch
{
    // Skip Firebase init locally if credentials are unavailable.
}

// Controllers + JSON
builder.Services
    .AddControllers()
    .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// AutoMapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);

// DbContext
builder.Services.AddDbContext<CompassDbContext>(o =>
    o.UseSqlServer(config.GetConnectionString("CompassDb")));
builder.Services.AddDbContext<ArxCompassContext>(o =>
    o.UseSqlServer(config.GetConnectionString("CompassDb")));

// DI graph
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICompassCenterRepository, CompassCenterRepository>();
builder.Services.AddScoped<IAuthorizationRepository, AuthorizationRepository>();
builder.Services.AddScoped<IPayerMasterListRepository, PayerMasterListRepository>();

builder.Services.AddScoped<ICompassCenterManager, CompassCenterManager>();
builder.Services.AddScoped<IPayerMasterListManager, PayerMasterListManager>();
builder.Services.AddScoped<IAuthManager, AuthManager>();

builder.Services.AddSingleton<IClaimsHelper, ClaimsHelper>();
builder.Services.AddSingleton<IHtmlSanitizer, HtmlSanitizer>();
builder.Services.AddHttpContextAccessor();

// AuthN/AuthZ (Firebase JWT)
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = config["Authentication:Firebase:Authority"];
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuers = new List<string> { config["Authentication:Firebase:Issuer"] ?? string.Empty },
            ValidateAudience = true,
            ValidAudiences = new List<string> { config["Authentication:Firebase:Audience"] ?? string.Empty },
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RequireExpirationTime = true,
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization(options =>
    options.AddPolicy("admin", policy => policy.RequireClaim("admin")));

// Memory cache
builder.Services.AddMemoryCache(options =>
{
    options.SizeLimit = 10_000;
    options.ExpirationScanFrequency = TimeSpan.FromMinutes(2);
});

// Response compression
builder.Services.AddResponseCompression(o =>
{
    o.EnableForHttps = true;
    o.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
    {
        "application/json",
        "application/problem+json",
        "text/plain",
        "text/xml",
        "application/xml"
    });
});
builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = CompressionLevel.Optimal);
builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);

// Swagger
var showSwagger = config.GetValue<bool>("ShowSwagger");
if (showSwagger)
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Version = "1.0",
            Description = "aux9-api-compass",
            Title = "AUX9 Compass API"
        });

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme.",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                new List<string>()
            }
        });

        c.OperationFilter<ActiveAuthOperationFilter>();
    });
}

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseStatusCodePages();
app.UseHttpsRedirection();

app.UseRouting();
app.UseResponseCompression();

app.UseAuthentication();
app.UseAuthorization();

app.UseRequestLogging();

if (showSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AUX9 Compass API V1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "AUX9 Compass API Documentation";
        c.DefaultModelsExpandDepth(-1);
        c.DisplayRequestDuration();
    });
}

app.MapControllers();

app.Run();
