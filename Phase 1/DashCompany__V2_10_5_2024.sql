-- DashCompany DB
-- ===============================================
-- DB Creation
-- ===============================================

CREATE DATABASE DashCompany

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