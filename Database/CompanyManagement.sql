/*
    Schema for the CompanyManagement database used by CompanyManagementDataLayer
    (CMDataClasses.dbml). Run against an empty database named CompanyManagement.

    Foreign keys are added after the tables because Department and Employee
    reference each other.
*/

CREATE TABLE dbo.[Address]
(
    AddressId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Address PRIMARY KEY,
    Address1 VARCHAR(100) NULL,
    Address2 VARCHAR(100) NULL,
    City VARCHAR(20) NULL,
    [State] VARCHAR(20) NULL,
    Pincode VARCHAR(20) NULL
);
GO

CREATE TABLE dbo.Company
(
    CompanyId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Company PRIMARY KEY,
    CompanyName VARCHAR(50) NOT NULL,
    AddressId INT NULL
);
GO

CREATE TABLE dbo.Client
(
    ClientId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Client PRIMARY KEY,
    CompanyId INT NOT NULL,
    AddressId INT NOT NULL,
    ClientName VARCHAR(20) NOT NULL,
    ClientEmail VARCHAR(50) NULL,
    ClientPhone VARCHAR(20) NULL
);
GO

CREATE TABLE dbo.DepartmentMaster
(
    DepartmentMasterId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_DepartmentMaster PRIMARY KEY,
    DepartmentName VARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.Designation
(
    DesignationId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Designation PRIMARY KEY,
    DesignationName VARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.StatusMaster
(
    StatusId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_StatusMaster PRIMARY KEY,
    StatusName VARCHAR(50) NOT NULL
);
GO

CREATE TABLE dbo.Department
(
    DepartmentId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Department PRIMARY KEY,
    CompanyId INT NOT NULL,
    DepartmentMasterId INT NOT NULL,
    DepartmentHeadId INT NOT NULL
);
GO

CREATE TABLE dbo.Employee
(
    EmployeeId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Employee PRIMARY KEY,
    DepartmentId INT NOT NULL,
    DesignationId INT NOT NULL,
    AddressId INT NOT NULL,
    FirstName VARCHAR(20) NOT NULL,
    MiddleName VARCHAR(20) NULL,
    LastName VARCHAR(20) NOT NULL,
    Email VARCHAR(30) NULL,
    Phone VARCHAR(20) NULL,
    Salary DECIMAL(10, 2) NULL,
    JoinDate DATETIME NULL,
    Dob DATETIME NULL
);
GO

CREATE TABLE dbo.Project
(
    ProjectId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Project PRIMARY KEY,
    ClientId INT NOT NULL,
    DepartmentId INT NOT NULL,
    StatusId INT NOT NULL,
    ProjectName VARCHAR(100) NOT NULL,
    ProjectDescription VARCHAR(MAX) NULL,
    StartDate DATETIME NULL,
    EndDate DATETIME NULL
);
GO

CREATE TABLE dbo.Task
(
    TaskId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Task PRIMARY KEY,
    StatusId INT NOT NULL,
    TaskTittle VARCHAR(100) NOT NULL,
    TaskDescription VARCHAR(MAX) NULL
);
GO

CREATE TABLE dbo.TechnologyMaster
(
    TechnologyId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_TechnologyMaster PRIMARY KEY,
    TechnologyName VARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.EmployeeProject
(
    EmployeeProjectId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_EmployeeProject PRIMARY KEY,
    EmployeeId INT NOT NULL,
    ProjectId INT NOT NULL,
    CONSTRAINT UQ_EmployeeProject UNIQUE (EmployeeId, ProjectId)
);
GO

CREATE TABLE dbo.EmployeeTask
(
    EmployeeTaskId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_EmployeeTask PRIMARY KEY,
    EmployeeId INT NOT NULL,
    TaskId INT NOT NULL,
    CONSTRAINT UQ_EmployeeTask UNIQUE (EmployeeId, TaskId)
);
GO

CREATE TABLE dbo.ProjectTask
(
    ProjectTaskId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ProjectTask PRIMARY KEY,
    ProjectId INT NOT NULL,
    TaskId INT NOT NULL,
    CONSTRAINT UQ_ProjectTask UNIQUE (ProjectId, TaskId)
);
GO

CREATE TABLE dbo.ProjectTechnology
(
    ProjectTechnologyId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ProjectTechnology PRIMARY KEY,
    ProjectId INT NOT NULL,
    TechnologyId INT NOT NULL,
    CONSTRAINT UQ_ProjectTechnology UNIQUE (ProjectId, TechnologyId)
);
GO

CREATE TABLE dbo.TaskTechnology
(
    TaskTechnologyId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_TaskTechnology PRIMARY KEY,
    TaskId INT NOT NULL,
    TechnologyId INT NOT NULL,
    CONSTRAINT UQ_TaskTechnology UNIQUE (TaskId, TechnologyId)
);
GO

ALTER TABLE dbo.Company ADD CONSTRAINT FK_Company_Address
    FOREIGN KEY (AddressId) REFERENCES dbo.[Address] (AddressId);
GO

ALTER TABLE dbo.Client ADD CONSTRAINT FK_Client_Company
    FOREIGN KEY (CompanyId) REFERENCES dbo.Company (CompanyId);
GO

ALTER TABLE dbo.Client ADD CONSTRAINT FK_Client_Address
    FOREIGN KEY (AddressId) REFERENCES dbo.[Address] (AddressId);
GO

ALTER TABLE dbo.Department ADD CONSTRAINT FK_Department_Company
    FOREIGN KEY (CompanyId) REFERENCES dbo.Company (CompanyId);
GO

ALTER TABLE dbo.Department ADD CONSTRAINT FK_Department_DepartmentMaster
    FOREIGN KEY (DepartmentMasterId) REFERENCES dbo.DepartmentMaster (DepartmentMasterId);
GO

ALTER TABLE dbo.Department ADD CONSTRAINT FK_Department_Employee
    FOREIGN KEY (DepartmentHeadId) REFERENCES dbo.Employee (EmployeeId);
GO

ALTER TABLE dbo.Employee ADD CONSTRAINT FK_Employee_Department
    FOREIGN KEY (DepartmentId) REFERENCES dbo.Department (DepartmentId);
GO

ALTER TABLE dbo.Employee ADD CONSTRAINT FK_Employee_Designation
    FOREIGN KEY (DesignationId) REFERENCES dbo.Designation (DesignationId);
GO

ALTER TABLE dbo.Employee ADD CONSTRAINT FK_Employee_Address
    FOREIGN KEY (AddressId) REFERENCES dbo.[Address] (AddressId);
GO

ALTER TABLE dbo.Project ADD CONSTRAINT FK_Project_Client
    FOREIGN KEY (ClientId) REFERENCES dbo.Client (ClientId);
GO

ALTER TABLE dbo.Project ADD CONSTRAINT FK_Project_Department
    FOREIGN KEY (DepartmentId) REFERENCES dbo.Department (DepartmentId);
GO

ALTER TABLE dbo.Project ADD CONSTRAINT FK_Project_StatusMaster
    FOREIGN KEY (StatusId) REFERENCES dbo.StatusMaster (StatusId);
GO

ALTER TABLE dbo.Task ADD CONSTRAINT FK_Task_StatusMaster
    FOREIGN KEY (StatusId) REFERENCES dbo.StatusMaster (StatusId);
GO

ALTER TABLE dbo.EmployeeProject ADD CONSTRAINT FK_EmployeeProject_Employee
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee (EmployeeId);
GO

ALTER TABLE dbo.EmployeeProject ADD CONSTRAINT FK_EmployeeProject_Project
    FOREIGN KEY (ProjectId) REFERENCES dbo.Project (ProjectId);
GO

ALTER TABLE dbo.EmployeeTask ADD CONSTRAINT FK_EmployeeTask_Employee
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee (EmployeeId);
GO

ALTER TABLE dbo.EmployeeTask ADD CONSTRAINT FK_EmployeeTask_Task
    FOREIGN KEY (TaskId) REFERENCES dbo.Task (TaskId);
GO

ALTER TABLE dbo.ProjectTask ADD CONSTRAINT FK_ProjectTask_Project
    FOREIGN KEY (ProjectId) REFERENCES dbo.Project (ProjectId);
GO

ALTER TABLE dbo.ProjectTask ADD CONSTRAINT FK_ProjectTask_Task
    FOREIGN KEY (TaskId) REFERENCES dbo.Task (TaskId);
GO

ALTER TABLE dbo.ProjectTechnology ADD CONSTRAINT FK_ProjectTechnology_Project
    FOREIGN KEY (ProjectId) REFERENCES dbo.Project (ProjectId);
GO

ALTER TABLE dbo.ProjectTechnology ADD CONSTRAINT FK_ProjectTechnology_TechnologyMaster
    FOREIGN KEY (TechnologyId) REFERENCES dbo.TechnologyMaster (TechnologyId);
GO

ALTER TABLE dbo.TaskTechnology ADD CONSTRAINT FK_TaskTechnology_Task
    FOREIGN KEY (TaskId) REFERENCES dbo.Task (TaskId);
GO

ALTER TABLE dbo.TaskTechnology ADD CONSTRAINT FK_TaskTechnology_TechnologyMaster
    FOREIGN KEY (TechnologyId) REFERENCES dbo.TechnologyMaster (TechnologyId);
GO

/* Reference data. The identity values must match CMEnum.Status and CMEnum.Designation. */
SET IDENTITY_INSERT dbo.StatusMaster ON;
INSERT INTO dbo.StatusMaster (StatusId, StatusName)
VALUES (1, 'Not Started'), (2, 'Active'), (3, 'Completed'), (4, 'Delayed');
SET IDENTITY_INSERT dbo.StatusMaster OFF;
GO

SET IDENTITY_INSERT dbo.Designation ON;
INSERT INTO dbo.Designation (DesignationId, DesignationName)
VALUES (1, 'Department Head'), (2, 'Manager'), (3, 'Engineer');
SET IDENTITY_INSERT dbo.Designation OFF;
GO
