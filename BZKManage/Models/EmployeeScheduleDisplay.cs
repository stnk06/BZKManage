namespace BZKManage.Models
{
    public class EmployeeScheduleDisplay : EmployeeSchedule
    {
        public string EmployeeFullName { get; set; } = string.Empty;
        public string ScheduleName { get; set; } = string.Empty;
    }
}