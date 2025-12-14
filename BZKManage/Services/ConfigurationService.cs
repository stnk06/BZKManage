using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.IO;

namespace BZKManage.Services
{
    public static class ConfigurationService
    {
        private static readonly IConfiguration _configuration;

        static ConfigurationService()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            _configuration = builder.Build();
        }

        public static string GetConnectionString()
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Строка подключения 'DefaultConnection' не найдена или пуста в appsettings.json.");
            }

            return connectionString;
        }
    }
}