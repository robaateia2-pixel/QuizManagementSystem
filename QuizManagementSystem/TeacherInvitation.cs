using System;
using System.Configuration;
using System.Text;

namespace QuizManagementSystem
{
    // Validates the Teacher Registration Code. The code lives in
    // App.config (appSettings key "TeacherRegistrationCode"), so an
    // administrator can change it without touching the registration
    // logic. If it is missing, empty or still the placeholder, teacher
    // registration is disabled.
    public static class TeacherInvitation
    {
        private const string SettingKey = "TeacherRegistrationCode";
        private const string Placeholder = "CHANGE-THIS-TEACHER-CODE";
        private const int MaxFailures = 5;

        private static int failures;
        private static DateTime lockedUntil = DateTime.MinValue;

        private static string Configured()
        {
            string value = ConfigurationManager.AppSettings[SettingKey];

            if (value == null)
                return "";

            value = value.Trim();

            return value == Placeholder ? "" : value;
        }

        public static bool IsEnabled
        {
            get { return Configured().Length > 0; }
        }

        public static bool IsLocked(out int secondsLeft)
        {
            secondsLeft = 0;

            if (DateTime.Now < lockedUntil)
            {
                secondsLeft = (int)Math.Ceiling(
                    (lockedUntil - DateTime.Now).TotalSeconds);
                return true;
            }

            return false;
        }

        // True only when the entered text matches the configured code.
        public static bool IsValid(string entered)
        {
            string configured = Configured();
            int seconds;

            if (configured.Length == 0 ||
                string.IsNullOrEmpty(entered) ||
                IsLocked(out seconds))
                return false;

            bool ok = ConstantTimeEquals(entered.Trim(), configured);

            if (ok)
            {
                failures = 0;
            }
            else
            {
                failures++;

                if (failures >= MaxFailures)
                {
                    failures = 0;
                    lockedUntil = DateTime.Now.AddMinutes(1);
                }
            }

            return ok;
        }

        // Compares without stopping at the first difference.
        private static bool ConstantTimeEquals(string a, string b)
        {
            byte[] x = Encoding.UTF8.GetBytes(a);
            byte[] y = Encoding.UTF8.GetBytes(b);

            int diff = x.Length ^ y.Length;
            int length = Math.Max(x.Length, y.Length);

            for (int i = 0; i < length; i++)
            {
                int xb = i < x.Length ? x[i] : 0;
                int yb = i < y.Length ? y[i] : 0;
                diff |= xb ^ yb;
            }

            return diff == 0;
        }
    }
}