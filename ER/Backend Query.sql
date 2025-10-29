-- Update user email
UPDATE [User]
SET Email = @newEmail
WHERE Email = @userEmail;

-- Make user admin by email
BEGIN TRANSACTION;
UPDATE [User]
SET Email = CONCAT('$-', Email)
WHERE Email = @email;
COMMIT TRANSACTION;

BEGIN TRANSACTION;
UPDATE Employee
SET CompanyId = CONCAT('Ad', SUBSTRING(CompanyId, 3, LEN(CompanyId)))
WHERE CompanyId = (SELECT CompanyId FROM Employee WHERE eEmail = @email);
COMMIT TRANSACTION;

-- Revoke admin rights by email
BEGIN TRANSACTION;
UPDATE [User]
SET Email = SUBSTRING(Email, 3, LEN(Email))
WHERE Email = @email;

UPDATE Employee
SET CompanyId = SUBSTRING(CompanyId, 3, LEN(CompanyId))
WHERE eEmail = @email;
COMMIT TRANSACTION;

-- Get the last added bill ID
SELECT MAX(Bill_Id) AS Latest_Bill_Id FROM Bill;

-- Update bill status for a subtask
UPDATE SubTask
SET sBill_Id = @val
WHERE subTaskName = @subtaskName;

-- Insert a new bill
INSERT INTO Bill (amount, [date], [Payment_Location], [Payment_Gateway], [bClientEmail], [bServiceId], status)
VALUES (@amount, @date, @PaymentLocation, @PaymentGateway, @ClientEm, @servId, 'pending');

-- Retrieve services by law ID
SELECT DISTINCT s.Service_Name
FROM Service AS s
JOIN SubTask AS st ON st.tServiceId = s.Service_ID
JOIN WORKS_ON AS w ON w.wTask_Id = st.subTask_Id
WHERE w.wCompanyId = @lawId;

-- Retrieve subtasks by service name and law ID
SELECT ST.subTaskName
FROM SubTask AS ST
JOIN WORKS_ON AS w ON ST.subTask_Id = w.wTask_Id
JOIN Service AS s ON s.Service_ID = st.tServiceId
JOIN Bill AS b ON b.Bill_Id = st.sBill_Id
WHERE s.Service_Name = @serviceName AND W.wCompanyId = @lawId;

-- Retrieve bill statuses by service name and law ID
SELECT b.[status]
FROM SubTask AS ST
JOIN WORKS_ON AS w ON ST.subTask_Id = w.wTask_Id
JOIN Service AS s ON s.Service_ID = st.tServiceId
JOIN Bill AS b ON b.Bill_Id = st.sBill_Id
WHERE s.Service_Name = @serviceName AND W.wCompanyId = @lawId;

-- Get bill status by subtask name and law ID
SELECT b.status
FROM Bill AS b
JOIN SubTask AS s ON s.sBill_Id = b.Bill_Id
WHERE s.subTaskName = @name AND b.bClientEmail = @clientEm;

-- Retrieve bills by law ID
SELECT [Amount], [Date], [Payment_Location], [Payment_Gateway], [bClientEmail], b.[status]
FROM Lawyer L
JOIN WORKS_ON W ON L.lCompanyId = W.wCompanyId
JOIN SubTask S ON W.wTask_Id = S.subTask_Id
JOIN Bill B ON S.sBill_Id = B.Bill_Id
WHERE L.lCompanyId = @lawId;

-- Search bills by search term
SELECT
    B.Bill_Id,
    S.subTaskName AS Subtask,
    C.cName AS ClientName,
    B.Amount,
    B.Payment_Location,
    B.Payment_Gateway,
    E.Fname + ' ' + E.Lname AS LawyerName,
    B.[Date],
    B.[Status]
FROM
    Bill AS B
INNER JOIN
    SubTask AS S ON S.sBill_Id = B.Bill_Id
INNER JOIN
    Client_Company AS C ON C.cEmail = B.bClientEmail
INNER JOIN
    WORKS_ON AS W ON W.wTask_Id = S.subTask_Id
INNER JOIN
    Employee AS E ON E.CompanyId = W.wCompanyId
WHERE
    B.Bill_Id LIKE @searchTerm OR
    S.subTaskName LIKE @searchTerm OR
    C.cName LIKE @searchTerm OR
    E.Fname + ' ' + E.Lname LIKE @searchTerm;

-- Account search by dates
SELECT
    B.Bill_Id,
    C.cName AS ClientName,
    B.Amount,
    B.Payment_Location,
    B.Payment_Gateway,
    B.[Date]
FROM
    Bill AS B
INNER JOIN
    SubTask AS S ON S.sBill_Id = B.Bill_Id
INNER JOIN
    Client_Company AS C ON C.cEmail = B.bClientEmail
