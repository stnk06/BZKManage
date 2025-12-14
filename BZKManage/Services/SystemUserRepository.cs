using BZKManage.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BZKManage.Services
{
    public class SystemUserRepository : BaseRepository
    {
        // ВОТ ЭТОТ МЕТОД ОТСУТСТВУЕТ У ВАС, ДОБАВЬТЕ ЕГО ОБНОВИВ ФАЙЛ
        public IEnumerable<SystemUserDisplay> GetAllUsersDisplay()
        {
            var users = new List<SystemUserDisplay>();

            // Используем LEFT JOIN, чтобы получить имя сотрудника, если он привязан
            string query = @"
                SELECT 
                    u.Id, u.Login, u.Role, u.LinkedEmployeeId,
                    (e.LastName + ' ' + e.FirstName + ' ' + ISNULL(e.Patronymic, '')) AS EmployeeFullName
                FROM 
                    SystemUsers u
                LEFT JOIN 
                    Employees e ON u.LinkedEmployeeId = e.Id
                ORDER BY 
                    u.Login";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(new SystemUserDisplay
                    {
                        Id = GetValueOrDefault<int>(reader, "Id", 0),
                        Login = GetValueOrDefault<string>(reader, "Login", string.Empty),
                        Role = GetValueOrDefault<int>(reader, "Role", 1),
                        LinkedEmployeeId = GetSafeValue<int?>(reader, "LinkedEmployeeId"),
                        // Заполняем новое поле имени
                        LinkedEmployeeName = GetValueOrDefault<string>(reader, "EmployeeFullName", "Нет привязки")
                    });
                }
            }
            return users;
        }

        // Старый метод GetAllUsers можно удалить или оставить, но ViewModel теперь использует GetAllUsersDisplay
        public IEnumerable<SystemUser> GetAllUsers()
        {
            var users = new List<SystemUser>();
            string query = "SELECT Id, Login, Role, LinkedEmployeeId FROM SystemUsers ORDER BY Login";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(new SystemUser
                    {
                        Id = GetValueOrDefault<int>(reader, "Id", 0),
                        Login = GetValueOrDefault<string>(reader, "Login", string.Empty),
                        Role = GetValueOrDefault<int>(reader, "Role", 1),
                        LinkedEmployeeId = GetSafeValue<int?>(reader, "LinkedEmployeeId")
                    });
                }
            }
            return users;
        }

        public void AddUser(SystemUser user, string plainPassword)
        {
            string passwordHash = ComputeSha256Hash(plainPassword);
            string query = "INSERT INTO SystemUsers (Login, PasswordHash, Role, LinkedEmployeeId) VALUES (@Login, @PasswordHash, @Role, @LinkedEmployeeId)";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Login", user.Login);
                AddParameter(command, "@PasswordHash", passwordHash);
                AddParameter(command, "@Role", user.Role);
                AddParameter(command, "@LinkedEmployeeId", (object?)user.LinkedEmployeeId ?? DBNull.Value);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateUser(SystemUser user)
        {
            string query = "UPDATE SystemUsers SET Login = @Login, Role = @Role, LinkedEmployeeId = @LinkedEmployeeId WHERE Id = @Id";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Login", user.Login);
                AddParameter(command, "@Role", user.Role);
                AddParameter(command, "@LinkedEmployeeId", (object?)user.LinkedEmployeeId ?? DBNull.Value);
                AddParameter(command, "@Id", user.Id);
                command.ExecuteNonQuery();
            }
        }

        public void UpdatePassword(int userId, string newPlainPassword)
        {
            string passwordHash = ComputeSha256Hash(newPlainPassword);
            string query = "UPDATE SystemUsers SET PasswordHash = @PasswordHash WHERE Id = @Id";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@PasswordHash", passwordHash);
                AddParameter(command, "@Id", userId);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteUser(int id)
        {
            string query = "DELETE FROM SystemUsers WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                command.ExecuteNonQuery();
            }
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