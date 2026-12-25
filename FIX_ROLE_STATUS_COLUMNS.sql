-- FIX_ROLE_STATUS_COLUMNS.sql
-- Run this script against the SAME LocalDB instance used by the application.
-- App.config targets (localdb)\MSSQLLocalDB / dbEmployeeDetails.
USE [dbEmployeeDetails];
GO

IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NULL
BEGIN
    THROW 50001, 'dbo.AppUsers does not exist. Run Database/schema.sql first.', 1;
END;
GO

IF COL_LENGTH(N'dbo.AppUsers', N'Role') IS NULL
BEGIN
    ALTER TABLE dbo.AppUsers
      ADD [Role] NVARCHAR(20) NOT NULL
      CONSTRAINT DF_AppUsers_Role DEFAULT (N'Employee') WITH VALUES;
END;
GO

IF COL_LENGTH(N'dbo.AppUsers', N'Status') IS NULL
BEGIN
    ALTER TABLE dbo.AppUsers
      ADD [Status] NVARCHAR(20) NOT NULL
      CONSTRAINT DF_AppUsers_Status DEFAULT (N'Active') WITH VALUES;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_AppUsers_Role')
BEGIN
    ALTER TABLE dbo.AppUsers WITH CHECK ADD CONSTRAINT CK_AppUsers_Role
      CHECK ([Role] IN (N'SuperAdmin', N'HRManager', N'Employee'));
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_AppUsers_Status')
BEGIN
    ALTER TABLE dbo.AppUsers WITH CHECK ADD CONSTRAINT CK_AppUsers_Status
      CHECK ([Status] IN (N'Active', N'Suspended', N'Pending'));
END;
GO

-- Verify the exact table and columns used by UserRepository.cs
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = N'dbo' AND TABLE_NAME = N'AppUsers'
ORDER BY ORDINAL_POSITION;

SELECT TOP (20) UserId, Username, Role, Status, CreatedAt
FROM dbo.AppUsers
ORDER BY UserId DESC;
GO
