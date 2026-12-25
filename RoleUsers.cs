using System;

namespace EmployeeManagementCRUD
{
    public abstract class AppUser
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Role { get; protected set; }

        public abstract string GetDashboardTitle();
        public abstract bool CanAddOrUpdateEmployees();
        public abstract bool CanDeleteEmployees();
    }

    public sealed class SuperAdminUser : AppUser
    {
        public SuperAdminUser() { Role = "SuperAdmin"; }
        public override string GetDashboardTitle() { return "Super Admin Dashboard"; }
        public override bool CanAddOrUpdateEmployees() { return true; }
        public override bool CanDeleteEmployees() { return true; }
    }

    public sealed class HRManagerUser : AppUser
    {
        public HRManagerUser() { Role = "HRManager"; }
        public override string GetDashboardTitle() { return "HR Manager Dashboard"; }
        public override bool CanAddOrUpdateEmployees() { return true; }
        public override bool CanDeleteEmployees() { return false; }
    }

    public sealed class EmployeeUser : AppUser
    {
        public EmployeeUser() { Role = "Employee"; }
        public override string GetDashboardTitle() { return "Employee Dashboard"; }
        public override bool CanAddOrUpdateEmployees() { return false; }
        public override bool CanDeleteEmployees() { return false; }
    }

    public static class Session
    {
        public static AppUser CurrentUser { get; private set; }
        public static bool IsLoggedIn { get { return CurrentUser != null; } }

        public static void Start(AppUser user)
        {
            if (user == null) throw new ArgumentNullException("user");
            CurrentUser = user;
        }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}
