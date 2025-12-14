using BZKManage.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace BZKManage.Services
{
    public class PositionRepository : BaseRepository
    {
        public IEnumerable<Position> GetAllPositions()
        {
            var positions = new List<Position>();
            string query = "SELECT Id, Name FROM Positions ORDER BY Name";

            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    positions.Add(new Position
                    {
                        Id = GetValueOrDefault<int>(reader, "Id", 0),
                        Name = GetValueOrDefault<string>(reader, "Name", string.Empty)
                    });
                }
            }
            return positions;
        }

        public void AddPosition(Position position)
        {
            string query = "INSERT INTO Positions (Name) VALUES (@Name)";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Name", position.Name);
                command.ExecuteNonQuery();
            }
        }

        public void UpdatePosition(Position position)
        {
            string query = "UPDATE Positions SET Name = @Name WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Name", position.Name);
                AddParameter(command, "@Id", position.Id);
                command.ExecuteNonQuery();
            }
        }

        public void DeletePosition(int id)
        {
            string query = "DELETE FROM Positions WHERE Id = @Id";
            using (var connection = _connectionService.GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                AddParameter(command, "@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}