WHERE
    (B.Bill_Id LIKE @searchTerm OR
    C.cName LIKE @searchTerm)
    OR B.[Status] LIKE @searchTerm
    OR B.Payment_Location LIKE @searchTerm
    OR B.[Date] LIKE CAST(@DATE AS date)
    OR CAST(B.Amount AS VARCHAR) LIKE @searchTerm;

-- Account search bills by search term
SELECT
    B.Bill_Id,
    C.cName AS ClientName,
    B.Amount,
    B.Payment_Location,
    B.Payment_Gateway,
    B.[Date]
FROM
    Bill AS B
INNER JOIN
    SubTask AS S ON S.sBill_Id = B.Bill_Id
INNER JOIN
    Client_Company AS C ON C.cEmail = B.bClientEmail
WHERE
    (B.Bill_Id LIKE @searchTerm OR
    C.cName LIKE @searchTerm)
    OR B.[Status] LIKE @searchTerm
    OR B.Payment_Location LIKE @searchTerm;

-- Retrieve pending bills
SELECT DISTINCT
    B.Bill_Id,
    S.subTaskName AS Subtask,
    C.cName AS ClientName,
    B.Amount,
    B.Payment_Location,
    B.Payment_Gateway,
    (E.Fname + ' ' + E.Lname) AS [Lawyer Name],
    B.[Date]
FROM
    Bill AS B
INNER JOIN
    SubTask AS S ON S.sBill_Id = B.Bill_Id
INNER JOIN
    Client_Company AS C ON C.cEmail = B.bClientEmail
INNER JOIN
    SubTask AS st ON st.sBill_Id = B.Bill_Id
INNER JOIN
    WORKS_ON AS W ON w.wTask_Id = st.subTask_Id
INNER JOIN
    Employee AS E ON E.CompanyId = W.wCompanyId
WHERE
    B.[Status] LIKE 'pending';

-- Retrieve account pending bills
SELECT
    B.Bill_Id,
    C.cName AS ClientName,
    B.Amount,
    B.Payment_Location,
    B.Payment_Gateway,
    B.[Date]
FROM
    Bill AS B
INNER JOIN
    SubTask AS S ON S.sBill_Id = B.Bill_Id
INNER JOIN
    Client_Company AS C ON C.cEmail = B.bClientEmail
WHERE
    B.[Status] LIKE 'pending'
ORDER BY
    B.[Date] DESC;

-- Retrieve bills history
SELECT DISTINCT
    B.Bill_Id,
    S.subTaskName AS Subtask,
    C.cName AS ClientName,
    B.Amount,
    B.Payment_Location,
    B.Payment_Gateway,
    (E.Fname + ' ' + E.Lname) AS [Lawyer Name],
    B.[Date],
    B.[Status]
FROM
    Bill AS B
INNER JOIN
    SubTask AS S ON S.sBill_Id = B.Bill_Id
INNER JOIN
    Client_Company AS C ON C.cEmail = B.bClientEmail
INNER JOIN
    SubTask AS st ON st.sBill_Id = B.Bill_Id
INNER JOIN
    WORKS_ON AS W ON w.wTask_Id = st.subTask_Id
INNER JOIN
    Employee AS E ON E.CompanyId = W.wCompanyId
WHERE
    B.[Status] NOT LIKE 'pending'
ORDER BY
    B.[Date] DESC;

-- Retrieve account bills history
SELECT
    B.Bill_Id,
    C.cName AS ClientName,
    B.Amount,
    B.Payment_Location,
    B.Payment_Gateway,
    B.[Date]
FROM
    Bill AS B
INNER JOIN
    SubTask AS S ON S.sBill_Id = B.Bill_Id
INNER JOIN
    Client_Company AS C ON C.cEmail = B.bClientEmail
WHERE
    B.[Status] NOT LIKE 'pending'
ORDER BY
    B.[Date] DESC;

-- Manager main table
SELECT
    Employee.Fname + ' ' + Employee.Lname AS Lawyer,
    [SERVICE].[Service_Name],
    Client_Company.cName AS [Company Name],
    [SERVICE].Cost AS Profit,
    DATEDIFF(day, Start_Date, End_Date) AS [Days Taken],
    [SERVICE].[Start_Date] AS [Start Date],
    [SERVICE].End_Date AS [End Date]
FROM
    [SERVICE]
JOIN
    Client_Company ON [SERVICE].sClientEmail = Client_Company.cEmail
JOIN
    SubTask ON [SERVICE].Service_Id = SubTask.tServiceId
JOIN
    Works_on ON SubTask.subTask_Id = Works_on.wTask_Id
JOIN
    Employee ON Works_on.wCompanyId = Employee.CompanyId
ORDER BY
    Employee.Fname, Employee.Lname;

-- Manager main table info
SELECT
    Employee.Fname + ' ' + Employee.Lname,
    lCompanyId,
    ExperienceYears,
    EmploymentDate,
    Salary,
    eEmail,
    Degree_Enrollment,
    Legal_Concentration,
    NumberOfClients,
    Username
