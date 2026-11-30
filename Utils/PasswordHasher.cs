using BCrypt.Net;

namespace DoorFactoryWebApp.Utils
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.EnhancedHashPassword(password, 13);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                return BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword);
            }
            catch
            {
                return false;
            }
        }
    }
}