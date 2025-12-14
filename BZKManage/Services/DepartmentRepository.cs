using BZKManage.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace BZKManage.Services
{
    public class DepartmentRepository : BaseRepository
    {
        public IEnumerable<Department> GetAllDepartments()
        {
            var departments = new List<Department>();
            string query = "SELECT Id, Name FROM Departments ORDER BY Name";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    departments.Add(new Department
                    {
                        Id = GetValueOrDefault<int>(reader, "Id", 0),
                        Name = GetValueOrDefault<string>(reader, "Name", string.Empty)
                    });
                }
            }
            return departments;
        }

        public void AddDepartment(Department department)
        {
            string query = "INSERT INTO Departments (Name) VALUES (@Name)";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Name", department.Name);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateDepartment(Department department)
        {
            string query = "UPDATE Departments SET Name = @Name WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Name", department.Name);
                AddParameter(command, "@Id", department.Id);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteDepartment(int id)
        {
            string query = "DELETE FROM Departments WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}