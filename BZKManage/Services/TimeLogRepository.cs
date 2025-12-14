using BZKManage.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BZKManage.Services
{
    public class TimeLogRepository : BaseRepository
    {
        public TimeLog? GetTimeLogById(long id)
        {
            string query = "SELECT * FROM TimeLogs WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapTimeLog(reader);
                    }
                }
            }
            return null;
        }

        public IEnumerable<TimeLogDisplay> GetFilteredTimeLogsDisplay(DateTime? startDate, DateTime? endDate, int? employeeId, int? departmentId)
        {
            var timeLogs = new List<TimeLogDisplay>();
            var parameters = new List<SqlParameter>();

            var queryBuilder = new StringBuilder(@"
                SELECT 
                    t.Id, t.LogDate, t.CheckInTime, t.CheckOutTime,
                    e.Id AS EmployeeId,
                    (e.LastName + ' ' + e.FirstName + ' ' + ISNULL(e.Patronymic, '')) AS EmployeeFullName,
                    d.Name AS DepartmentName
                FROM 
                    TimeLogs t
                LEFT JOIN 
                    Employees e ON t.EmployeeId = e.Id
                LEFT JOIN 
                    Departments d ON e.DepartmentId = d.Id");

            var whereConditions = new List<string>();

            if (startDate.HasValue)
            {
                whereConditions.Add("t.LogDate >= @StartDate");
                parameters.Add(new SqlParameter("@StartDate", startDate.Value.Date));
            }

            if (endDate.HasValue)
            {
                whereConditions.Add("t.LogDate <= @EndDate");
                parameters.Add(new SqlParameter("@EndDate", endDate.Value.Date));
            }

            if (employeeId.HasValue && employeeId.Value > 0)
            {
                whereConditions.Add("t.EmployeeId = @EmployeeId");
                parameters.Add(new SqlParameter("@EmployeeId", employeeId.Value));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                whereConditions.Add("e.DepartmentId = @DepartmentId");
                parameters.Add(new SqlParameter("@DepartmentId", departmentId.Value));
            }

            if (whereConditions.Count > 0)
            {
                queryBuilder.Append(" WHERE ");
                queryBuilder.Append(string.Join(" AND ", whereConditions));
            }

            queryBuilder.Append(" ORDER BY t.LogDate DESC, t.CheckInTime DESC");

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(queryBuilder.ToString(), connection))
            {
                command.Parameters.AddRange(parameters.ToArray());

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        timeLogs.Add(MapTimeLogDisplay(reader));
                    }
                }
            }
            return timeLogs;
        }

        public void AddTimeLog(TimeLog timeLog)
        {
            string query = "INSERT INTO TimeLogs (EmployeeId, LogDate, CheckInTime, CheckOutTime) VALUES (@EmployeeId, @LogDate, @CheckInTime, @CheckOutTime)";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddTimeLogParameters(command, timeLog);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateTimeLog(TimeLog timeLog)
        {
            string query = "UPDATE TimeLogs SET EmployeeId = @EmployeeId, LogDate = @LogDate, CheckInTime = @CheckInTime, CheckOutTime = @CheckOutTime WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddTimeLogParameters(command, timeLog);
                AddParameter(command, "@Id", timeLog.Id);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteTimeLog(long id)
        {
            string query = "DELETE FROM TimeLogs WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                command.ExecuteNonQuery();
            }
        }

        private void AddTimeLogParameters(SqlCommand command, TimeLog timeLog)
        {
            AddParameter(command, "@EmployeeId", timeLog.EmployeeId);
            AddParameter(command, "@LogDate", timeLog.LogDate.Date);
            AddParameter(command, "@CheckInTime", timeLog.CheckInTime);
            AddParameter(command, "@CheckOutTime", (object?)timeLog.CheckOutTime ?? DBNull.Value);
        }

        private TimeLogDisplay MapTimeLogDisplay(SqlDataReader reader)
        {
            return new TimeLogDisplay
            {
                Id = GetValueOrDefault<long>(reader, "Id", 0),
                EmployeeId = GetValueOrDefault<int>(reader, "EmployeeId", 0),
                LogDate = GetValueOrDefault<DateTime>(reader, "LogDate", DateTime.MinValue),
                CheckInTime = GetValueOrDefault<DateTime>(reader, "CheckInTime", DateTime.MinValue),
                CheckOutTime = GetSafeValue<DateTime?>(reader, "CheckOutTime"),
                EmployeeFullName = GetValueOrDefault<string>(reader, "EmployeeFullName", "N/A"),
                DepartmentName = GetValueOrDefault<string>(reader, "DepartmentName", "N/A")
            };
        }

        private TimeLog MapTimeLog(SqlDataReader reader)
        {
            return new TimeLog
            {
                Id = GetValueOrDefault<long>(reader, "Id", 0),
                EmployeeId = GetValueOrDefault<int>(reader, "EmployeeId", 0),
                LogDate = GetValueOrDefault<DateTime>(reader, "LogDate", DateTime.MinValue),
                CheckInTime = GetValueOrDefault<DateTime>(reader, "CheckInTime", DateTime.MinValue),
                CheckOutTime = GetSafeValue<DateTime?>(reader, "CheckOutTime")
            };
        }
    }
}