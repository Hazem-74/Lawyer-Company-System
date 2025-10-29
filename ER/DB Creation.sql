-- DashCompany DB
-- ===============================================
-- DB Creation
-- ===============================================

CREATE DATABASE Test9

-- ===============================================
-- DashCompany --> User
-- ===============================================

CREATE TABLE [User] (
    [Address] VARCHAR(255),
    PhoneNumber VARCHAR(35) NOT NULL,
	
	Email VARCHAR(255) PRIMARY KEY,

);

-- ===============================================
-- DashCompany --> Employee
-- ===============================================

CREATE TABLE Employee (
    ExperienceYears INT,
    EmploymentDate DATE NOT NULL,
    Salary MONEY NOT NULL,
    National_Id VARCHAR(50) UNIQUE NOT NULL,
	
	Fname VARCHAR(20) NOT NULL,
	Lname VARCHAR(20) NOT NULL,
	[password] VARCHAR(20) NOT NULL,
  
	eEmail VARCHAR(255) DEFAULT 0,

	CompanyId VARCHAR(50) PRIMARY KEY

	 FOREIGN KEY (eEmail) REFERENCES [User](Email) --> User --> Employee (SuperEntity)
	 ON DELETE SET DEFAULT ON UPDATE CASCADE
);

-- ===============================================
-- DashCompany --> Client_Company
-- ===============================================

CREATE TABLE Client_Company (

	[cName] VARCHAR(100) NOT NULL,
	cEmail VARCHAR(255) UNIQUE DEFAULT 0,

	Commercial_Office_Name        VARCHAR(30) NOT NULL CHECK (Commercial_Office_Name IN ('Cairo', 'Alexandria', 'Giza', 'Shubra El Kheima', 'Port Said', 'Suez', 'Luxor', 'Mansoura', 'El-Mahalla El-Kubra', 'Tanta', 'Asyut', 'Ismailia', 'Fayyum', 'Zagazig', 'Aswan')),
	Commercial_Record_History     INT         NOT NULL CHECK (Commercial_Record_History IN (1981, 2017)),
	Foreign_Contribution_percent  FLOAT(30)   NOT NULL CHECK (Foreign_Contribution_percent < 1.0), 
	Company_Status                VARCHAR(15) NOT NULL CHECK (Company_Status IN ('valid', 'not valid')),
	Directors_Board_Status        VARCHAR(15) NOT NULL CHECK (Directors_Board_Status IN ('valid', 'not valid')),
	[Type]                          VARCHAR(20) NOT NULL CHECK (Type IN ('contribution', 'Liability', 'One person', 'limited partnership', 'General Partnership')),
	

	PRIMARY KEY(cEmail),

	FOREIGN KEY (cEmail) REFERENCES [User](Email) --> User --> ClientCompany (SuperEntity)
	 ON DELETE SET DEFAULT ON UPDATE CASCADE
);

-- ===============================================
-- DashCompany --> Accountant
-- ===============================================

CREATE TABLE Accountant (
  
  aCompanyId VARCHAR(50) DEFAULT 'AC001',
  PRIMARY KEY(aCompanyId),

  FOREIGN KEY (aCompanyId) REFERENCES Employee(CompanyId) --> Employee --> Accountant (SuperEntity)
  --ON DELETE SET NULL ON UPDATE CASCADE
);


-- ===============================================
-- DashCompany --> Lawyer
-- ===============================================

CREATE TABLE Lawyer(
  Degree_Enrollment VARCHAR(255),
  Legal_Concentration VARCHAR(255) NOT NULL,
  
  ManagerId VARCHAR(50),
  
  lCompanyId VARCHAR(50) DEFAULT 0,

  PRIMARY KEY(lCompanyId),

  FOREIGN KEY (ManagerId) REFERENCES Lawyer(lCompanyId), --> Manages Relationship
  --ON DELETE SET NULL ON UPDATE CASCADE

  FOREIGN KEY (lCompanyId) REFERENCES Employee(CompanyId) --> Employee --> Accountant (SuperEntity)
	ON DELETE SET DEFAULT ON UPDATE CASCADE
);

-- ===============================================
-- DashCompany --> Service
-- ===============================================

