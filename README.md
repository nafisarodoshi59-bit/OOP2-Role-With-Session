# Employee Management System — Login, Registration and CRUD

## Features
- User registration with unique usernames
- Login with PBKDF2-HMAC-SHA256 password hashing (100,000 iterations) and per-user random salt
- Logout returns to the login screen
- Employee Create, Read, Update and Delete
- Search by Employee ID or employee name
- DataGridView displays SQL Server records
- Department ComboBox is populated from SQL Server
- Parameterized SQL queries

## Requirements
- Windows
- Visual Studio 2022
- .NET Framework 4.8 Developer Pack
- SQL Server Express LocalDB (`(localdb)\MSSQLLocalDB`)

## Database setup (do this once)
1. Open Visual Studio.
2. Select View > SQL Server Object Explorer.
3. Connect to `(localdb)\MSSQLLocalDB`.
4. Right-click the server and choose New Query.
5. Open `Database/schema.sql` from this project.
6. Copy all its contents into the query window and click Execute.
7. The script creates `dbEmployeeDetails`, Departments, Emp_details, sample employee rows and AppUsers.

## Open and run
1. Extract the ZIP file to a normal folder (do not run from inside the ZIP).
2. Open `EmployeeManagementCRUD.sln` in Visual Studio 2022.
3. If Visual Studio asks to retarget, select .NET Framework 4.8.
4. In Solution Explorer, right-click `EmployeeManagementCRUD` and choose Set as Startup Project.
5. Choose Build > Rebuild Solution.
6. Press F5.

## First use
1. The Login window opens first.
2. Click CREATE ACCOUNT.
3. Enter a username (at least 3 characters) and password (at least 8 characters).
4. Confirm the password and click REGISTER.
5. Return to Login and sign in.
6. Use the Employee Management screen.
7. Click LOGOUT to return to Login.

## Database connection
`App.config` uses:
`Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=dbEmployeeDetails;Integrated Security=True`

If your SQL Server instance has a different name, update the `EmployeeDb` connection string in `App.config`.

## Project files
- `Program.cs` — starts LoginForm
- `LoginForm.cs` — login interface and authentication
- `RegisterForm.cs` — registration interface
- `UserRepository.cs` — registration/login database operations and password hashing
- `Form1.cs` / `Form1.Designer.cs` — existing Employee CRUD dashboard and Logout button
- `EmployeeRepository.cs` — employee/departments database operations
- `Database/schema.sql` — complete database setup script

## Notes
- The first account must be created through the Registration screen.
- This is a classroom/demo authentication implementation. For a production system, add account lockout, password reset, HTTPS-backed services, and role-based authorization.


## Security and scope notes
- Login uses parameterized SQL and PBKDF2-HMAC-SHA256 password hashes with a per-user random salt.
- The Login button is disabled after three unsuccessful attempts for the current application session. Restarting the app resets this in-memory counter.
- Logout closes the employee dashboard and returns to the login window.
- This is an Employee Management CRUD application with one registered-user account type. It does **not** implement the three role-specific dashboards, user approval/suspension, or super-admin user management required by the manual's full role-based Lab 09 specification.
- Run the application on Windows with Visual Studio and SQL Server LocalDB. This package was source-inspected, but it has not been compiled or executed in this environment.
