global using Microsoft.AspNetCore.Mvc;
global using PFPME.Models.Envoyer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PFPME.ApplicationCoreSP.Middlewares;
using PFPME.Helpers.User;
using PFPME.Infrastructure.InjectionDependances;
using PFPME.Infrastructure.Mapping.Envoyer;
using PFPME.Persistence.Data;
using PFPME.Persistence.Entities;
using PFPME.ServicesCore.InjectionDependances;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(MyAllowSpecificOrigins, policy =>
    { //Temporary
        policy
            .WithOrigins("http://localhost:4200")
            .WithMethods("GET", "POST", "PUT", "DELETE",
                         "PATCH", "OPTIONS")
            .WithHeaders("Content-Type", "Authorization")
            .AllowCredentials();
    });
});

var configuration = builder.Configuration;


// Add services to the container.
var conString = builder.Configuration.GetConnectionString("ConnexionApplicative") ??
                throw new InvalidOperationException("Connection string 'ConnexionApplicative' not found.");

var timeOut = builder.Configuration.GetValue<int>("TimeoutConnection");


// Configure AuthConfiguration binding
builder.Services.Configure<AuthConfiguration>(configuration.GetSection("AuthConfiguration"));

// Identity options
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = false;
});



builder.Services.AddDbContext<PFPmeDbContext>(options => options.UseSqlServer(conString, sqlServerOptions => sqlServerOptions.CommandTimeout(timeOut)));


builder.Services.AddIdentity<PFPmeUser, PFPmeRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<PFPmeDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

var authConfig = configuration.GetSection("AuthConfiguration").Get<AuthConfiguration>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = authConfig.Issuer,
        ValidAudience = authConfig.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authConfig.Key)),
        ValidateLifetime = true
    };

    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<PFPmeUser>>();
            var userId = context.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                context.Fail("Unauthorized");
                return;
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                context.Fail("Unauthorized");
                return;
            }

            var securityStampFromToken = context.Principal.FindFirst("security_stamp")?.Value;
            if (securityStampFromToken != user.SecurityStamp)
            {
                context.Fail("Unauthorized - security stamp mismatch");
                return;
            }
        }
    };
});


builder.Services.AjouterInfrastructure();
builder.Services.EnvoyerAutoMapper();
builder.Services.SupprimerServicesCore();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();



var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/openapi/v1.json", "Version 1");
    });
}


app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseCors(MyAllowSpecificOrigins);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
