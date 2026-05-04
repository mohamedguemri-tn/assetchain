global using Microsoft.AspNetCore.Mvc;
global using PFPME.Models.Envoyer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using PFPME.ApplicationCoreAM.Middlewares;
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
    {
        policy.WithOrigins("http://localhost:4200")
              .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS")
              .WithHeaders("Content-Type", "Authorization")
              .AllowCredentials();
    });
});

var configuration = builder.Configuration;

var conString = configuration.GetConnectionString("ConnexionApplicative") ??
                throw new InvalidOperationException("Connection string 'ConnexionApplicative' not found.");

var timeOut = configuration.GetValue<int>("TimeoutConnection");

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

builder.Services.AddDbContext<PFPmeDbContext>(options =>
    options.UseSqlServer(conString, sqlOptions => sqlOptions.CommandTimeout(timeOut)));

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


builder.Services.AjouterInfrastructure();  // Pour le DbContext et UnitOfWork
builder.Services.ObtenirServicesCore();    // Pour les services m�tier
builder.Services.EnvoyerAutoMapper();
builder.Services.AjouterServicesCore();
builder.Services.ModifierServicesCore();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors("AllowAllOrigins");


// Create default roles
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<PFPmeUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<PFPmeRole>>();
    string[] roles = new[] { "GERANT_PME","MODERATEUR_PME", "INVESTISSEUR", "GARANT", "ADMIN" , "BANQUE_OU_INSTITUTION_FINANCIERE", "FOURNISSEUR_DE_SERVICES", "PARTICULIER" ,"AUTRE"};

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new PFPmeRole(role));
        }
    }

    var adminEmail = "admin@pfpme.tn";
    var adminPassword = "Strongp@ss123"; 
    var existingUser = await userManager.FindByEmailAsync(adminEmail);
    if (existingUser == null)
    {
        var adminUser = new PFPmeUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FirstName = "Default",
            LastName = "Admin",
            IsApproved = true,
            approvedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "ADMIN");
        }
        else
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            Console.WriteLine($"Failed to create admin user: {errors}");
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/openapi/v1.json", "Version 1");
    });
}

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
