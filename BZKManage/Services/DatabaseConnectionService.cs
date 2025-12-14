using Microsoft.Data.SqlClient;
using System;

namespace BZKManage.Services
{
    public class DatabaseConnectionService
    {
        private readonly string _connectionString;

        public DatabaseConnectionService()
        {
            try
            {
                _connectionString = ConfigurationService.GetConnectionString();
            }
            catch (InvalidOperationException ex)
            {
                throw new ApplicationException("Ошибка конфигурации: " + ex.Message, ex);
            }
        }

        public SqlConnection GetConnection()
        {
            try
            {
                var connection = new SqlConnection(_connectionString);
                connection.Open();
                return connection;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException($"Не удалось подключиться к базе данных. Проверьте строку подключения или доступность сервера. Ошибка: {ex.Message}", ex);
            }
        }
    }
}