CREATE TABLE Service (
	 [Start_Date] DATE NOT NULL,
	 End_Date DATE NOT NULL,
	 Cost			   MONEY NOT NULL,
	 INCOME			   MONEY NOT NULL,
	 Required_Document VARCHAR(350) NOT NULL,
	 Service_Name      VARCHAR(50) NOT NULL,

	 sClientEmail VARCHAR(255),

	 Service_ID VARCHAR(50)  NOT NULL,

	 PRIMARY KEY (Service_ID),

	 FOREIGN KEY (sClientEmaiL) REFERENCES Client_Company(cEmail) --> Requests Relationship ****************************
	 ON DELETE SET NULL ON UPDATE CASCADE
);

-- ===============================================
-- DashCompany --> SubTask
-- ===============================================

CREATE TABLE SubTask(
	
	[Status] BIT NOT NULL,

	subTaskName VARCHAR(50) NOT NULL,

	tServiceId VARCHAR(50),

	tManagerId VARCHAR(50),

	subTask_Id VARCHAR(50) PRIMARY KEY,

	FOREIGN KEY (tServiceId) REFERENCES Service(Service_ID) --> Generate Relationship
	ON DELETE SET NULL ON UPDATE CASCADE,

	FOREIGN KEY (tManagerId) REFERENCES Lawyer(lCompanyId) --> Distribute Relationship
	--ON DELETE SET NULL ON UPDATE CASCADE,
);

-- ===============================================
-- DashCompany --> Bill
-- ===============================================

CREATE TABLE Bill(
	Amount MONEY NOT NULL,
	[Date] DATE NOT NULL,
	Payment_Location VARCHAR(255) NOT NULL,
	Payment_Gateway VARCHAR(255) NOT NULL,

	accountantId VARCHAR(50) DEFAULT 'AC001',

	bClientEmail VARCHAR(255),

	bServiceId VARCHAR(50),

	Bill_Id int PRIMARY KEY IDENTITY(1,1),

	FOREIGN KEY (bClientEmail) REFERENCES Client_Company(cEmail), --> Bill_recet Relationship
	--ON DELETE SET NULL ON UPDATE CASCADE,

	FOREIGN KEY (accountantId) REFERENCES Accountant(aCompanyId), --> Process Relationship

	FOREIGN KEY (bServiceId) REFERENCES Service(Service_ID) --> Costs Relationship
	ON DELETE SET NULL ON UPDATE CASCADE,

);

-- ===============================================
-- DashCompany --> PAYS (Lawyer + Bill) --> Relationship
-- ===============================================

CREATE TABLE PAYS (
    
	pBill_Id INT DEFAULT 0,
	pCompanyId VARCHAR(50) DEFAULT 0,

	PRIMARY KEY (pBill_Id, pCompanyId),

	FOREIGN KEY (pBill_Id) REFERENCES Bill(Bill_Id)
	ON DELETE SET DEFAULT ON UPDATE CASCADE,

	FOREIGN KEY (pCompanyId) REFERENCES Lawyer(lCompanyId)
	--ON DELETE SET DEFAULT ON UPDATE CASCADE

);

-- ===============================================
-- DashCompany --> Works_on (Lawyer + Task) --> Relationship
-- ===============================================

CREATE TABLE WORKS_ON (
    
	wTask_Id VARCHAR(50) DEFAULT 0,
	wCompanyId VARCHAR(50) DEFAULT 0,

	PRIMARY KEY (wTask_Id, wCompanyId),

	FOREIGN KEY (wTask_Id) REFERENCES SubTask(subTask_Id)
	ON DELETE SET DEFAULT ON UPDATE CASCADE,

	FOREIGN KEY (wCompanyId) REFERENCES Lawyer(lCompanyId)
	--ON DELETE SET DEFAULT ON UPDATE CASCADE
);

ALTER TABLE Bill
ADD [status] VARCHAR(10) NOT NULL DEFAULT 'pending'
CHECK ([status] IN ('approved', 'declined', 'pending'));

ALTER TABLE SubTask
ALTER COLUMN subTaskName VARCHAR(100);

-- Step 1: Add the new column to the SubTask table
ALTER TABLE SubTask
ADD sBill_Id INT;

