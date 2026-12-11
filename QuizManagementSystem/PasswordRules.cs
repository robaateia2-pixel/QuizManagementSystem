namespace QuizManagementSystem
{
    public static class PasswordRules
    {
        public static bool IsAcceptable(string password)
        {
            return password != null && password.Length >= 8;
        }
    }
}