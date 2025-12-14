using BZKManage.Models;

namespace BZKManage.Services
{
    public static class UserContext
    {
        public static SystemUser? CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser?.Role == 0;
        public static bool IsHr => CurrentUser?.Role == 1;
        public static bool IsManager => CurrentUser?.Role == 2;


        public static bool CanEditDictionaries => IsAdmin || IsHr;

        public static bool CanEditEmployees => IsAdmin || IsHr;

        public static bool CanEditTimeLogs => IsAdmin || IsHr;
    }
}