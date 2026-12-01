using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using OnlineAuction.Api.Data;
using OnlineAuction.Api.Middleware;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Services;
using OnlineAuction.Api.Storage;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.ListenAnyIP(int.Parse(port));
    });
}

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OnlineAuction.Api", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Вставте ваш JWT токен сюди (слово 'Bearer' додавати не потрібно):"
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
            Array.Empty<string>()
        }
    });
});

// FluentValidation: усі AbstractValidator<> з поточної збірки
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<OnlineAuction.Api.Mappings.MappingProfile>());

// JWT Автентифікація
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "SuperSecretKeyForOnlineAuctionApiWithAtLeast32Chars123456!";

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
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Сервіс генерації токенів
builder.Services.AddSingleton<ITokenService, TokenService>();

// MongoDB-сховища (по одній колекції на сутність)
builder.Services.AddSingleton<IMongoDatabase>(_ => MongoDbClient.Instance.Database);
builder.Services.AddSingleton<IRepository<User>, MongoRepository<User>>();
builder.Services.AddSingleton<IRepository<Seller>, MongoRepository<Seller>>();
builder.Services.AddSingleton<IRepository<AuctionLot>, MongoRepository<AuctionLot>>();
builder.Services.AddSingleton<IRepository<Bid>, MongoRepository<Bid>>();

builder.Services.AddSingleton<ISellerService, SellerService>();
builder.Services.AddSingleton<IAuctionLotService, AuctionLotService>();
builder.Services.AddSingleton<IBidService, BidService>();
builder.Services.AddSingleton<IAuctionService, AuctionService>();
builder.Services.AddHostedService<AuctionClosingService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

// Автентифікація та Авторизація
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapControllers();

app.Run();

public partial class Program { }