
using StackExchange.Redis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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

            services.AddTransient<IOtpService, OtpService>();
            services.AddTransient<ITokenServices, TokenServices>();   
            services.AddTransient<IMailService, MailService>();
            services.AddScoped<IUserServices, UserServices>();
            services.AddScoped<IRoleServices, RoleServices>();
            services.AddScoped<IAuthServices, AuthServices>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            var redisConnection = Configuration.RedisConnectionString;
            services.AddSingleton<IConnectionMultiplexer>(
            ConnectionMultiplexer.Connect(redisConnection));
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName = "SampleInstance";

            });
            services.AddDbContext<InstaUpDbContext>(options =>
                options.UseNpgsql(Configuration.ConnectionString));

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
            });
        }


      
    }
}
