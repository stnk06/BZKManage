using System;

namespace BZKManage.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeSpan? ExpectedCheckIn { get; set; }
        public TimeSpan? ExpectedCheckOut { get; set; }
        public int Type { get; set; }
    }
}