using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class RegisterForm : Form
    {
        // SECURITY: public self-registration creates a Student unless
        // the Teacher Registration Code was verified. The role is never
        // read from a control.
        private const string StudentRole = "Student";
        private const string TeacherRole = "Teacher";

        private bool busy;
        private bool teacherMode;
        private string teacherCode;

        private Label lblTeacherLink;

        // Original (student) texts, remembered to switch back.
        private string studentTitle, studentHint, studentButton,
            studentWelcome, studentSubtitle;

        public RegisterForm()
        {
            InitializeComponent();

            txtFullName.TextChanged += (sender, args) => ClearMessage();
            txtEmail.TextChanged += (sender, args) => ClearMessage();
            txtPassword.TextChanged += (sender, args) => ClearMessage();
            txtConfirmPassword.TextChanged += (sender, args) => ClearMessage();
        }

        // Runtime-only set-up. The Designer never runs this.
        private void RegisterForm_Load(object sender, EventArgs e)
        {
            if (AuthStyle.IsDesignTime)
                return;

            fieldFullName.CenterContent();
            fieldEmail.CenterContent();
            fieldPassword.CenterContent();
            fieldConfirm.CenterContent();

            AuthStyle.MakeLink(lblLoginLink);

            studentTitle = lblRegisterTitle.Text;
            studentHint = lblHint.Text;
            studentButton = btnRegister.Text;
            studentWelcome = lblWelcome.Text;
            studentSubtitle = lblSubtitle.Text;

            // Make room for the teacher link under the login link.
            lblLoginLink.Top -= lblLoginLink.Height / 4;

            lblTeacherLink = new Label();
            lblTeacherLink.Name = "lblTeacherLink";
            lblTeacherLink.AutoSize = false;
            lblTeacherLink.BackColor = Color.White;
            lblTeacherLink.Font = new Font("Century Gothic", 9.5F);
            lblTeacherLink.ForeColor = AuthStyle.Muted;
            lblTeacherLink.TextAlign = ContentAlignment.MiddleCenter;
            lblTeacherLink.Text = "Are you a Teacher?";
            lblTeacherLink.Bounds = new Rectangle(
                lblLoginLink.Left,
                lblLoginLink.Bottom,
                lblLoginLink.Width,
                lblLoginLink.Height);
            lblTeacherLink.Click += lblTeacherLink_Click;
            AuthStyle.MakeLink(lblTeacherLink);

            pnlCard.Controls.Add(lblTeacherLink);

            ActiveControl = txtFullName;
        }

        private void ShowMessage(string text)
        {
            lblMessage.Text = text;
            lblMessage.Visible = text.Length > 0;
        }

        private void ClearMessage()
        {
            if (!busy)
                lblMessage.Visible = false;
        }

        private void lblLoginLink_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        // "Are you a Teacher?" asks for the code. "Not a teacher?" goes
        // back to normal student registration.
        private void lblTeacherLink_Click(object sender, EventArgs e)
        {
            if (busy)
                return;

            if (teacherMode)
            {
                SetTeacherMode(false);
                return;
            }

            using (TeacherCodeForm dialog = new TeacherCodeForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    teacherCode = dialog.EnteredCode;
                    SetTeacherMode(true);
                }
            }
        }

        private void SetTeacherMode(bool enabled)
        {
            teacherMode = enabled;

            if (!enabled)
                teacherCode = null;

            lblRegisterTitle.Text = enabled
                ? "Create teacher account" : studentTitle;

            lblHint.Text = enabled
                ? "Code accepted. Fill in your details to continue."
                : studentHint;

            btnRegister.Text = enabled
                ? "CREATE TEACHER ACCOUNT" : studentButton;

            lblWelcome.Text = enabled
                ? "TEACHER SIGN-UP" : studentWelcome;

            lblSubtitle.Text = enabled
                ? "Build quizzes and track your students' results."
                : studentSubtitle;

            lblTeacherLink.Text = enabled
                ? "Not a teacher? Register as a student"
                : "Are you a Teacher?";

            ShowMessage("");
        }

        // Hashes the password and inserts the user (background thread).
        // Returns null on success, otherwise the message to show.
        private static string CreateAccount(
            string fullName, string email, string password, string role)
        {
            // Hash the password
            string passwordHash = PasswordHasher.HashPassword(password);

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // No duplicate accounts. The check and the insert are
                    // ONE statement, so two registrations at the same
                    // moment cannot both create the same email. The
                    // comparison ignores letter case and surrounding
                    // spaces, so "A@x.com" and " a@x.com" are the same.
                    string query = @"INSERT INTO Users
                                     (FullName, Email, Username, PasswordHash, UserRole)
                                     SELECT
                                     @FullName, @Email, @Username, @PasswordHash, @UserRole
                                     WHERE NOT EXISTS
                                     (
                                         SELECT 1 FROM Users
                                         WHERE LOWER(LTRIM(RTRIM(Email))) = LOWER(@Email)
                                            OR LOWER(LTRIM(RTRIM(Username))) = LOWER(@Username)
                                     )";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Username", email);
                        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        command.Parameters.AddWithValue("@UserRole", role);

                        // 0 rows = the email already exists.
                        if (command.ExecuteNonQuery() == 0)
                            return "This email is already registered.";
                    }
                }

                return null;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    return "This email is already registered.";

                return "Database error: " + ex.Message;
            }
            catch (Exception ex)
            {
                return "Registration failed: " + ex.Message;
            }
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            if (busy)
                return;

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Check for empty fields
            if (fullName == "" || email == "" ||
                password == "" || confirmPassword == "")
            {
                ShowMessage("Please fill in all fields.");
                return;
            }

            // Check email format
            try
            {
                MailAddress emailAddress = new MailAddress(email);

                // MailAddress accepts some malformed addresses, such as
                // one ending in a full stop ("name@example.com."). Require
                // exactly what was typed, and a normal domain.
                string host = emailAddress.Host;

                if (emailAddress.Address != email ||
                    !host.Contains(".") ||
                    host.StartsWith(".") ||
                    host.EndsWith("."))
                    throw new FormatException();
            }
            catch
            {
                ShowMessage("Please enter a valid email address.");
                return;
            }

            // Check password confirmation
            if (password != confirmPassword)
            {
                ShowMessage("Passwords do not match.");
                return;
            }

            // The role comes only from a verified code. Anything else
            // is a Student.
            string role = StudentRole;

            if (teacherMode)
            {
                if (!TeacherInvitation.IsValid(teacherCode))
                {
                    SetTeacherMode(false);
                    ShowMessage("The Teacher Registration Code could " +
                                "not be verified. No account was created.");
                    return;
                }

                role = TeacherRole;
            }

            busy = true;
            lblMessage.Visible = false;
            btnRegister.Loading = true;

            string error;

            try
            {
                error = await Task.Run(
                    () => CreateAccount(fullName, email, password, role));
            }
            catch (Exception ex)
            {
                error = "Registration failed: " + ex.Message;
            }

            busy = false;

            if (IsDisposed)
                return;

            btnRegister.Loading = false;

            if (error != null)
            {
                ShowMessage(error);
                return;
            }

            MessageBox.Show(role == TeacherRole
                ? "Teacher account created successfully!"
                : "Account created successfully!");

            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}