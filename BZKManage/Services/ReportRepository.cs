using BZKManage.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BZKManage.Services
{
    public class ReportRepository : BaseRepository
    {
        public IEnumerable<EmployeeWorkSummary> GetWorkSummaryReport(DateTime? startDate, DateTime? endDate, int? departmentId)
        {
            var summaryList = new List<EmployeeWorkSummary>();
            var parameters = new List<SqlParameter>();

            var queryBuilder = new StringBuilder(@"
                SELECT
                    e.Id AS EmployeeId,
                    (e.LastName + ' ' + e.FirstName + ' ' + ISNULL(e.Patronymic, '')) AS EmployeeFullName,
                    d.Name AS DepartmentName,
                    p.Name AS PositionName,
                    COUNT(DISTINCT t.LogDate) AS TotalDaysWorked,
                    SUM(CAST(DATEDIFF(minute, t.CheckInTime, t.CheckOutTime) AS FLOAT)) / 60.0 AS TotalHoursWorked
                FROM
                    TimeLogs t
                JOIN
                    Employees e ON t.EmployeeId = e.Id
                JOIN
                    Departments d ON e.DepartmentId = d.Id
                JOIN
                    Positions p ON e.PositionId = p.Id
                WHERE
                    t.CheckOutTime IS NOT NULL");

            if (startDate.HasValue)
            {
                queryBuilder.Append(" AND t.LogDate >= @StartDate");
                parameters.Add(new SqlParameter("@StartDate", startDate.Value.Date));
            }

            if (endDate.HasValue)
            {
                queryBuilder.Append(" AND t.LogDate <= @EndDate");
                parameters.Add(new SqlParameter("@EndDate", endDate.Value.Date));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                queryBuilder.Append(" AND e.DepartmentId = @DepartmentId");
                parameters.Add(new SqlParameter("@DepartmentId", departmentId.Value));
            }

            queryBuilder.Append(@"
                GROUP BY
                    e.Id, e.LastName, e.FirstName, e.Patronymic, d.Name, p.Name
                ORDER BY
                    DepartmentName, EmployeeFullName");

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(queryBuilder.ToString(), connection))
            {
                command.Parameters.AddRange(parameters.ToArray());

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        summaryList.Add(MapWorkSummary(reader));
                    }
                }
            }
            return summaryList;
        }

        private EmployeeWorkSummary MapWorkSummary(SqlDataReader reader)
        {
            return new EmployeeWorkSummary
            {
                EmployeeId = GetValueOrDefault<int>(reader, "EmployeeId", 0),
                EmployeeFullName = GetValueOrDefault<string>(reader, "EmployeeFullName", string.Empty),
                DepartmentName = GetValueOrDefault<string>(reader, "DepartmentName", string.Empty),
                PositionName = GetValueOrDefault<string>(reader, "PositionName", string.Empty),
                TotalDaysWorked = GetValueOrDefault<int>(reader, "TotalDaysWorked", 0),
                TotalHoursWorked = GetValueOrDefault<double>(reader, "TotalHoursWorked", 0.0)
            };
        }
    }
}