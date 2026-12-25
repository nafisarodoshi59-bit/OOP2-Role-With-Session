using System;
using System.Drawing;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeManagementCRUD
{
    public class RegisterForm : Form
    {
        private readonly UserRepository users = new UserRepository();
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirm;

        public RegisterForm()
        {
            BuildInterface();
        }

        private void BuildInterface()
        {
            Text = "Create Account";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 430);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            Label title = new Label {
                Text = "NEW USER REGISTRATION",
                Dock = DockStyle.Top, Height = 72,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White, BackColor = Color.FromArgb(31, 55, 90)
            };
            Controls.Add(title);

            Controls.Add(MakeLabel("Username", 55, 105));
            txtUsername = new TextBox { Location = new Point(55, 132), Width = 330, MaxLength = 50 };
            Controls.Add(txtUsername);

            Controls.Add(MakeLabel("Password (at least 8 characters)", 55, 177));
            txtPassword = new TextBox { Location = new Point(55, 204), Width = 330, UseSystemPasswordChar = true };
            Controls.Add(txtPassword);

            Controls.Add(MakeLabel("Confirm password", 55, 249));
            txtConfirm = new TextBox { Location = new Point(55, 276), Width = 330, UseSystemPasswordChar = true };
            Controls.Add(txtConfirm);

            Button create = new Button {
                Text = "REGISTER", Location = new Point(55, 335), Size = new Size(155, 42),
                BackColor = Color.FromArgb(55, 125, 90), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            create.Click += Create_Click;
            Controls.Add(create);

            Button cancel = new Button {
                Text = "CANCEL", Location = new Point(230, 335), Size = new Size(155, 42),
                BackColor = Color.Gray, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            cancel.Click += (s, e) => Close();
            Controls.Add(cancel);
            AcceptButton = create;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), Size = new Size(330, 24) };
        }

        private void Create_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length < 3)
            {
                MessageBox.Show("Username must contain at least 3 characters.");
                txtUsername.Focus();
                return;
            }
            if (password.Length < 8)
            {
                MessageBox.Show("Password must contain at least 8 characters.");
                txtPassword.Focus();
                return;
            }
            if (password != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.");
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            try
            {
                users.Register(username, password);
                MessageBox.Show("Registration successful! You can now log in.",
                    "Account Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    MessageBox.Show("That username is already registered. Choose another username.",
                        "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else if (ex.Number == 207)
                    MessageBox.Show("The database is missing the Role/Status columns in dbo.AppUsers.\n\n" +
                        "Open SQL Server Management Studio, connect to (localdb)\\MSSQLLocalDB, select dbEmployeeDetails, " +
                        "and execute Database/FIX_ROLE_STATUS_COLUMNS.sql. Then restart this application.",
                        "Database Schema Needs Update", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Database error: " + ex.Message, "Registration Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
