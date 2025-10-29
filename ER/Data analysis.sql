-- Client Analysis

-- Client Demographics Analysis
SELECT 
    CAST(Commercial_Office_Name AS VARCHAR) AS Commercial_Office_Name,
    CAST(COUNT(*) AS INT) AS TotalClients
FROM Client_Company
GROUP BY Commercial_Office_Name
ORDER BY TotalClients DESC;

-- Top Revenue Generating Clients
SELECT 
    CAST(cName AS VARCHAR) AS cName,
    CAST(SUM(Amount) AS INT) AS TotalRevenue
FROM Bill b
JOIN Client_Company c ON b.bClientEmail = c.cEmail
GROUP BY cName
ORDER BY TotalRevenue DESC;

-- Service Analysis
-- Top Performing Services
SELECT 
    CAST(Service_Name AS VARCHAR) AS Service_Name,
    CAST(SUM(INCOME) AS INT) AS TotalIncome
FROM Service
GROUP BY Service_Name
ORDER BY TotalIncome DESC;

-- Distribution of Service Requests
SELECT 
    CAST(cName AS VARCHAR) AS cName,
    CAST(COUNT(*) AS INT) AS NumberOfRequests
FROM Service s
JOIN Client_Company c ON s.sClientEmail = c.cEmail
GROUP BY cName
ORDER BY NumberOfRequests DESC;

-- Monthly Service Request Trends Over Time
SELECT 
    CAST(MONTH(Start_Date) AS VARCHAR) AS Month,
    CAST(COUNT(*) AS INT) AS TotalRequests
FROM Service
WHERE YEAR(Start_Date) = 2024
GROUP BY MONTH(Start_Date)
ORDER BY Month;

-- Counting Total Requests per Service
SELECT
    CAST(Service_Name AS VARCHAR) AS Service_Name,
    CAST(COUNT(*) AS INT) AS TotalRequests
FROM Service
GROUP BY Service_Name;

-- Calculating Total Service Days per Service
SELECT
    CAST(Service_Name AS VARCHAR) AS Service_Name,
    CAST(SUM(DATEDIFF(day, Start_Date, End_Date)) AS INT) AS TotalServiceDays
FROM Service
GROUP BY Service_Name;

-- Service Income Contribution
SELECT 
    CAST(Service_Name AS VARCHAR) AS Service_Name,
    CAST(SUM(INCOME) AS INT) AS TotalIncome
FROM Service
GROUP BY Service_Name
ORDER BY TotalIncome DESC;

-- Service Duration Analysis
SELECT DISTINCT
    CAST(Service_Name AS VARCHAR) AS Service_Name,
    CAST(SUM(DATEDIFF(day, Start_Date, End_Date)) AS INT) AS Total_DurationDays
FROM Service
GROUP BY Service_Name
ORDER BY Total_DurationDays DESC;

-- Employee Analysis
-- Salary of Employees
SELECT 
    CAST(e.Fname + ' ' + e.Lname AS VARCHAR) AS LawyerName,
    CAST(Salary AS INT) AS Salary
FROM [Lawyer] l
INNER JOIN [dbo].[Employee] e ON l.lCompanyId = e.CompanyId 
ORDER BY Salary DESC;

-- Lawyer Analysis
-- Top Performing Lawyers
SELECT TOP 10
    CAST(e.Fname + ' ' + e.Lname AS VARCHAR) AS LawyerName,
    CAST(COUNT(*) AS INT) AS TotalTasks
FROM SubTask s
INNER JOIN WORKS_ON w ON s.subTask_Id = w.wTask_Id
INNER JOIN Employee e ON w.wCompanyId = e.CompanyId
GROUP BY e.Fname, e.Lname
ORDER BY TotalTasks DESC;

-- Finance Analysis
-- Monthly Revenue Trend
SELECT 
    CAST(MONTH([Date]) AS VARCHAR) AS Month,
    CAST(SUM(Amount) AS INT) AS TotalRevenue
FROM Bill
WHERE [status] = 'approved' AND YEAR([Date]) = 2024
GROUP BY MONTH([Date])
ORDER BY Month;

-- Average Transaction Amount per Client
SELECT 
    CAST(cName AS VARCHAR) AS cName,
    CAST(AVG(Amount) AS INT) AS AverageTransactionAmount
FROM Bill b
JOIN Client_Company c ON b.bClientEmail = c.cEmail
GROUP BY cName
ORDER BY AverageTransactionAmount DESC;

-- Bill Approval Rate
SELECT 
    CAST(MONTH([Date]) AS VARCHAR) AS Month,
    CAST(COUNT(*) AS INT) AS TotalBills
FROM Bill
WHERE YEAR([Date]) = 2024
GROUP BY MONTH([Date])
ORDER BY Month;

-- Bill Status Analysis
SELECT 
    CAST([status] AS VARCHAR) AS [status],
    CAST(COUNT(*) AS INT) AS TotalBills
FROM Bill
GROUP BY [status]
ORDER BY TotalBills DESC;

