using System;

namespace BZKManage.Models
{
    public class EmployeeSchedule
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int ScheduleId { get; set; }
        public DateTime EffectiveDate { get; set; }
    }
}