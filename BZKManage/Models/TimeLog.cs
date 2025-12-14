using System;

namespace BZKManage.Models
{
    public class TimeLog
    {
        public long Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime LogDate { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
    }
}