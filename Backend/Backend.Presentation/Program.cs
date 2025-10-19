
using System.Text;
using Backend.Bussiness;
using Backend.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

namespace Backend.Presentation;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var config = builder.Configuration;
        var allowedDomain = config.GetValue<string>("AllowedDomains:Frontend");
    //     Log.Logger = new LoggerConfiguration()
    // .WriteTo.File("logs/app.log")
    // .CreateLogger();
    //     builder.Host.UseSerilog();
        // Add services to the container.
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowSpecificDomain", policy =>
            {
                policy.WithOrigins(allowedDomain)
                      .AllowAnyMethod()
                      .AllowAnyHeader()
            //     policy.AllowAnyOrigin() // your Angular app URL
            //  .AllowAnyHeader()
            //  .AllowAnyMethod();
              .AllowCredentials();
            });
        });
        
        builder.Services.AddDataServices(config);
        builder.Services.AddBussinessServices(config);
        // builder.Services.AddAuthorization();
        builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("ContributorOnly", policy =>
                policy.RequireClaim("IsContributor", "True"));
                options.AddPolicy("ContributorAndCurrentUser", policy =>
                policy.RequireClaim("IsContributor", "True"));
            });
        builder.Services.AddControllers(options=>
        {
             options.Filters.Add<GlobalApiResponseFilter>();
        });
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

    c.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Description =
                "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
        }
    );

    c.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                new string[] { }
            },
        }
    );
});


        var app = builder.Build();

        // Configure the HTTP request pipeline.
        // Apply CORS first
        app.UseCors("AllowSpecificDomain");
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // Apply HTTPS redirection
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapHub<UserUpdatesHub>("/userupdateshub");
        // Now configure Swagger for development
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
                c.ConfigObject.AdditionalItems["persistAuthorization"] = "true";
                // c   .OperationFilter<SecurityRequirementsOperationFilter>();
            });
        }
        // Map your controllers last
        app.MapControllers();
        app.Run();
    }
}
