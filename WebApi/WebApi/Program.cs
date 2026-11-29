using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using WebApi.Helper;
using WebApi.Interfaces;
using WebApi.Models;
using WebApi.Services;
using CloudinaryDotNet;

var builder = WebApplication.CreateBuilder(args);

var apiKey = builder.Configuration[
    "CloudinarySettings:ApiKey"
];

var apiSecret = builder.Configuration[
    "CloudinarySettings:ApiSecret"
];

Console.WriteLine(
    $"API Key terbaca: {!string.IsNullOrWhiteSpace(apiKey)}"
);

Console.WriteLine(
    $"API Secret terbaca: {!string.IsNullOrWhiteSpace(apiSecret)}"
);

if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new Exception("Cloudinary API Key belum terbaca!");
}

if (string.IsNullOrWhiteSpace(apiSecret))
{
    throw new Exception("Cloudinary API Secret belum terbaca!");
}
var account = new Account(
    "evyw0wkc",
    apiKey,
    apiSecret
);

var cloudinary = new Cloudinary(account);

builder.Services.AddSingleton(cloudinary);
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddScoped<IKaryawan, KaryawanService>();
builder.Services.AddScoped<IUser, UserService>();
builder.Services.AddScoped<ICustomer, CustomerService>();
builder.Services.AddScoped<ICategory, CategoryService>();
builder.Services.AddScoped<IOrder, OrderService>();
builder.Services.AddScoped<IOrderDetail, OrderDetailService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<EncryptionService>();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "WebApi",
            Version = "v1"
        });

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type = SecuritySchemeType.Http,

            Scheme = "bearer",

            BearerFormat = "JWT",

            In = ParameterLocation.Header,

            Description = "Masukkan JWT Token"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference =
                        new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });
});

var jwtSettings = builder.Configuration.GetSection("Jwt");

var key = Encoding.UTF8.GetBytes(
    jwtSettings["Key"]!
);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "WebApi",

                ValidateAudience = true,
                ValidAudience = "WebApiUser",

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(key),

                ClockSkew = TimeSpan.Zero
            };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Cookies["access_token"];
                Console.WriteLine(token);
                Console.WriteLine($"JWT Cookie ditemukan: {!string.IsNullOrEmpty(token)}");

                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:4200",
                "https://frontend-angular-41a.pages.dev"
                )
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});
builder.Services.AddScoped<JwtTokenGenerator>();
var app = builder.Build();

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AllowAngular");

app.UseAuthentication();

app.UseAuthorization();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.Run();