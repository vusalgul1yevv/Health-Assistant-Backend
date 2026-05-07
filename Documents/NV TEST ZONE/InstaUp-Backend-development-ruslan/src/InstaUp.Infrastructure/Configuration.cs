namespace InstaUp.Infrastructure
{
    public static class Configuration
    {


        public static IConfigurationManager ConfigurationManager
        {

            get
            {
                IConfigurationManager configurationManager = new ConfigurationManager();


                var extension = "../InstaUp.API";

                try
                {
                    configurationManager.SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), extension));
                    configurationManager.AddJsonFile("appsettings.Development.json");
                    configurationManager.AddJsonFile("appsettings.Production.json");
                }
                catch
                {
                
                    configurationManager.AddJsonFile("appsettings.Development.json");
                    configurationManager.AddJsonFile("appsettings.Production.json");
                }

                return configurationManager;
            }
        }

        public static string RedisConnectionString => ConfigurationManager.GetConnectionString("Redis")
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
    }
}
