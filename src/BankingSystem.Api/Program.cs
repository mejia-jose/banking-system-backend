using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using BankingSystem.Identity.Application.Users.LoginUser;
using BankingSystem.Api.Infrastructure.Swagger;

using BankingSystem.Accounts.Infrastructure.Persistence;
using BankingSystem.Accounts.Infrastructure;
using BankingSystem.Identity.Application.Interfaces;
using BankingSystem.Api.Orchestrators;

var builder = WebApplication.CreateBuilder(args);

/** Configuración del contexto del módulo Identity **/
builder.Services.AddContextModuleIdentity(builder.Configuration);

/** Registro de Casos de Uso y Puertos del Modulo de Cuentas **/
builder.Services.AddContextModuleAccounts(builder.Configuration);

/** Registro de orquestadores cross-módulo **/
builder.Services.AddScoped<IUserRegistrationOrchestrator,UserRegistrationOrchestrator>();


/** Configuracion de Autenticacion JWT **/
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtOptions:Issuer"],
            ValidAudience = builder.Configuration["JwtOptions:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtOptions:SecretKey"]!))
        };
        
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                // Previene que ASP.NET sobreescriba nuestra respuesta
                context.HandleResponse();
                
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                
                await context.Response.WriteAsJsonAsync(new { 
                    Error = new {
                        Code = "Security.Unauthorized",
                        Message = "Token JWT ausente, inválido o expirado."
                    }
                });
            }
        };
    });

/** Se registran los controladores de la api **/
builder.Services.AddControllers();

/** Configuración de CORS para el Frontend en React **/
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .WithHeaders("Content-Type", "Authorization", "Accept", "User-Agent")
              .WithMethods("GET", "POST", "OPTIONS")
              .AllowCredentials();
    });
});

/** configuro el versionado de la api para manejar el v1 en las rutas **/
builder.Services.AddApiVersioning(options => {
    options.ReportApiVersions = true;
    options.AssumeDefaultVersionWhenUnspecified = true;
}).AddApiExplorer(options => {
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "BankingSystem", Version = "v1" });
    options.OperationFilter<SwaggerIgnoreParameterFilter>();
    options.EnableAnnotations();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Banking System API v1");
        c.RoutePrefix = "swagger"; 
    });
}

app.UseCors("ReactPolicy");
app.UseAuthentication();
app.UseAuthorization();

/** mapeo los endpoints de los controladores **/
app.MapControllers();

app.Run();