-- Step 2: Add the foreign key constraint
ALTER TABLE SubTask
ADD CONSTRAINT FK_SubTask_Bill
FOREIGN KEY (sBill_Id) REFERENCES Bill(Bill_Id)

ALTER TABLE Client_Company
ADD Client_Code varchar(50);

ALTER TABLE Client_Company 
ADD CONSTRAINT UQ_Client_Code (Client_Code);

WITH CTE AS (
    SELECT
        cName,
        (LEFT(cName, 6) + CAST(ROW_NUMBER() OVER (ORDER BY cName) AS VARCHAR) + CAST(Foreign_Contribution_percent AS VARCHAR)) AS Generated_Client_Code
    FROM
        Client_Company
)
UPDATE cc
SET cc.Client_Code = cte.Generated_Client_Code
FROM Client_Company cc
JOIN CTE cte
ON cc.cName = cte.cName;


-- Drop the existing columns if they exist
ALTER TABLE Service
DROP COLUMN IF EXISTS Start_Date
ALTER TABLE Service
DROP COLUMN IF EXISTS End_Date;

-- Add the columns back with default constraints
ALTER TABLE Service
ADD Start_Date DATE NOT NULL DEFAULT GETDATE()
ALTER TABLE Service
ADD End_Date DATE NOT NULL DEFAULT DATEADD(week, 2, GETDATE());

-- Step 1: Drop the existing columns if they exist
ALTER TABLE Service
DROP COLUMN IF EXISTS Start_Date,
DROP COLUMN IF EXISTS End_Date,
DROP COLUMN IF EXISTS INCOME;


ALTER TABLE Service DROP COLUMN IF EXISTS INCOME;
ALTER TABLE Service ADD INCOME MONEY NOT NULL DEFAULT 0;
UPDATE Service SET INCOME = 0.9 * Cost;



CREATE TRIGGER InsertServiceDefaults
ON Service
INSTEAD OF INSERT
AS
BEGIN
    DECLARE @maxID INT;

    -- Get the max Service_ID for enumeration
    SELECT @maxID = ISNULL(MAX(CAST(SUBSTRING(Service_ID, 3, LEN(Service_ID)) AS INT)), 0) FROM Service;

    INSERT INTO Service (Start_Date, End_Date, Cost, INCOME, Required_Document, Service_Name, sClientEmail, Service_ID)
    SELECT 
        ISNULL(i.Start_Date, GETDATE()),
        ISNULL(i.End_Date, DATEADD(week, 2, ISNULL(i.Start_Date, GETDATE()))),
        CASE 
            WHEN i.Service_Name = 'Corporate Governance' THEN 200.00
            WHEN i.Service_Name = 'Incorporation and Business Formation' THEN 100.00
            WHEN i.Service_Name = 'Corporate Finance' THEN 600.00
            WHEN i.Service_Name = 'Mergers and Acquisitions (M&A)' THEN 300.00
            WHEN i.Service_Name = 'Intellectual Property Transactions' THEN 400.00
            WHEN i.Service_Name = 'Corporate Restructuring and Reorganization' THEN 500.00
            ELSE 0.00 -- Default cost if service name is not recognized
        END,
        ISNULL(i.INCOME, 0.9 * i.Cost), -- Set INCOME to 90% of Cost if not provided
        CASE 
            WHEN i.Service_Name = 'Corporate Governance' THEN 'Document C'
            WHEN i.Service_Name = 'Incorporation and Business Formation' THEN 'Document A'
            WHEN i.Service_Name = 'Corporate Finance' THEN 'Document B'
            WHEN i.Service_Name = 'Mergers and Acquisitions (M&A)' THEN 'Document D'
            WHEN i.Service_Name = 'Intellectual Property Transactions' THEN 'Document E'
            WHEN i.Service_Name = 'Corporate Restructuring and Reorganization' THEN 'Document F'
            ELSE 'Unknown Document' -- Default document if service name is not recognized
        END,
        i.Service_Name,
        i.sClientEmail,
        'sv' + RIGHT('000' + CAST(@maxID + ROW_NUMBER() OVER (ORDER BY i.Start_Date) AS VARCHAR(3)), 3) -- Generate sequential Service_ID
    FROM inserted i;
END;
 