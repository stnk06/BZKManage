using BZKManage.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BZKManage.Services
{
    public class EmployeeScheduleRepository : BaseRepository
    {
        public EmployeeSchedule? GetEmployeeScheduleById(int id)
        {
            string query = "SELECT * FROM EmployeeSchedules WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapEmployeeSchedule(reader);
                    }
                }
            }
            return null;
        }

        public IEnumerable<EmployeeScheduleDisplay> GetEmployeeSchedulesDisplay()
        {
            var schedules = new List<EmployeeScheduleDisplay>();
            string query = @"
                SELECT 
                    es.Id, es.EmployeeId, es.ScheduleId, es.EffectiveDate,
                    (e.LastName + ' ' + e.FirstName + ' ' + ISNULL(e.Patronymic, '')) AS EmployeeFullName,
                    s.Name AS ScheduleName
                FROM 
                    EmployeeSchedules es
                JOIN 
                    Employees e ON es.EmployeeId = e.Id
                JOIN 
                    Schedules s ON es.ScheduleId = s.Id
                ORDER BY 
                    es.EffectiveDate DESC, e.LastName";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    schedules.Add(MapEmployeeScheduleDisplay(reader));
                }
            }
            return schedules;
        }

        public void AddEmployeeSchedule(EmployeeSchedule schedule)
        {
            string query = "INSERT INTO EmployeeSchedules (EmployeeId, ScheduleId, EffectiveDate) VALUES (@EmployeeId, @ScheduleId, @EffectiveDate)";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@EmployeeId", schedule.EmployeeId);
                AddParameter(command, "@ScheduleId", schedule.ScheduleId);
                AddParameter(command, "@EffectiveDate", schedule.EffectiveDate);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateEmployeeSchedule(EmployeeSchedule schedule)
        {
            string query = "UPDATE EmployeeSchedules SET EmployeeId = @EmployeeId, ScheduleId = @ScheduleId, EffectiveDate = @EffectiveDate WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@EmployeeId", schedule.EmployeeId);
                AddParameter(command, "@ScheduleId", schedule.ScheduleId);
                AddParameter(command, "@EffectiveDate", schedule.EffectiveDate);
                AddParameter(command, "@Id", schedule.Id);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteEmployeeSchedule(int id)
        {
            string query = "DELETE FROM EmployeeSchedules WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                command.ExecuteNonQuery();
            }
        }

        private EmployeeScheduleDisplay MapEmployeeScheduleDisplay(SqlDataReader reader)
        {
            return new EmployeeScheduleDisplay
            {
                Id = GetValueOrDefault<int>(reader, "Id", 0),
                EmployeeId = GetValueOrDefault<int>(reader, "EmployeeId", 0),
                ScheduleId = GetValueOrDefault<int>(reader, "ScheduleId", 0),
                EffectiveDate = GetValueOrDefault<DateTime>(reader, "EffectiveDate", DateTime.MinValue),
                EmployeeFullName = GetValueOrDefault<string>(reader, "EmployeeFullName", "N/A"),
                ScheduleName = GetValueOrDefault<string>(reader, "ScheduleName", "N/A")
            };
        }

        private EmployeeSchedule MapEmployeeSchedule(SqlDataReader reader)
        {
            return new EmployeeSchedule
            {
                Id = GetValueOrDefault<int>(reader, "Id", 0),
                EmployeeId = GetValueOrDefault<int>(reader, "EmployeeId", 0),
                ScheduleId = GetValueOrDefault<int>(reader, "ScheduleId", 0),
                EffectiveDate = GetValueOrDefault<DateTime>(reader, "EffectiveDate", DateTime.MinValue)
            };
        }
    }
}