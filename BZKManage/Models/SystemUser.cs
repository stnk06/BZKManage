namespace BZKManage.Models
{
    public class SystemUser
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int Role { get; set; }
        public int? LinkedEmployeeId { get; set; }
    }
}