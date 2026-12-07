using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Shared logout / account behaviour for every teacher page.
    public static class TeacherSession
    {
        // True only while a logout is closing the teacher forms, so their
        // FormClosed handlers do not exit the whole application.
        public static bool IsLoggingOut { get; private set; }

        private static bool exiting;

        private static bool IsTeacherForm(Form form)
        {
            return form is TeacherDashboardForm ||
                   form is ManageQuizzesForm ||
                   form is ManageQuestionsForm;
        }

        // Asks for confirmation, then logs out.
        public static void LogOut(Form current)
        {
            DialogResult result = MessageBox.Show(
                current,
                "Are you sure you want to log out?",
                "Log Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            PerformLogOut();
        }

        // Shows the login form, then closes the dashboard, Manage Quizzes
        // and Manage Questions (including hidden ones).
        private static void PerformLogOut()
        {
            LoginForm loginForm = null;

            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is LoginForm)
                {
                    loginForm = (LoginForm)openForm;
                    break;
                }
            }

            if (loginForm == null)
                loginForm = new LoginForm();

            IsLoggingOut = true;

            try
            {
                loginForm.Show();

                List<Form> teacherForms = new List<Form>();

                foreach (Form openForm in Application.OpenForms)
                {
                    if (IsTeacherForm(openForm))
                        teacherForms.Add(openForm);
                }

                foreach (Form teacherForm in teacherForms)
                {
                    if (!teacherForm.IsDisposed)
                        teacherForm.Close();
                }
            }
            finally
            {
                IsLoggingOut = false;
            }

            loginForm.WindowState = FormWindowState.Normal;
            loginForm.BringToFront();
            loginForm.Activate();
        }

        // Attach to every teacher form's FormClosed event. Clicking X
        // closes the whole application; logging out does not.
        public static void OnTeacherFormClosed()
        {
            if (IsLoggingOut || exiting)
                return;

            exiting = true;
            Application.Exit();
        }

        // Puts Logout at the same place, size and font on every sidebar:
        // same left edge and size as the other navigation items, and the
        // same distance from the bottom of the sidebar.
        public static void ApplySidebarLogout(
            Label logout, Label reference, Panel sidebar)
        {
            if (logout == null || reference == null || sidebar == null)
                return;

            UIStyler.StyleNavigationItem(logout);
            NavigationFont.Apply(logout);

            logout.Size = reference.Size;
            logout.Left = reference.Left;

            logout.Top =
                sidebar.ClientSize.Height - logout.Height - logout.Height;

            logout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            logout.Cursor = Cursors.Hand;
            logout.BringToFront();
        }

        // Name and email of the signed-in teacher (blank if unavailable).
        public static void LoadAccountInfo(
            int userId, out string fullName, out string email)
        {
            fullName = "";
            email = "";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT FullName, Email FROM Users " +
                    "WHERE UserID = @UserID",
                    connection))
                {
                    command.Parameters.AddWithValue("@UserID", userId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            fullName = reader["FullName"] == DBNull.Value
                                ? "" : reader["FullName"].ToString();

                            email = reader["Email"] == DBNull.Value
                                ? "" : reader["Email"].ToString();
                        }
                    }
                }
            }
            catch
            {
                // The menu simply shows generic text if this fails.
            }
        }

        public static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "T";

            string[] parts = fullName.Split(
                new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 1)
                return parts[0].Substring(0, 1).ToUpper();

            return (parts[0].Substring(0, 1) +
                    parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }
    }
}