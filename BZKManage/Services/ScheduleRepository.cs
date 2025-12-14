using BZKManage.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BZKManage.Services
{
    public class ScheduleRepository : BaseRepository
    {
        public IEnumerable<Schedule> GetAllSchedules()
        {
            var schedules = new List<Schedule>();
            string query = "SELECT Id, Name, ExpectedCheckIn, ExpectedCheckOut, Type FROM Schedules ORDER BY Name";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    schedules.Add(new Schedule
                    {
                        Id = GetValueOrDefault<int>(reader, "Id", 0),
                        Name = GetValueOrDefault<string>(reader, "Name", string.Empty),
                        ExpectedCheckIn = GetSafeValue<TimeSpan?>(reader, "ExpectedCheckIn"),
                        ExpectedCheckOut = GetSafeValue<TimeSpan?>(reader, "ExpectedCheckOut"),
                        Type = GetValueOrDefault<int>(reader, "Type", 0)
                    });
                }
            }
            return schedules;
        }

        public void AddSchedule(Schedule schedule)
        {
            string query = "INSERT INTO Schedules (Name, ExpectedCheckIn, ExpectedCheckOut, Type) VALUES (@Name, @ExpectedCheckIn, @ExpectedCheckOut, @Type)";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Name", schedule.Name);
                AddParameter(command, "@ExpectedCheckIn", (object?)schedule.ExpectedCheckIn ?? DBNull.Value);
                AddParameter(command, "@ExpectedCheckOut", (object?)schedule.ExpectedCheckOut ?? DBNull.Value);
                AddParameter(command, "@Type", schedule.Type);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateSchedule(Schedule schedule)
        {
            string query = "UPDATE Schedules SET Name = @Name, ExpectedCheckIn = @ExpectedCheckIn, ExpectedCheckOut = @ExpectedCheckOut, Type = @Type WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Name", schedule.Name);
                AddParameter(command, "@ExpectedCheckIn", (object?)schedule.ExpectedCheckIn ?? DBNull.Value);
                AddParameter(command, "@ExpectedCheckOut", (object?)schedule.ExpectedCheckOut ?? DBNull.Value);
                AddParameter(command, "@Type", schedule.Type);
                AddParameter(command, "@Id", schedule.Id);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteSchedule(int id)
        {
            string query = "DELETE FROM Schedules WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}