FROM
    Employee
JOIN
    Lawyer L ON Employee.CompanyId = L.lCompanyId
JOIN
    [User] U ON U.Email = Employee.eEmail
ORDER BY
    Employee.Fname, Employee.Lname;

SELECT cName FROM Client_Company WHERE cName = @name;

SELECT Client_Code FROM Client_Company WHERE cName = @name;

SELECT cEmail FROM Client_Company WHERE cName = @name;

SELECT Client_Code FROM Client_Company WHERE Email = @Email;

INSERT INTO [dbo].[User] ([Address], PhoneNumber, Email)
VALUES (@Address, @PhoneNumber, @Email);

INSERT INTO [dbo].[Client_Company] (cName, cEmail, Commercial_Office_Name, Commercial_Record_History, 
                                    Foreign_Contribution_percent, Company_Status, Directors_Board_Status, [Type])
VALUES (@cName, @cEmail, @Commercial_Office_Name, @Commercial_Record_History, 
        @Foreign_Contribution_percent, @Company_Status, @Directors_Board_Status, @Type);

INSERT INTO Service (Service_Name, sClientEmail)
VALUES (@ServiceName, @ClientEmail);

SELECT 
    s.Service_ID,
    s.Service_Name,
    s.Required_Document,
    s.Cost,
    s.Start_Date,
    s.End_Date,
    CONCAT(e.Fname, ' ', e.Lname) AS Lawyer_Name,
    u.PhoneNumber,
    cc.cName AS Client_Company_Name
FROM 
    Service s
INNER JOIN 
    SubTask st ON s.Service_ID = st.tServiceId
INNER JOIN 
    WORKS_ON wo ON st.subTask_Id = wo.wTask_Id
INNER JOIN 
    Lawyer l ON wo.wCompanyId = l.lCompanyId
INNER JOIN 
    Employee e ON l.lCompanyId = e.CompanyId
INNER JOIN 
    [User] u ON e.eEmail = u.Email
INNER JOIN 
    Client_Company cc ON s.sClientEmail = cc.cEmail
WHERE cc.cName = Sphinx Electronics;

SELECT Employee.CompanyId FROM [User], Employee 
WHERE [User].Email = Employee.eEmail AND Email = @email;

SELECT Employee.Fname FROM [User], Employee 
WHERE [User].Email = Employee.eEmail AND Email = @email;

SELECT Employee.Lname FROM [User], Employee 
WHERE [User].Email = Employee.eEmail AND Email = @email;

SELECT Employee.password FROM [User], Employee 
WHERE [User].Email = Employee.eEmail AND Email = @email;

SELECT Employee.CompanyId FROM [User], Employee 
WHERE [User].Email = Employee.eEmail AND Email = @email;

UPDATE Employee SET password = @newPass WHERE eEmail = @email;

DELETE FROM WORKS_ON
WHERE wCompanyId IN (SELECT Companyid FROM Employee WHERE eEmail LIKE @Email);

DELETE FROM PAYS
WHERE pCompanyId IN (SELECT Companyid FROM Employee WHERE eEmail LIKE @Email);

DELETE FROM Lawyer
WHERE lCompanyid IN (SELECT Companyid FROM Employee WHERE eEmail LIKE @Email);

DELETE FROM Employee
WHERE eEmail LIKE @Email;

DELETE FROM [User]
WHERE Email LIKE @Email;

SELECT Employee.EmploymentDate, Employee.Salary, CONCAT(Employee.Fname, ' ', Employee.Lname) AS FullName, 
       Employee.National_Id, [User].PhoneNumber, [User].Email, CompanyId
FROM [User]
JOIN Employee ON [User].Email = Employee.eEmail
ORDER BY Employee.Fname ASC, Employee.Lname ASC;

INSERT INTO [dbo].[User] ([Address], PhoneNumber, Email) 
VALUES (@address, @phone, @email);

INSERT INTO Employee (ExperienceYears, EmploymentDate, Salary, National_Id, Fname, Lname, password, CompanyId, eEmail) 
VALUES (@experience, @date, @salary, @nId, @fname, @lname, @password, @cId, @eEmail);

BEGIN TRANSACTION;

UPDATE [User]
SET Email = CONCAT('$-', Email)
WHERE Email = @email;

UPDATE Employee
SET CompanyId = CONCAT('Ad', SUBSTRING(CompanyId, 3, LEN(CompanyId)))
WHERE CompanyId = @cId;

COMMIT TRANSACTION;

UPDATE [User] SET PhoneNumber = @newPhoneNumber WHERE Email = @userEmail;

UPDATE [User] SET Address = @newAddress WHERE Email = @userEmail;

UPDATE Employee SET Salary = @newSalary WHERE eEmail = @userEmail;
