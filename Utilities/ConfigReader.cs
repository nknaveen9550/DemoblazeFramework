using Microsoft.Extensions.Configuration;

namespace AutomationFramework.Utilities
{
    public static class ConfigReader
    {
        private static readonly IConfigurationRoot config;

        static ConfigReader()
        {
            config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public static string Browser => config["Browser"];
        public static string BaseUrl => config["BaseUrl"];
    }
}