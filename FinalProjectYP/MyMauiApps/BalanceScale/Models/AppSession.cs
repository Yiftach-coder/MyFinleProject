
namespace Models
{
    public static class AppSession
    {
        public static User? CurrentUser { get; set; }

        public static bool IsGuest => CurrentUser == null;

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin =>
            CurrentUser != null && CurrentUser.Role == "Admin";

        public static bool IsRegisteredUser =>
            IsLoggedIn && !IsAdmin;
    }
}
