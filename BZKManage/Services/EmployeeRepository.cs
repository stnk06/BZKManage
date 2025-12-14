using BZKManage.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Text;

namespace BZKManage.Services
{
    public class EmployeeRepository : BaseRepository
    {
        public Employee? GetEmployeeById(int id)
        {
            string query = "SELECT * FROM Employees WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapEmployee(reader);
                    }
                }
            }
            return null;
        }

        public IEnumerable<EmployeeDisplay> GetFilteredEmployeesDisplay(int? departmentId, string? nameSearch)
        {
            var employees = new List<EmployeeDisplay>();
            var parameters = new List<SqlParameter>();

            var queryBuilder = new StringBuilder(@"
                SELECT
                    e.Id, e.FirstName, e.LastName, e.Patronymic, e.EmployeeNumber,
                    e.DepartmentId, d.Name AS DepartmentName,
                    e.PositionId, p.Name AS PositionName,
                    e.IsActive, e.Email, e.PhoneNumber
                FROM
                    Employees e
                LEFT JOIN
                    Departments d ON e.DepartmentId = d.Id
                LEFT JOIN
                    Positions p ON e.PositionId = p.Id");

            var whereConditions = new List<string>();

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                whereConditions.Add("e.DepartmentId = @DepartmentId");
                parameters.Add(new SqlParameter("@DepartmentId", departmentId.Value));
            }

            if (!string.IsNullOrWhiteSpace(nameSearch))
            {
                whereConditions.Add("(e.LastName LIKE @NameSearch OR e.FirstName LIKE @NameSearch OR e.Patronymic LIKE @NameSearch)");
                parameters.Add(new SqlParameter("@NameSearch", $"%{nameSearch}%"));
            }

            if (whereConditions.Count > 0)
            {
                queryBuilder.Append(" WHERE ");
                queryBuilder.Append(string.Join(" AND ", whereConditions));
            }

            queryBuilder.Append(" ORDER BY e.LastName, e.FirstName");

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(queryBuilder.ToString(), connection))
            {
                command.Parameters.AddRange(parameters.ToArray());

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(MapEmployeeDisplay(reader));
                    }
                }
            }
            return employees;
        }

        public void AddEmployee(Employee employee)
        {
            string query = @"
                INSERT INTO Employees 
                    (FirstName, LastName, Patronymic, EmployeeNumber, DepartmentId, PositionId, IsActive, Email, PhoneNumber)
                VALUES 
                    (@FirstName, @LastName, @Patronymic, @EmployeeNumber, @DepartmentId, @PositionId, @IsActive, @Email, @PhoneNumber)";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddEmployeeParameters(command, employee);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateEmployee(Employee employee)
        {
            string query = @"
                UPDATE Employees SET
                    FirstName = @FirstName,
                    LastName = @LastName,
                    Patronymic = @Patronymic,
                    EmployeeNumber = @EmployeeNumber,
                    DepartmentId = @DepartmentId,
                    PositionId = @PositionId,
                    IsActive = @IsActive,
                    Email = @Email,
                    PhoneNumber = @PhoneNumber
                WHERE 
                    Id = @Id";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddEmployeeParameters(command, employee);
                AddParameter(command, "@Id", employee.Id);
                command.ExecuteNonQuery();
            }
        }

        private void AddEmployeeParameters(SqlCommand command, Employee employee)
        {
            AddParameter(command, "@FirstName", employee.FirstName);
            AddParameter(command, "@LastName", employee.LastName);
            AddParameter(command, "@Patronymic", (object?)employee.Patronymic ?? System.DBNull.Value);
            AddParameter(command, "@EmployeeNumber", employee.EmployeeNumber);
            AddParameter(command, "@DepartmentId", employee.DepartmentId);
            AddParameter(command, "@PositionId", employee.PositionId);
            AddParameter(command, "@IsActive", employee.IsActive);
            AddParameter(command, "@Email", (object?)employee.Email ?? System.DBNull.Value);
            AddParameter(command, "@PhoneNumber", (object?)employee.PhoneNumber ?? System.DBNull.Value);
        }

        private EmployeeDisplay MapEmployeeDisplay(SqlDataReader reader)
        {
            return new EmployeeDisplay
            {
                Id = GetValueOrDefault<int>(reader, "Id", 0),
                FirstName = GetValueOrDefault<string>(reader, "FirstName", string.Empty),
                LastName = GetValueOrDefault<string>(reader, "LastName", string.Empty),
                Patronymic = GetSafeValue<string>(reader, "Patronymic"),
                EmployeeNumber = GetValueOrDefault<string>(reader, "EmployeeNumber", string.Empty),
                DepartmentId = GetValueOrDefault<int>(reader, "DepartmentId", 0),
                PositionId = GetValueOrDefault<int>(reader, "PositionId", 0),
                IsActive = GetValueOrDefault<bool>(reader, "IsActive", false),
                Email = GetSafeValue<string>(reader, "Email"),
                PhoneNumber = GetSafeValue<string>(reader, "PhoneNumber"),
                DepartmentName = GetValueOrDefault<string>(reader, "DepartmentName", "N/A"),
                PositionName = GetValueOrDefault<string>(reader, "PositionName", "N/A")
            };
        }

        private Employee MapEmployee(SqlDataReader reader)
        {
            return new Employee
            {
                Id = GetValueOrDefault<int>(reader, "Id", 0),
                FirstName = GetValueOrDefault<string>(reader, "FirstName", string.Empty),
                LastName = GetValueOrDefault<string>(reader, "LastName", string.Empty),
                Patronymic = GetSafeValue<string>(reader, "Patronymic"),
                EmployeeNumber = GetValueOrDefault<string>(reader, "EmployeeNumber", string.Empty),
                DepartmentId = GetValueOrDefault<int>(reader, "DepartmentId", 0),
                PositionId = GetValueOrDefault<int>(reader, "PositionId", 0),
                IsActive = GetValueOrDefault<bool>(reader, "IsActive", false),
                Email = GetSafeValue<string>(reader, "Email"),
                PhoneNumber = GetSafeValue<string>(reader, "PhoneNumber")
            };
        }
    }
}