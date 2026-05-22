using System.Collections.Generic;
using System.Linq;

namespace Eye_Clinic_Management_System
{
    // Simple in-memory user store. Keeps users for the running session.
    // NOTE: Passwords are stored in plain text here for simplicity — replace with secure hashing for production.
    public class User
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Contact { get; set; } = "";
    }

    public static class UserStore
    {
        private static readonly List<User> users = new List<User>();

        static UserStore()
        {
            // Default admin so the app is usable immediately:
            users.Add(new User
            {
                Username = "admin",
                Password = "admin",
                Role = "Admin",
                FirstName = "Default",
                LastName = "Admin",
                Contact = ""
            });
        }

        public static bool AddUser(User user)
        {
            if (users.Any(u => u.Username.Equals(user.Username, System.StringComparison.OrdinalIgnoreCase)))
                return false;

            users.Add(user);
            return true;
        }

        public static User? Authenticate(string username, string password, string role)
        {
            return users.FirstOrDefault(u =>
                u.Username.Equals(username, System.StringComparison.OrdinalIgnoreCase)
                && u.Password == password
                && u.Role == role);
        }
    }
}