using BStorm.Tools.CommandQuerySeparation.Dispatching;
using FQ26L008_DemoSecurity.Domains.Entities;
using FQ26L008_DemoSecurity.Domains.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Data.Common;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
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
               Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"])
               ),

           ValidateLifetime = true,

       }
    );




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
builder.Services.AddOpenApi();
builder.Services.AddHandlersFromAssembly(typeof(Program).Assembly);
builder.Services.AddDispatcher();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
