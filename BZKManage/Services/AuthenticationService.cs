using BZKManage.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Security.Cryptography;
using System.Text;

namespace BZKManage.Services
{
    public class AuthenticationService : BaseRepository
    {
        public SystemUser? Login(string login, string password)
        {
            string query = "SELECT * FROM SystemUsers WHERE Login = @Login";
            SystemUser? user = null;

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Login", login);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new SystemUser
                        {
                            Id = GetValueOrDefault<int>(reader, "Id", 0),
                            Login = GetValueOrDefault<string>(reader, "Login", string.Empty),
                            PasswordHash = GetValueOrDefault<string>(reader, "PasswordHash", string.Empty),
                            Role = GetValueOrDefault<int>(reader, "Role", 1),
                            LinkedEmployeeId = GetSafeValue<int?>(reader, "LinkedEmployeeId")
                        };
                    }
                }
            }

            if (user != null)
            {
                string inputPasswordHash = ComputeSha256Hash(password);
                if (inputPasswordHash == user.PasswordHash)
                {
                    return user;
                }
            }

            return null;
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}