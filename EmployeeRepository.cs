using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeManagementCRUD
{
    public class EmployeeRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["EmployeeDb"].ConnectionString;

        public DataTable GetDepartments()
        {
            DataTable table = new DataTable();
            const string sql = "SELECT DepartmentId, DepartmentName FROM dbo.Departments ORDER BY DepartmentName;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                adapter.Fill(table);
            return table;
        }

        public DataTable GetAll(string keyword)
        {
            DataTable table = new DataTable();
            const string sql = @"
                SELECT e.EmpId, e.EmpName, e.EmpAge, e.EmpContact, e.EmpGender,
                       e.DepartmentId, d.DepartmentName
                FROM dbo.Emp_details AS e
                INNER JOIN dbo.Departments AS d ON d.DepartmentId = e.DepartmentId
                WHERE e.EmpId LIKE @keyword OR e.EmpName LIKE @keyword
                ORDER BY e.EmpId;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@keyword", SqlDbType.NVarChar, 100).Value = "%" + (keyword ?? "").Trim() + "%";
                adapter.Fill(table);
            }
            return table;
        }

        public int Add(Employee employee)
        {
            const string sql = @"
                INSERT INTO dbo.Emp_details
                    (EmpId, EmpName, EmpAge, EmpContact, EmpGender, DepartmentId)
                VALUES
                    (@id, @name, @age, @contact, @gender, @departmentId);";
            return Execute(sql, employee);
        }

        public int Update(Employee employee)
        {
            const string sql = @"
                UPDATE dbo.Emp_details
                SET EmpName = @name, EmpAge = @age, EmpContact = @contact,
                    EmpGender = @gender, DepartmentId = @departmentId
                WHERE EmpId = @id;";
            return Execute(sql, employee);
        }

        public int Delete(string employeeId)
        {
            const string sql = "DELETE FROM dbo.Emp_details WHERE EmpId = @id;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.NVarChar, 20).Value = employeeId;
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        private int Execute(string sql, Employee employee)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.NVarChar, 20).Value = employee.EmpId;
                command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = employee.EmpName;
                command.Parameters.Add("@age", SqlDbType.Int).Value = employee.EmpAge;
                command.Parameters.Add("@contact", SqlDbType.NVarChar, 20).Value = employee.EmpContact;
                command.Parameters.Add("@gender", SqlDbType.NVarChar, 10).Value = employee.EmpGender;
                command.Parameters.Add("@departmentId", SqlDbType.Int).Value = employee.DepartmentId;
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }
}
