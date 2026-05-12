namespace InstaUp.Infrastructure
{
    public static class Configuration
    {


        public static IConfigurationManager ConfigurationManager
        {

            get
            {
                IConfigurationManager configurationManager = new ConfigurationManager();

                var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

                configurationManager.SetBasePath(AppContext.BaseDirectory);

                configurationManager.AddJsonFile($"appsettings.{env}.json", optional: true);
                configurationManager.AddJsonFile("appsettings.json", optional: true);
                configurationManager.AddJsonFile("appsettings.Development.json", optional: true);
                configurationManager.AddJsonFile("appsettings.Production.json", optional: true);

                return configurationManager;
            }
        }

        public static string RedisConnectionString => 
            (ConfigurationManager["ASPNETCORE_ENVIRONMENT"] == "Test" || ConfigurationManager.GetConnectionString("Redis") == null) 
                ? "localhost:6379" // Fake connection for tests
                : ConfigurationManager.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Redis üçün bağlantı sətri tapılmadı.");

        public static string ConnectionString => ConfigurationManager.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection bağlantı sətri tapılmadı.");

        public static string JwtSecret => ConfigurationManager["Jwt:Secret"]
            ?? throw new InvalidOperationException("JWT üçün gizli açar (Secret) tapılmadı.");

        public static string JwtIssuer => ConfigurationManager["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT issuer tapılmadı.");

        public static string JwtAudience => ConfigurationManager["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT audience tapılmadı.");

        public static string EncryptionKey => ConfigurationManager["Jwt:Key"]
            ?? throw new InvalidOperationException("Şifrələmə açarı tapılmadı.");

        public static string TokenEncryptionKey => ConfigurationManager["TokenEncryption:Key"]
            ?? throw new InvalidOperationException("Token şifrələmə açarı tapılmadı.");

        public static string GoogleClientId => ConfigurationManager["Google:ClientId"]
            ?? throw new InvalidOperationException("Google Client ID tapılmadı.");

        public static string GoogleClientSecret => ConfigurationManager["Google:ClientSecret"]
            ?? throw new InvalidOperationException("Google Client Secret tapılmadı.");

        public static string SmtpHost => ConfigurationManager["Smtp:Host"]
            ?? throw new InvalidOperationException("SMTP host tapılmadı.");

        public static int SmtpPort => int.TryParse(ConfigurationManager["Smtp:Port"], out int port)
            ? port
            : throw new InvalidOperationException("SMTP port tapılmadı və ya düzgün deyil.");

        public static string SmtpUser => ConfigurationManager["Smtp:Username"]
            ?? throw new InvalidOperationException("SMTP istifadəçi adı tapılmadı.");

        public static string SmtpPassword => ConfigurationManager["Smtp:Password"]
            ?? throw new InvalidOperationException("SMTP şifrə tapılmadı.");

        public static string SmtpEmail => ConfigurationManager["Smtp:Email"]
            ?? throw new InvalidOperationException("SMTP email tapılmadı.");

        // Instagram OAuth Configuration
        public static string InstagramClientId => ConfigurationManager["Instagram:ClientId"]
            ?? throw new InvalidOperationException("Instagram Client ID tapılmadı.");

        public static string InstagramClientSecret => ConfigurationManager["Instagram:ClientSecret"]
            ?? throw new InvalidOperationException("Instagram Client Secret tapılmadı.");

        public static string InstagramRedirectUri => ConfigurationManager["Instagram:RedirectUri"]
            ?? throw new InvalidOperationException("Instagram Redirect URI tapılmadı.");

        public static string InstagramAuthUrl => ConfigurationManager["Instagram:AuthUrl"]
            ?? "https://api.instagram.com/oauth/authorize";

        public static string InstagramTokenUrl => ConfigurationManager["Instagram:TokenUrl"]
            ?? "https://api.instagram.com/oauth/access_token";

        public static string InstagramUserInfoUrl => ConfigurationManager["Instagram:UserInfoUrl"]
            ?? "https://graph.instagram.com/me";

        public static string InstagramScopes => ConfigurationManager["Instagram:Scopes"]
            ?? "user_profile,user_media";
    }
}
