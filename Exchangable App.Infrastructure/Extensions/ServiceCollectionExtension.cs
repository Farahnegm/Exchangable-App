
using Exchangable_App.Application.Common;
using Exchangable_App.Application.Interfaces;
using Exchangable_App.Application.Services;
using Exchangable_App.Domain.Entities;
using Exchangable_App.Infrastructure.Persistence;
using Exchangable_App.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Logging;

namespace Exchangable_App.Infrastructure.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ExchangabLeDbContext>(options =>
                options.UseSqlServer(connectionString));
            
            // Bind JwtSettings from configuration
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            services.AddScoped<IjwtService, JwtService>();
            services.AddScoped<IAuthService, AuthService>();
           services.AddIdentity<User, IdentityRole>()
            .AddEntityFrameworkStores<ExchangabLeDbContext>()
            .AddDefaultTokenProviders();

            // Add JWT Bearer authentication
            var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey));

            services.AddAuthentication(options =>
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
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = signingKey,
                    ClockSkew = System.TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("JwtAuth");
                        logger.LogError(context.Exception, "JWT authentication failed");
                        return System.Threading.Tasks.Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        if (context.AuthenticateFailure != null)
                        {
                            context.Response.Headers.Add("X-Auth-Error", context.AuthenticateFailure.GetType().Name);
                            context.Response.Headers.Add("X-Auth-Error-Message", context.AuthenticateFailure.Message);
                        }
                        return System.Threading.Tasks.Task.CompletedTask;
                    }
                };
            });
        }
    }
}
