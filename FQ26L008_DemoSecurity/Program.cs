using BStorm.Tools.CommandQuerySeparation.Dispatching;
using FQ26L008_DemoSecurity.Domains.Entities;
using FQ26L008_DemoSecurity.Domains.Security;
using FQ26L008_DemoSecurity.Tools;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;
using System.Data.Common;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Cryptography.Xml;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;



//Initialiser les user-secrets
//dans un terminal et dans le répertoire du projet : dotnet user-secrets init
//ou
//dans un terminal de n'importe où : dotnet user-secrets init -p "<chemin du fichier csproj>"

//Pour définir les user secrets : dotnet user-secrets set "<Key>" "<Value>"
//ou depuis Visual Studio : Clique droit sur le projet -> Gérer les données secrètes de l'utilisateur

// Récupération des User-Secrets
DbConfig dbConfig = config.GetRequiredSection("DbConfig").Get<DbConfig>()!;
string connectionStringPattern = config.GetConnectionString("Default")!;

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddScoped<DbConnection>(sp => new SqlConnection(dbConfig.ConnectionString));

//builder.Services.AddOpenApi();
// OpenAPI intégré.NET 10(document JSON).Le transformer déclare le schéma Bearer
// pour que Scalar propose un champ "Bearer Token" et applique le JWT aux appels.
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

/**************************************
 * 
 *        JWT
 * ************************************/
//Récupérer les informatiosn du jwt (config) à partir 
// du secret, du vault, ...
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(JwtSettings.SectionName)
    );

//installer le nuget Microsoft.AspNetCore.Authentication.JwtBearer
//Ajouter l'authentification JWt
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(
       o => o.TokenValidationParameters = new TokenValidationParameters
       {
           ValidateIssuer = true,
           ValidIssuer = builder.Configuration["Jwt:Issuer"],
           ValidateAudience = true,
           ValidAudience = builder.Configuration["Jwt:Audience"],
           ValidateIssuerSigningKey = true,
           IssuerSigningKey = new SymmetricSecurityKey(
               Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"] ?? throw new Exception("Configuration Error"))
               ),

           ValidateLifetime = true,

       }
    );

/**********************************************
 * *******************************************/

/***************************
 *  Config des authorization
 *  *************************/
builder.Services.AddAuthorization(
    o =>
        {
            o.AddPolicy("HasRolePolicy", p => p.RequireRole("Guest", "Admin"));
            o.AddPolicy("RequireAppKey", p => p.RequireClaim("AppKey"));
        }
    
    );

/****************
 *   LOGING     *
 **************/
// Nuget Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information() //minimum global
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Error)
    .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Error)
    //Enrichissement
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", builder.Environment.ApplicationName)
    .Enrich.WithProperty("AppEnv", builder.Environment.EnvironmentName)
    //Sinks - Destinations (Nuget Serilog.Sinks.File)
    .WriteTo.File(
      path: @"logs\application.log",
      outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}[{Level:u3}] - {Message:lj}{NewLine}{Exception}",
      rollingInterval: RollingInterval.Day,
      retainedFileCountLimit: 10,
      rollOnFileSizeLimit: true,
      fileSizeLimitBytes: 40 * 1024 * 1024,
      restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information
    )
    .WriteTo.File(
      path: @"logs\Fatal-application.log",
      outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}[{Level:u3}] - {Message:lj}{NewLine}{Exception}",
      rollingInterval: RollingInterval.Day,
      retainedFileCountLimit: 10,
      rollOnFileSizeLimit: true,
      fileSizeLimitBytes: 40 * 1024 * 1024,
      restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Fatal
    )
    .WriteTo.Console(theme: AnsiConsoleTheme.Code)
    .CreateLogger();
//Remplacer le logger microsoft par mon serilog (Nuget : SeriLog.AspNetCore)
builder.Host.UseSerilog();

/**********************************************
 * *******************************************/

builder.Services.AddHandlersFromAssembly(typeof(Program).Assembly);
builder.Services.AddDispatcher();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //app.MapScalarApiReference();
    // UI Scalar sur /scalar/v1 — "Bearer" présélectionné : collez le JWT dans
    // le panneau Authentication et toutes les requêtes partent avec l'en-tête
    // Authorization: Bearer <token>.
    app.MapScalarApiReference(options =>
    {
        options.AddPreferredSecuritySchemes("Bearer");

        // Optionnel (DEV UNIQUEMENT) : préremplir un token pour gagner du temps en
        // atelier. Ne JAMAIS committer un vrai token.
        // options.AddHttpAuthentication("Bearer", auth => auth.Token = "eyJ...");
    });

}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
Log.Information("Lancement de l'application");
app.Run();
