using Microsoft.Extensions.Configuration;

namespace QaPlaywrightSauceDemo.Config
{
    public static class TestConfiguration
    {
        private static IConfiguration? _configuration;

        public static IConfiguration Configuration
        {
            get
            {
                if (_configuration == null)
                {
                    _configuration = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .Build();
                }
                return _configuration;
            }
        }

        // Test Settings
        public static string BaseUrl => Configuration["TestSettings:BaseUrl"] ?? "https://www.saucedemo.com/";
        public static string Browser => Configuration["TestSettings:Browser"] ?? "chromium";
        public static bool Headless => bool.Parse(Configuration["TestSettings:Headless"] ?? "false");
        public static int SlowMo => int.Parse(Configuration["TestSettings:SlowMo"] ?? "500");
        public static int Timeout => int.Parse(Configuration["TestSettings:Timeout"] ?? "30000");
        public static bool VideoEnabled => bool.Parse(Configuration["TestSettings:VideoEnabled"] ?? "false");
        public static bool ScreenshotOnFailure => bool.Parse(Configuration["TestSettings:ScreenshotOnFailure"] ?? "true");

        // Credentials
        public static string StandardUser => Configuration["Credentials:StandardUser"] ?? "standard_user";
        public static string Password => Configuration["Credentials:Password"] ?? "secret_sauce";
        public static string LockedOutUser => Configuration["Credentials:LockedOutUser"] ?? "locked_out_user";
        public static string ProblemUser => Configuration["Credentials:ProblemUser"] ?? "problem_user";
    }
}