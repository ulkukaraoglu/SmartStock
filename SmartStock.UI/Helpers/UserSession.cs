
namespace SmartStock.UI.Helpers
{
    public static class UserSession
    {
        public static int UserId { get; set; }

        public static string FullName { get; set; } = string.Empty;

        public static string Username { get; set; } = string.Empty;

        public static int RoleId { get; set; }
    }
}
