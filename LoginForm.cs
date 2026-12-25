using System;
using System.Drawing;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeManagementCRUD
{
    public class LoginForm : Form
    {
        private readonly UserRepository users = new UserRepository();
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private int failedLoginAttempts = 0;

        public LoginForm()
        {
            BuildInterface();
        }

        private void BuildInterface()
        {
            Text = "Employee Management - Login";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(440, 390);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            Label title = new Label {
                Text = "EMPLOYEE MANAGEMENT",
                Dock = DockStyle.Top, Height = 72,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White, BackColor = Color.FromArgb(31, 55, 90)
            };
            Controls.Add(title);

            Label heading = new Label {
                Text = "Sign in to your account",
                Location = new Point(45, 100), Size = new Size(350, 32),
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(heading);

            Controls.Add(MakeLabel("Username", 55, 155));
            txtUsername = new TextBox { Location = new Point(55, 182), Width = 330, MaxLength = 50 };
            Controls.Add(txtUsername);

            Controls.Add(MakeLabel("Password", 55, 222));
            txtPassword = new TextBox { Location = new Point(55, 249), Width = 330, UseSystemPasswordChar = true };
            Controls.Add(txtPassword);

            btnLogin = MakeButton("LOGIN", 55, 300, 155, Color.FromArgb(31, 91, 150));
            btnLogin.Click += Login_Click;
            Controls.Add(btnLogin);

            Button register = MakeButton("CREATE ACCOUNT", 230, 300, 155, Color.FromArgb(55, 125, 90));
            register.Click += Register_Click;
            Controls.Add(register);

            AcceptButton = btnLogin;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), Size = new Size(330, 24) };
        }

        private Button MakeButton(string text, int x, int y, int width, Color color)
        {
            return new Button {
                Text = text, Location = new Point(x, y), Size = new Size(width, 42),
                BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand
            };
        }

        private void Login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Enter your username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppUser authenticatedUser = users.Authenticate(txtUsername.Text, txtPassword.Text);
                if (authenticatedUser == null)
                {
                    failedLoginAttempts++;
                    int remaining = 3 - failedLoginAttempts;
                    txtPassword.Clear();
                    if (failedLoginAttempts >= 3)
                    {
                        btnLogin.Enabled = false;
                        MessageBox.Show("Three unsuccessful attempts. Login is disabled until the application is restarted.",
                            "Login Locked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Incorrect username or password. Attempts remaining: " + remaining,
                            "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPassword.Focus();
                    }
                    return;
                }

                failedLoginAttempts = 0;
                Session.Start(authenticatedUser);
                Hide();
                using (Form1 dashboard = new Form1())
                    dashboard.ShowDialog();
                txtPassword.Clear();
                Session.Clear();
                Show();
                txtUsername.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database connection failed. Run Database/schema.sql first.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not log in: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Register_Click(object sender, EventArgs e)
        {
            using (RegisterForm form = new RegisterForm())
                form.ShowDialog(this);
        }
    }
}
