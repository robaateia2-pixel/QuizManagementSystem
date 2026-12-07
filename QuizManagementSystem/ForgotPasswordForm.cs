using System;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Opened from LoginForm with ShowDialog. Returns DialogResult.OK
    // (and ResetEmail) after a successful reset.
    public partial class ForgotPasswordForm : Form
    {
        public string ResetEmail { get; private set; }

        private bool busy;
        private bool succeeded;

        public ForgotPasswordForm() : this("")
        {
        }

        public ForgotPasswordForm(string prefilledEmail)
        {
            InitializeComponent();

            txtEmail.TextChanged += (sender, args) => ClearMessage();
            txtNewPassword.TextChanged += (sender, args) => ClearMessage();
            txtConfirmPassword.TextChanged += (sender, args) => ClearMessage();

            if (!string.IsNullOrEmpty(prefilledEmail))
                txtEmail.Text = prefilledEmail;
        }

        // Runtime-only set-up. The Designer never runs this.
        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {
            if (AuthStyle.IsDesignTime)
                return;

            fieldEmail.CenterContent();
            fieldNew.CenterContent();
            fieldConfirm.CenterContent();

            AuthStyle.MakeLink(lblBack);

            if (txtEmail.Text.Length > 0)
                ActiveControl = txtNewPassword;
            else
                ActiveControl = txtEmail;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Escape && !busy)
                CloseDialog();
        }

        // The one and only "Back to Login" control.
        private void lblBack_Click(object sender, EventArgs e)
        {
            CloseDialog();
        }

        private void CloseDialog()
        {
            if (busy)
                return;

            DialogResult = succeeded
                ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMessage.ForeColor = isError
                ? AuthStyle.Error : AuthStyle.Success;
            lblMessage.Text = text;
            lblMessage.Visible = text.Length > 0;
        }

        private void ClearMessage()
        {
            if (!busy && !succeeded)
                lblMessage.Visible = false;
        }

        // Same rules the registration form uses: all fields filled,
        // a valid email and matching passwords.
        private string Validate(string email, string password, string confirm)
        {
            if (email == "" || password == "" || confirm == "")
                return "Please fill in all fields.";

            try
            {
                MailAddress address = new MailAddress(email);
            }
            catch
            {
                return "Please enter a valid email address.";
            }

            if (password != confirm)
                return "Passwords do not match.";

            return null;
        }

        // Runs on a background thread. Returns null on success,
        // otherwise the message to show.
        private static string ResetPassword(string email, string newPassword)
        {
            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                int userId;

                using (SqlCommand find = new SqlCommand(
                    "SELECT UserID FROM Users WHERE Email = @Email",
                    connection))
                {
                    find.Parameters.AddWithValue("@Email", email);

                    object found = find.ExecuteScalar();

                    if (found == null || found == DBNull.Value)
                        return "No account is registered with this " +
                               "email address.";

                    userId = Convert.ToInt32(found);
                }

                // Salted PBKDF2 hash from the existing PasswordHasher.
                string hash = PasswordHasher.HashPassword(newPassword);

                using (SqlCommand update = new SqlCommand(
                    "UPDATE Users SET PasswordHash = @Hash " +
                    "WHERE UserID = @UserID",
                    connection))
                {
                    update.Parameters.AddWithValue("@Hash", hash);
                    update.Parameters.AddWithValue("@UserID", userId);

                    if (update.ExecuteNonQuery() != 1)
                        return "Your password could not be updated. " +
                               "Please try again.";
                }
            }

            return null;
        }

        private async void btnReset_Click(object sender, EventArgs e)
        {
            if (busy)
                return;

            // After a successful reset this same button becomes
            // "BACK TO LOGIN".
            if (succeeded)
            {
                CloseDialog();
                return;
            }

            string email = txtEmail.Text.Trim();
            string password = txtNewPassword.Text;
            string confirm = txtConfirmPassword.Text;

            string problem = Validate(email, password, confirm);

            if (problem != null)
            {
                ShowMessage(problem, true);
                return;
            }

            busy = true;
            lblMessage.Visible = false;
            btnReset.Loading = true;

            string failure;

            try
            {
                failure = await Task.Run(
                    () => ResetPassword(email, password));
            }
            catch (Exception ex)
            {
                failure = "Unable to reset the password: " + ex.Message;
            }

            busy = false;

            if (IsDisposed)
                return;

            btnReset.Loading = false;

            if (failure != null)
            {
                ShowMessage(failure, true);
                return;
            }

            // Success: one "Back to Login" remains (the main button).
            succeeded = true;
            ResetEmail = email;

            txtEmail.ReadOnly = true;
            txtNewPassword.ReadOnly = true;
            txtConfirmPassword.ReadOnly = true;

            ShowMessage(
                "Your password has been changed successfully.", false);

            btnReset.Text = "BACK TO LOGIN";
            lblBack.Visible = false;
            btnReset.Focus();
        }
    }
}