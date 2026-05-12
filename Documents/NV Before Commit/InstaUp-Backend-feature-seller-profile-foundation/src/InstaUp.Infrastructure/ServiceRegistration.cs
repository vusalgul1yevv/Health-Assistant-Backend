
using System.Security.Claims;
using System.Text;
using InstaUp.Application.Services;
using InstaUp.Domain.Entities.Identity;
using InstaUp.Infrastructure.Persistence;
using InstaUp.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace InstaUp.Infrastructure
{
    public static class ServiceRegistration
    {
        public static void AddJWTResponse(this IServiceCollection services)
        {

            var key = Encoding.UTF8.GetBytes(Configuration.JwtSecret);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true, // Token müddəti yoxlanacaq
                    ClockSkew = TimeSpan.Zero, // Token vaxt fərqini sıfıra endirir
                    ValidAudience = Configuration.JwtAudience,
                    ValidIssuer = Configuration.JwtIssuer,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
            });
        }
        public static void AddInfrastructureServices(this IServiceCollection services)
        {
            // Check environment first to prevent any registrations in test environment
            var env = Configuration.ConfigurationManager["ASPNETCORE_ENVIRONMENT"];
            var isTestEnvironment = env == "Test" || string.IsNullOrEmpty(env); // Also treat null as test

            services.AddTransient<IOtpService, OtpService>();
            services.AddTransient<ITokenServices, TokenServices>();   
            services.AddTransient<IMailService, MailService>();
            services.AddScoped<IUserServices, UserServices>();
            services.AddScoped<IRoleServices, RoleServices>();
            services.AddScoped<IAuthServices, AuthServices>();
            services.AddScoped<ISellerService, SellerService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<ICurrentSellerService, CurrentSellerService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            // Instagram OAuth services
            services.AddHttpClient<IInstagramOAuthClient, InstagramOAuthClient>();
            services.AddHttpClient<IInstagramBusinessService, InstagramBusinessService>();
            services.AddScoped<IInstagramOAuthService, InstagramOAuthService>();
            services.AddScoped<ITokenEncryptionService, TokenEncryptionService>();
            
            // Skip Redis registration in test environment to prevent connection errors
            if (!isTestEnvironment && Configuration.ConfigurationManager.GetConnectionString("Redis") != null)
            {
                var redisConnection = Configuration.RedisConnectionString;
                services.AddSingleton<IConnectionMultiplexer>(
                ConnectionMultiplexer.Connect(redisConnection));
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnection;
                    options.InstanceName = "SampleInstance";
                });
            }
            // Skip database registration entirely in test environment - TestWebApplicationFactory will handle it
            if (!isTestEnvironment)
            {
                services.AddDbContext<InstaUpDbContext>(options =>
                    options.UseNpgsql(Configuration.ConnectionString));
            }

            services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;

                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.SignIn.RequireConfirmedEmail = true;
                options.SignIn.RequireConfirmedAccount = true;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<InstaUpDbContext>()
            .AddDefaultTokenProviders();
        }


      
    }
}
