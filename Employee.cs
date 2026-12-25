using System;
namespace EmployeeManagementCRUD
{
    public class Employee
    {
        private string empId, empName, empContact, empGender;
        private int empAge, departmentId;

        public string EmpId
        {
            get { return empId; }
            set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Employee ID is required."); empId = value.Trim(); }
        }
        public string EmpName
        {
            get { return empName; }
            set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Employee name is required."); empName = value.Trim(); }
        }
        public int EmpAge
        {
            get { return empAge; }
            set { if (value < 18 || value > 70) throw new ArgumentException("Age must be between 18 and 70."); empAge = value; }
        }
        public string EmpContact
        {
            get { return empContact; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Contact number is required.");
                string clean = value.Trim();
                if (clean.Length < 7 || clean.Length > 20) throw new ArgumentException("Contact number must contain 7 to 20 characters.");
                empContact = clean;
            }
        }
        public string EmpGender
        {
            get { return empGender; }
            set { if (value != "Male" && value != "Female" && value != "Other") throw new ArgumentException("Please select a valid gender."); empGender = value; }
        }
        public int DepartmentId
        {
            get { return departmentId; }
            set { if (value <= 0) throw new ArgumentException("Please select a department."); departmentId = value; }
        }
    }
}
