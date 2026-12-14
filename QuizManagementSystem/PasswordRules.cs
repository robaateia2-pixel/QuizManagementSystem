namespace QuizManagementSystem
{
    public static class PasswordRules
    {
        public const int MinPasswordLength = 8;

        public static bool IsAcceptable(string password)
        {
            return password != null && password.Length >= MinPasswordLength;
        }
    }
}