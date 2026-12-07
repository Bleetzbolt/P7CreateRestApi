using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using P7CreateRestApi;
using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Implementation;
using P7CreateRestApi.Repositories.Interface;
using P7CreateRestApi.Services.Implementations;
using P7CreateRestApi.Services.Interfaces;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//Choose DTO controller using generic service or standards services

AppConfig.UseGenericServices = true;

//Add Logging

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();


//Add SeriLog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()

    // Ignorer les journaux techniques de Microsoft
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)

    // Ignorer les journaux techniques d'Entity Framework
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)



    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30)
    .CreateLogger();

builder.Host.UseSerilog();


//ConfigurationManager configuration = builder.Configuration;

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Entrez votre token JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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

builder.Services.AddDbContext<LocalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Implémentation d'Identity
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<LocalDbContext>()
    .AddDefaultTokenProviders();

//Implémentation de AddAuthentication et AddJwTBearer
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
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!)),
            ClockSkew = TimeSpan.Zero
        };
    });

//Dependency injection:
//Implementation of repository interface
builder.Services
    .AddScoped<IBidService, BidService>()
    .AddScoped<ICurveService, CurveService>()
    .AddScoped<IRatingService, RatingService>()
    .AddScoped<IRuleNameService, RuleNameService>()
    .AddScoped<ITradeService, TradeService>()
    .AddScoped<IUserService, UserService>()
    .AddScoped<ITokenService, TokenService>()
//implementation of generic Service
    .AddScoped<IGenericServices, GenericServices>()

//Implementation of repository 
     .AddScoped<IBidRepository, BidRepository>()
    .AddScoped<ICurveRepository, CurveRepository>()
    .AddScoped<IRatingRepository,RatingRepository>()
    .AddScoped<IRuleNameRepository,RuleNameRepository>()
    .AddScoped<ITradeRepository,TradeRepository>()
    .AddScoped<IUserRepository,UserRepository>()
    
//Implementation of generic repository
    .AddScoped<IGenericRepository, GenericRepository>();



var app = builder.Build();

//Get HTTP status code 400 & 401 generate by ApiController
app.Use(async (context, next) =>
{
    await next();

    if (context.Response.StatusCode == 400)
    {
        app.Logger.LogWarning(
            "HTTP 400 - Bad Request : {Method} {Path}",
            context.Request.Method,
            context.Request.Path);
    }
    if (context.Response.StatusCode == 401)
    {
        app.Logger.LogWarning(
            "HTTP 401 - Unauthorized : {Method} {Path}",
            context.Request.Method,
            context.Request.Path);
    }
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//Middleware for identity
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

/*
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();
    
    var user = new ApplicationUser
    {
        UserName = "admin@test.fr",
        Email = "admin@test.fr",
        FullName="Administrateur",
        EmailConfirmed = true
    };

    var result = await userManager.CreateAsync(
        user,
        "Admin123!"
    );

    if (!result.Succeeded)
    {
        foreach (var error in result.Errors)
        {
            Console.WriteLine(error.Description);
        }
    }
}
*/
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "User" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}
try
{
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

