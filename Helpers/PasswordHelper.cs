namespace E3_Barroc_Intens.Helpers
{
    // Bron: https://www.nuget.org/packages/BCrypt.Net-Next
    public static class PasswordHelper
    {
      
        private const int WorkFactor = 12;

        public static string Hash(string password)
        {
            
            return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
        }

        public static bool Verify(string password, string storedHash)
        {
            
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, storedHash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return false;
            }
        }
    }
}