using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BZKManage.Services
{
    public abstract class BaseRepository
    {
        protected readonly DatabaseConnectionService _connectionService;

        protected BaseRepository()
        {
            _connectionService = new DatabaseConnectionService();
        }

        protected T? GetSafeValue<T>(SqlDataReader reader, string columnName)
        {
            object value = reader[columnName];
            if (value == DBNull.Value)
            {
                return default;
            }
            return (T)value;
        }

        protected T GetValueOrDefault<T>(SqlDataReader reader, string columnName, T defaultValue)
        {
            object value = reader[columnName];
            if (value == DBNull.Value)
            {
                return defaultValue;
            }
            return (T)value;
        }

        protected void AddParameter(SqlCommand command, string name, object? value)
        {
            if (value == null)
            {
                command.Parameters.AddWithValue(name, DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue(name, value);
            }
        }
    }
}