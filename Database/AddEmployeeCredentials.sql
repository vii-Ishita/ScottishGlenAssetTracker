ALTER TABLE dbo.Employee
ADD passwordHash NVARCHAR(512) NULL;
CREATE UNIQUE INDEX UX_Employee_Email
ON dbo.Employee(email);