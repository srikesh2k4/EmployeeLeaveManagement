SQL


CREATE DATABASE EmployeeLeaveManagement;
GO
USE EmployeeLeaveManagement;
GO

CREATE SCHEMA EmployeeLeaveManagementSchema;
GO

CREATE TABLE EmployeeLeaveManagementSchema.Employee (
EmployeeId INT IDENTITY PRIMARY KEY,
Name VARCHAR(255) NOT NULL,
EmployeeRole VARCHAR(50) CHECK (EmployeeRole IN ('Employee','Manager','HR')),
IsActive BIT NOT NULL DEFAULT 1,
CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE EmployeeLeaveManagementSchema.LeaveRequests (
RequestId INT IDENTITY PRIMARY KEY,
EmployeeId INT NOT NULL,
FromDate DATE NOT NULL,
ToDate DATE NOT NULL,
Status VARCHAR(20) CHECK (Status IN ('Pending','Approved','Rejected','Cancelled')),
AppliedDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
ManagerComments VARCHAR(255) NULL,
CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Leave_Employee
        FOREIGN KEY (EmployeeId)
        REFERENCES EmployeeLeaveManagementSchema.Employee(EmployeeId)
);