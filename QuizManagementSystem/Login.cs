
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class LoginForm : Form
    {
        private bool loaded;
        private bool busy;

        private class AuthResult
        {
            public bool Success;
            public int UserId;
            public string Role;
            public string Message;
        }

        public LoginForm()
        {
            InitializeComponent();

            txtEmail.TextChanged += (sender, args) => ClearMessage();
            txtPassword.TextChanged += (sender, args) => ClearMessage();
        }

        // Runtime-only set-up. The Designer never runs this.
        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (AuthStyle.IsDesignTime)
                return;

            fieldEmail.CenterContent();
            fieldPassword.CenterContent();

            AuthStyle.MakeLink(lBLForgotPassword);
            AuthStyle.MakeLink(lblCreateAccount);

            loaded = true;
            ActiveControl = txtEmail;
        }

        // ---------------------------------------------------------------
        // State handling
        // ---------------------------------------------------------------
        private void ShowMessage(string text, bool isError)
        {
            lblMessage.ForeColor = isError
                ? AuthStyle.Error : AuthStyle.Success;
            lblMessage.Text = text;
            lblMessage.Visible = text.Length > 0;
        }

        private void ClearMessage()
        {
            if (!busy)
                lblMessage.Visible = false;
        }

        private void SetLoading(bool on)
        {
            btnLogin.Loading = on;
            txtEmail.ReadOnly = on;
            txtPassword.ReadOnly = on;
        }

        // When the login form is shown again (after logout), start clean.
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible && loaded)
            {
                busy = false;
                SetLoading(false);

                txtEmail.Clear();
                txtPassword.Clear();
                eyePassword.Reset();
                lblMessage.Visible = false;

                txtEmail.Focus();
            }
        }

        // ---------------------------------------------------------------
        // Navigation
        // ---------------------------------------------------------------
        private void lblCreateAccount_Click(object sender, EventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.Show();
            this.Hide();
        }

        private void lBLForgotPassword_Click(object sender, EventArgs e)
        {
            if (busy)
                return;

            using (ForgotPasswordForm form =
                new ForgotPasswordForm(txtEmail.Text.Trim()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    txtEmail.Text = form.ResetEmail;
                    txtPassword.Clear();

                    ShowMessage(
                        "Password updated. Log in with your new password.",
                        false);

                    txtPassword.Focus();
                }
            }
        }

        // ---------------------------------------------------------------
        // Login (database + password check run off the UI thread)
        // ---------------------------------------------------------------
        private static AuthResult Authenticate(string email, string password)
        {
            AuthResult result = new AuthResult();
            result.Message = "Incorrect email or password.";

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query =
                    "SELECT UserID, PasswordHash, UserRole " +
                    "FROM Users WHERE Email = @Email";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return result;

                        int userId = Convert.ToInt32(reader["UserID"]);
                        string storedHash = reader["PasswordHash"].ToString();
                        string role = reader["UserRole"].ToString();

                        if (!PasswordHasher.VerifyPassword(
                            password, storedHash))
                            return result;

                        result.Success = true;
                        result.UserId = userId;
                        result.Role = role;
                        return result;
                    }
                }
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (busy)
                return;

            string email = txtEmail.Text.Trim();
            string enteredPassword = txtPassword.Text;

            if (email == "" || enteredPassword == "")
            {
                ShowMessage("Please enter your email and password.", true);
                return;
            }

            busy = true;
            lblMessage.Visible = false;
            SetLoading(true);

            bool opened = false;
            Form next = null;

            try
            {
                AuthResult result = await Task.Run(
                    () => Authenticate(email, enteredPassword));

                if (IsDisposed)
                    return;

                if (!result.Success)
                {
                    ShowMessage(result.Message, true);
                    return;
                }

                // Same role routing as before.
                if (result.Role == "Student")
                {
                    StudentSession.Reset(result.UserId);

                    next = new DashboardForm();
                }
                else if (result.Role == "Teacher")
                {
                    next = new TeacherDashboardForm(result.UserId);
                }
                else
                {
                    ShowMessage("Invalid user role.", true);
                    return;
                }

                next.Show();
                opened = true;
                Hide();
            }
            catch (Exception ex)
            {
                if (next != null && !opened)
                    next.Dispose();

                if (!IsDisposed)
                    ShowMessage("Login failed: " + ex.Message, true);
            }
            finally
            {
                // Never leave the spinner stuck.
                if (!opened && !IsDisposed)
                {
                    busy = false;
                    SetLoading(false);
                }
            }
        }
    }
}
