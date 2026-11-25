using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Utilities
{
    public static class ConfigReader
    {
        private static IConfiguration configuration;
        private static IConfigurationRoot configurationRoot;

        static ConfigReader()
        {
            configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("Config/appsettings.json", optional: false)
                .Build();

            configurationRoot = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("Config/appsettings.json", optional: false)
                .Build();
        }

        public static string? Browser => configuration["Browser"];
        public static string? BaseUrl => configuration["BaseUrl"];

        public static bool Headless => bool.TryParse(configuration["Headless"], out var result) && result;

        public static string? GetValue(string key)
        {
            return configurationRoot[key];
        }
    }
}
