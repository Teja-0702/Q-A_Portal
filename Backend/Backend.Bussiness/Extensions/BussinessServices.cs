using System.Text;
using AutoMapper;
using Backend.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Bussiness;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBussinessServices(this IServiceCollection services, IConfiguration configuration)

    {
        var secretKey = configuration.GetValue<string>("JwtSettings:SecretKey") ?? "d3011f8b98bbc1aa1c4ff1a7d4864fc72d9ee150bd682cf4e612d6321f57821d";
        //adding user service
        services.AddScoped<IPasswordService,PasswordService>();
        // services.AddScoped<>();
        services.AddSignalR();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IQuestionService, QuestionService>();
        services.AddScoped<IAnswerService, AnswerService>();
        services.AddScoped<IContextAccessor,ContextAccessor>();
        //adding mapper
        services.AddAutoMapper(typeof(Mapper));
        
        //adding auth settings
        services.AddAuthentication(options =>
               {
                   // These two options set JWT Bearer as the default scheme for authentication and challenge.
                   // This means the middleware will look for JWT tokens in incoming requests by default.
                   // Set the default scheme used for authentication — this means how the app will try to authenticate incoming requests
                   options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                   // Set the default challenge scheme — this is how the app will challenge unauthorized requests
                   options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
               })
            .AddJwtBearer(options =>
            {
                // Configure parameters for validating incoming JWT tokens
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    // Do NOT validate the issuer (the token's "iss" claim)
                    ValidateIssuer = false,
                    // Do NOT validate the audience (the token's "aud" claim)
                    ValidateAudience = false,
                    ValidateLifetime = false,
                    // Ensure the token's signature matches the signing key (to verify token integrity)
                    ValidateIssuerSigningKey = true,

                    // The key used to sign tokens — must match the key used to generate tokens
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                };
                // In AddBussinessServices, inside AddJwtBearer:
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
   {
       var queryToken = context.Request.Query["access_token"];
       Console.WriteLine($"[AUTH] Path: {context.Request.Path}");
       Console.WriteLine($"[AUTH] Query Token: '{queryToken}'");

       if (!string.IsNullOrEmpty(queryToken) && context.Request.Path.StartsWithSegments("/userupdateshub"))
       {
           context.Token = queryToken;
           Console.WriteLine("✅ [AUTH] Token assigned from query string.");
       }

       return Task.CompletedTask;
   }
                };
            });

        return services;
    }
}
