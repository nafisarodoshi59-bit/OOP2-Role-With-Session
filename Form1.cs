using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeManagementCRUD
{
    public partial class Form1 : Form
    {
        private readonly EmployeeRepository repository = new EmployeeRepository();

        public Form1()
        {
            InitializeComponent();

            if (!Session.IsLoggedIn)
            {
                MessageBox.Show("No active session. Please log in first.");
                Close();
                return;
            }

            lblTitle.Text = Session.CurrentUser.GetDashboardTitle() +
                "  |  " + Session.CurrentUser.Username + " (" + Session.CurrentUser.Role + ")";

            // Apply role-based access to employee operations.
            btnAdd.Enabled = Session.CurrentUser.CanAddOrUpdateEmployees();
            btnUpdate.Enabled = Session.CurrentUser.CanAddOrUpdateEmployees();
            btnDelete.Enabled = Session.CurrentUser.CanDeleteEmployees();
            grpEmployee.Enabled = Session.CurrentUser.CanAddOrUpdateEmployees();
            btnLogout.Text = "LOGOUT";
            btnLogout.Visible = true;
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new System.Drawing.Point(
                ClientSize.Width - btnLogout.Width - 15, 14);
            btnLogout.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            nudAge.Minimum = 18;
            nudAge.Maximum = 70;
            nudAge.Value = 18;
            LoadDepartments();
            ConfigureGrid();
            LoadEmployees();
        }

        private void LoadDepartments()
        {
            try
            {
                cmbDepartment.DataSource = repository.GetDepartments();
                cmbDepartment.DisplayMember = "DepartmentName";
                cmbDepartment.ValueMember = "DepartmentId";
                cmbDepartment.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load departments. Run Database/schema.sql first.\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            dgvEmployees.ReadOnly = true;
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.MultiSelect = false;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.RowHeadersVisible = false;
        }

        private void LoadEmployees()
        {
            try
            {
                DataTable employees = repository.GetAll(txtSearch.Text.Trim());
                dgvEmployees.DataSource = employees;
                if (dgvEmployees.Columns.Count > 0)
                {
                    dgvEmployees.Columns["EmpId"].HeaderText = "Employee ID";
                    dgvEmployees.Columns["EmpName"].HeaderText = "Employee Name";
                    dgvEmployees.Columns["EmpAge"].HeaderText = "Age";
                    dgvEmployees.Columns["EmpContact"].HeaderText = "Contact Number";
                    dgvEmployees.Columns["EmpGender"].HeaderText = "Gender";
                    dgvEmployees.Columns["DepartmentName"].HeaderText = "Department";
                    dgvEmployees.Columns["DepartmentId"].Visible = false;
                }
                lblStatus.Text = "Total employees: " + employees.Rows.Count;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Employee ReadEmployeeFromForm()
        {
            if (cmbGender.SelectedIndex < 0) throw new ArgumentException("Please select gender.");
            if (cmbDepartment.SelectedIndex < 0) throw new ArgumentException("Please select a department.");

            Employee employee = new Employee();
            employee.EmpId = txtEmpId.Text;
            employee.EmpName = txtEmpName.Text;
            employee.EmpAge = Decimal.ToInt32(nudAge.Value);
            employee.EmpContact = txtContact.Text;
            employee.EmpGender = cmbGender.SelectedItem.ToString();
            employee.DepartmentId = Convert.ToInt32(cmbDepartment.SelectedValue);
            return employee;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn || !Session.CurrentUser.CanAddOrUpdateEmployees())
            { MessageBox.Show("Access denied for your role."); return; }
            try
            {
                Employee employee = ReadEmployeeFromForm();
                repository.Add(employee);
                MessageBox.Show("Employee added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadEmployees();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Input Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This Employee ID already exists. Use a different ID.", "Duplicate ID",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Database error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn || !Session.CurrentUser.CanAddOrUpdateEmployees())
            { MessageBox.Show("Access denied for your role."); return; }
            if (string.IsNullOrWhiteSpace(txtEmpId.Text))
            {
                MessageBox.Show("Select an employee from the table first.", "Select Employee",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            try
            {
                Employee employee = ReadEmployeeFromForm();
                int rows = repository.Update(employee);
                if (rows > 0)
                {
                    MessageBox.Show("Employee updated successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm(); LoadEmployees();
                }
                else MessageBox.Show("Employee not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Input Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn || !Session.CurrentUser.CanDeleteEmployees())
            { MessageBox.Show("Access denied. Only SuperAdmin can delete employees."); return; }
            if (string.IsNullOrWhiteSpace(txtEmpId.Text))
            {
                MessageBox.Show("Select an employee from the table first.", "Select Employee",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            DialogResult answer = MessageBox.Show("Delete employee " + txtEmpId.Text + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                int rows = repository.Delete(txtEmpId.Text.Trim());
                if (rows > 0)
                    MessageBox.Show("Employee deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Employee not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearForm(); LoadEmployees();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        private void ClearForm()
        {
            txtEmpId.Clear(); txtEmpName.Clear(); txtContact.Clear();
            nudAge.Value = nudAge.Minimum;
            cmbGender.SelectedIndex = -1;
            cmbDepartment.SelectedIndex = -1;
            dgvEmployees.ClearSelection();
            txtEmpId.Focus();
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];
            txtEmpId.Text = Convert.ToString(row.Cells["EmpId"].Value);
            txtEmpName.Text = Convert.ToString(row.Cells["EmpName"].Value);
            nudAge.Value = Convert.ToDecimal(row.Cells["EmpAge"].Value);
            txtContact.Text = Convert.ToString(row.Cells["EmpContact"].Value);
            cmbGender.SelectedItem = Convert.ToString(row.Cells["EmpGender"].Value);
            cmbDepartment.SelectedValue = Convert.ToInt32(row.Cells["DepartmentId"].Value);
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                Session.Clear();
                Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { LoadEmployees(); }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
