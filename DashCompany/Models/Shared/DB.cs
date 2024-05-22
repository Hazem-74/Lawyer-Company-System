using System.Data.SqlClient;
using System.Data;
using System.Numerics;
using System.Collections.Specialized;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Generic;

namespace DashCompany.Models.Shared
{
    public class DB
    {
        public SqlConnection con { get; set; }
        public DB()
        {
            string conStr = "Data Source=LAPTOP-T1233ON9\\MSSQLSERVER01;Initial Catalog=Test9;Integrated Security=True";


            con = new SqlConnection(conStr);
        }

        // Getter for Company Id (Login page)
        public string getCmpId(string email)
        {
            string id = null;
            string Q = "SELECT Employee.CompanyId FROM [User], Employee " +
                "WHERE [User].Email = Employee.eEmail AND Email = @email";


            SqlCommand cmd = new SqlCommand(Q, con);

            cmd.Parameters.AddWithValue("@email", email);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    id = result.ToString();
                }
            }
            catch (SqlException ex) { }

            finally
            {
                con.Close();
            }
            return id;
        }
        // Getter for FirstName (Login page)
        public string getFName(string email)
        {
            string firstName = null;
            string Q = "SELECT Employee.Fname FROM [User], Employee " +
                "WHERE [User].Email = Employee.eEmail AND Email = @email";


            SqlCommand cmd = new SqlCommand(Q, con);

            cmd.Parameters.AddWithValue("@email", email);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    firstName = result.ToString();
                }
            }
            catch (SqlException ex) { }

            finally
            {
                con.Close();
            }
            return firstName;
        }
        // Getter for LastName (Login page)
        public string getLName(string email)
        {
            string lastName = null;
            string Q = "SELECT Employee.Lname FROM [User], Employee " +
                "WHERE [User].Email = Employee.eEmail AND Email = @email";


            SqlCommand cmd = new SqlCommand(Q, con);

            cmd.Parameters.AddWithValue("@email", email);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    lastName = result.ToString();
                }
            }
            catch (SqlException ex) { }

            finally
            {
                con.Close();
            }
            return lastName;
        }
        // Getter for Password (Login page)
        public string getRefrencedPass(string email)
        {
            string password = null;
            string Q = "SELECT Employee.password FROM [User], Employee " +
                "WHERE [User].Email = Employee.eEmail AND Email = @email";

            SqlCommand cmd = new SqlCommand(Q, con);

            cmd.Parameters.AddWithValue("@email", email);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    password = result.ToString();
                }
            }
            catch (SqlException ex) { }

            finally
            {
                con.Close();
            }
            return password;
        }
        public string getRefrencedId(string email)
        {
            string id = null;
            string Q = "SELECT Employee.CompanyId FROM [User], Employee " +
                "WHERE [User].Email = Employee.eEmail AND Email = @email";

            SqlCommand cmd = new SqlCommand(Q, con);

            cmd.Parameters.AddWithValue("@email", email);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    id = result.ToString();
                }
            }
            catch (SqlException ex) { }

            finally
            {
                con.Close();
            }
            return id;
        }

        public void changePassword(string email, string newPass)
        {
            string Q = "UPDATE Employee SET password = @newPass WHERE eEmail = @email; ";

            SqlCommand cmd = new SqlCommand(Q, con);

            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@newPass", newPass);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) { }

            finally
            {
                con.Close();
            }
        }
        public void deleteRecord(string email)
        {
            string query = @"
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
    ";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Email", "%" + email + "%");

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Log or handle the exception as needed
            }
            finally
            {
                con.Close();
            }
        }

        public DataTable getEmployeeData()
        {
            DataTable table = new DataTable();
            string Q = "SELECT Employee.EmploymentDate, Employee.Salary, CONCAT(Employee.Fname, ' ', Employee.Lname) AS FullName, Employee.National_Id, [User].PhoneNumber, [User].Email, CompanyId\r\nFROM [User]\r\nJOIN Employee ON [User].Email = Employee.eEmail\r\nORDER BY Employee.Fname ASC, Employee.Lname ASC;";
            try
            {
                con.Open();
                SqlCommand Mang_Main_info_cmd = new SqlCommand(Q, con);
                table.Load(Mang_Main_info_cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }

            return table;
        }

        public void createNewEmployee(cmpUser user)
        {
            string Q1 = "INSERT INTO [dbo].[User] ([Address], PhoneNumber, Email) " +
                        "VALUES (@address, @phone, @email)";

            string Q2 = "INSERT INTO Employee (ExperienceYears, EmploymentDate, Salary, National_Id, Fname, Lname, password, CompanyId, eEmail) " +
                        "VALUES (@experience, @date, @salary, @nId, @fname, @lname, @password, @cId, @eEmail)";

            try
            {
                con.Open();

                SqlCommand cmd1 = new SqlCommand(Q1, con);
                cmd1.Parameters.AddWithValue("@address", user.address);
                cmd1.Parameters.AddWithValue("@phone", user.phoneNumber);
                cmd1.Parameters.AddWithValue("@email", user.email);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand(Q2, con);
                cmd2.Parameters.AddWithValue("@experience", user.experienceYear);
                cmd2.Parameters.AddWithValue("@date", user.employmentDate);
                cmd2.Parameters.AddWithValue("@salary", user.salary);
                cmd2.Parameters.AddWithValue("@nId", user.nationalId);
                cmd2.Parameters.AddWithValue("@fname", user.firstName);
                cmd2.Parameters.AddWithValue("@lname", user.lastName);
                cmd2.Parameters.AddWithValue("@password", user.password);
                cmd2.Parameters.AddWithValue("@cId", user.companyId);
                cmd2.Parameters.AddWithValue("@eEmail", user.email);
                cmd2.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Handle or log the exception
            }
            finally
            {
                con.Close();
            }
        }

        public void makeAdmin(cmpUser user)
        {
            string query = @"
    BEGIN TRANSACTION;

    UPDATE [User]
    SET Email = CONCAT('$-', Email)
    WHERE Email = @email;

    UPDATE Employee
    SET CompanyId = CONCAT('Ad', SUBSTRING(CompanyId, 3, LEN(CompanyId)))
    WHERE CompanyId = @cId;

    COMMIT TRANSACTION;
";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@email", user.email);
            cmd.Parameters.AddWithValue("@cId", user.companyId);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Handle the exception
            }
            finally
            {
                con.Close();
            }

        }

        public void UpdatePhone(string userEmail, string newPhoneNumber)
        {
            string query = "UPDATE [User] SET PhoneNumber = @newPhoneNumber WHERE Email = @userEmail";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@newPhoneNumber", newPhoneNumber);
            cmd.Parameters.AddWithValue("@userEmail", userEmail);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Handle or log the exception
            }
            finally
            {
                con.Close();
            }
        }

        public void UpdateAddress(string userEmail, string newAddress)
        {
            string query = "UPDATE [User] SET Address = @newAddress WHERE Email = @userEmail";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@newAddress", newAddress);
            cmd.Parameters.AddWithValue("@userEmail", userEmail);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Handle or log the exception
            }
            finally
            {
                con.Close();
            }
        }

        public void UpdateSalary(string userEmail, decimal newSalary)
        {
            string query = "UPDATE Employee SET Salary = @newSalary WHERE eEmail = @userEmail";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@newSalary", newSalary);
            cmd.Parameters.AddWithValue("@userEmail", userEmail);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Handle or log the exception
            }
            finally
            {
                con.Close();
            }
        }

        public void UpdateEmail(string userEmail, string newEmail)
        {
            string query = "UPDATE [User] SET Email = @newEmail WHERE Email = @userEmail";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@newEmail", newEmail);
            cmd.Parameters.AddWithValue("@userEmail", userEmail);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Handle or log the exception
            }
            finally
            {
                con.Close();
            }
        }

        public void MakeAdminByEmail(string email)
        {
            string query = "BEGIN TRANSACTION;\r\n" +
                           "UPDATE [User]\r\n" +
                           "SET Email = CONCAT('$-', Email)\r\n" +
                           "WHERE Email = @email;\r\n" +
                           "COMMIT TRANSACTION;\r\n\r\n" +
                           "BEGIN TRANSACTION;\r\n" +
                           "UPDATE Employee\r\n" +
                           "SET CompanyId = CONCAT('Ad', SUBSTRING(CompanyId, 3, LEN(CompanyId)))\r\n" +
                           "WHERE CompanyId = (SELECT CompanyId FROM Employee WHERE eEmail = @email);\r\n" +
                           "COMMIT TRANSACTION;";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@email", email);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Handle or log the exception
            }
            finally
            {
                con.Close();
            }
        }
        public void notAdminByEmail(string email)
        {
            string query = @"
        BEGIN TRANSACTION;

        UPDATE [User]
        SET Email = SUBSTRING(Email, 3, LEN(Email))
        WHERE Email = @email;

        UPDATE Employee
        SET CompanyId = SUBSTRING(CompanyId, 3, LEN(CompanyId))
        WHERE eEmail = @email;

        COMMIT TRANSACTION;
    ";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@email", email);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Handle or log the exception
            }
            finally
            {
                con.Close();
            }
        }

        //Insert data in bill
        public int getLastBillAdded()
        {
            int latestBillId = 0;
            string query = "SELECT MAX(Bill_Id) AS Latest_Bill_Id FROM Bill";

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                latestBillId = Convert.ToInt32(cmd.ExecuteScalar()); 
            }
            catch (SqlException ex)
            {
             
            }
            finally
            {
                con.Close();
            }
            return latestBillId;
        }

        public void UpdateBillstatus(string subtaskName)
        {
            int val = getLastBillAdded();
            string query = "UPDATE SubTask SET sBill_Id = " + val + " WHERE subTaskName = '" + subtaskName + "'";

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }
        }

        public void InsertBill(int amount, string paymentLoc, string PayGate, string lawId, string subTaskName)
        {
            DataTable dt = new DataTable();

            string query = "insert INTO Bill (amount, [date], [Payment_Location],[Payment_Gateway],[bClientEmail], [bServiceId], status) values\r\n(@amount,@date,@PaymentLocation,@PaymentGateway,@ClientEm,@servId, @status)";
            string query2 = "select distinct s.Service_ID, c.[cEmail] from SubTask as ST join WORKS_ON as w on ST.subTask_Id = w.wTask_Id  join Service as s on s.Service_ID = st.tServiceId join Client_Company as c on c.cEmail = s.sClientEmail where ST.subTaskName ='" + subTaskName + "' and W.wCompanyId ='" + lawId + "'";
            
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                DateTime currentDate = DateTime.Today;
                string formattedDate = currentDate.ToString("yyyy-MM-dd");

                SqlCommand cmd2 = new SqlCommand(query2, con);

                dt.Load(cmd2.ExecuteReader());

                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@PaymentLocation", paymentLoc);
                cmd.Parameters.AddWithValue("@PaymentGateway", PayGate);
                cmd.Parameters.AddWithValue("@date", formattedDate);
                cmd.Parameters.AddWithValue("@status", "pending");
                cmd.Parameters.AddWithValue("@ClientEm", dt.Rows[0][1]);
                cmd.Parameters.AddWithValue("@servId", dt.Rows[0][0]);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                
            }
            finally
            {
                con.Close();
            }
            
        }

        public DataTable retrieveServices(string lawId)
        {
            DataTable dt = new DataTable();

            string query = "select distinct s.Service_Name from Service as s join SubTask as st on st.tServiceId=s.Service_ID \r\njoin WORKS_ON as w on w.wTask_Id=st.subTask_Id where w.wCompanyId='" + lawId + "'";


            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                //cmd.Parameters.AddWithValue("@lawId", lawId);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public DataTable retrieveSubtasks(string serviceName, string lawId)
        {
            DataTable dt = new DataTable();

            string query = "select ST.subTaskName from SubTask as ST join WORKS_ON as w on ST.subTask_Id = w.wTask_Id join Service as s on s.Service_ID = st.tServiceId join bill as b on b.Bill_Id=st.sBill_Id where s.Service_Name ='" + serviceName + "'and W.wCompanyId ='" + lawId+"'";

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
            }
            finally
            {
                con.Close();
            }

            return dt;
        }

        public DataTable retrieveStatuses(string serviceName, string lawId)
        {
            DataTable dt = new DataTable();

            string query = "select b.[status] from SubTask as ST join WORKS_ON as w on ST.subTask_Id = w.wTask_Id join Service as s on s.Service_ID = st.tServiceId join bill as b on b.Bill_Id=st.sBill_Id where s.Service_Name ='" + serviceName + "'and W.wCompanyId ='" + lawId + "'";

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                //cmd.Parameters.AddWithValue("@lawId", lawId);
                //cmd.Parameters.AddWithValue("@servName", serviceName);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public string getBillStatus(string name, string lawId)
        {
            DataTable dt = new DataTable();

            
            try
            {
                con.Open();
                string query2 = "select distinct c.[cEmail] from SubTask as ST join WORKS_ON as w on ST.subTask_Id = w.wTask_Id  join Service as s on s.Service_ID = st.tServiceId join Client_Company as c on c.cEmail = s.sClientEmail where ST.subTaskName ='" + name + "' and W.wCompanyId ='" + lawId + "'";
                SqlCommand cmd2 = new SqlCommand(query2, con);

                dt.Load(cmd2.ExecuteReader());
                string clientEm = (string)dt.Rows[0][0];
                string query = "select b.status from Bill b, SubTask s where s.sBill_Id = b.Bill_Id and s.subTaskName ='" + name + "' and b.bClientEmail='" + clientEm + "'";

            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }
            return (string)dt.Rows[0][0];
        }

        public DataTable retriveBills(string lawId)
        {
            DataTable dt = new DataTable();

            try
            {
                con.Open();
                string query = "select[Amount],[Date],[Payment_Location],[Payment_Gateway],[bClientEmail], b.[status] from Lawyer L, Bill B, SubTask S, WORKS_ON W where L.lCompanyId = W.wCompanyId and W.wTask_Id = S.subTask_Id and S.sBill_Id = B.Bill_Id and lCompanyId = '" + lawId + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
            }
            finally
            {
                con.Close();
            }
            return dt;
        }
        public DataTable SearchBills(string searchTerm)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT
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
                        E.Fname + ' ' + E.Lname LIKE @searchTerm";

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
                // Handle exception
            }
            finally
            {
                con.Close();
            }

            return dt;
        }

        public DataTable AccSearchDates(string searchTerm)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT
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
        OR B.Payment_Location LIKE @searchTerm OR
		B.[Date] LIKE cast (@DATE as date) OR
        CAST(B.Amount AS varchar) LIKE @searchTerm;";

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                cmd.Parameters.AddWithValue("@DATE", searchTerm);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
                // Handle exception
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public DataTable AccSearchBills(string searchTerm)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT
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
        OR B.Payment_Location LIKE @searchTerm;";
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
                // Handle exception
            }
            finally
            {
                con.Close();
            }
            return dt;
        }


        public DataTable retrievePendingBills()
        {
            DataTable dt = new DataTable();
            string query = "SELECT distinct\r\n    B.Bill_Id,\r\n    S.subTaskName AS Subtask,\r\n    C.cName AS ClientName,\r\n    B.Amount,\r\n    B.Payment_Location,\r\n    B.Payment_Gateway,\r\n\t(E.Fname +' '+ E.Lname)as [Lawyer Name],\r\n    B.[Date]\r\nFROM\r\n    Bill AS B\r\nINNER JOIN\r\n    SubTask AS S ON S.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n    Client_Company AS C ON C.cEmail = B.bClientEmail\r\nINNER JOIN\r\n    SubTask AS st ON st.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n\tWORKS_ON as W on w.wTask_Id = st.subTask_Id\r\nINNER JOIN\r\n\tEmployee as E on E.CompanyId = W.wCompanyId\r\nWHERE\r\n    B.[Status]  LIKE 'pending'";
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public DataTable retrieveAccPendingBills()
        {
            DataTable dt = new DataTable();
            string query = "SELECT\r\n    B.Bill_Id,\r\n    C.cName AS ClientName,\r\n    B.Amount,\r\n    B.Payment_Location,\r\n    B.Payment_Gateway,\r\n    B.[Date]\r\nFROM\r\n    Bill AS B\r\nINNER JOIN\r\n    SubTask AS S ON S.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n    Client_Company AS C ON C.cEmail = B.bClientEmail\r\nWHERE\r\n    B.[Status]  LIKE 'pending'\r\nORDER BY\r\n\tB.[Date] desc;";
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
            }
            finally
            {
                con.Close();
            }
            return dt;
        }


        public DataTable retrieveBillsHistory()
        {
            DataTable dt = new DataTable();
            string query = "SELECT distinct \r\n    B.Bill_Id,\r\n    S.subTaskName AS Subtask,\r\n    C.cName AS ClientName,\r\n    B.Amount,\r\n    B.Payment_Location,\r\n    B.Payment_Gateway,\r\n\t(E.Fname +' '+ E.Lname)as [Lawyer Name],\r\n    B.[Date],\r\nB.[Status]\r\nFROM\r\n    Bill AS B\r\nINNER JOIN\r\n    SubTask AS S ON S.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n    Client_Company AS C ON C.cEmail = B.bClientEmail\r\nINNER JOIN\r\n    SubTask AS st ON st.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n\tWORKS_ON as W on w.wTask_Id = st.subTask_Id\r\nINNER JOIN\r\n\tEmployee as E on E.CompanyId = W.wCompanyId\r\nWHERE\r\n    B.[Status] NOT LIKE 'pending' ORDER BY\r\n\tB.[Date] desc";
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public DataTable retrieveAccBillsHistory()
        {
            DataTable dt = new DataTable();
            string query = "SELECT\r\n    B.Bill_Id,\r\n    C.cName AS ClientName,\r\n    B.Amount,\r\n    B.Payment_Location,\r\n    B.Payment_Gateway,\r\n    B.[Date]\r\nFROM\r\n    Bill AS B\r\nINNER JOIN\r\n    SubTask AS S ON S.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n    Client_Company AS C ON C.cEmail = B.bClientEmail\r\nWHERE\r\n    B.[Status]  NOT LIKE 'pending'\r\nORDER BY\r\n\tB.[Date] desc;";
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {
            }
            finally
            {
                con.Close();
            }
            return dt;
        }


        public DataTable Mang_Main_Table()
        {
            DataTable Mang_Main_dt = new DataTable();
            string Mang_Main_Q = "SELECT\r\n\tEmployee.Fname + ' ' + Employee.Lname As Lawyer ,\r\n    [SERVICE].[Service_Name], \r\n    Client_Company.cName AS [Company Name], \r\n\t[SERVICE].Cost AS Profit,\r\n\tDATEDIFF(day,Start_Date,End_Date) as [Days Taken],\r\n    [SERVICE].[Start_Date] AS [Start Date], \r\n    [SERVICE].End_Date AS [End Date]\r\nFROM \r\n    [SERVICE] \r\nJOIN \r\n    Client_Company ON [SERVICE].sClientEmail = Client_Company.cEmail\r\nJOIN \r\n    SubTask ON [SERVICE].Service_Id = SubTask.tServiceId\r\nJOIN \r\n\tWorks_on ON SubTask.subTask_Id = Works_on.wTask_Id\r\nJOIN \r\n    Employee ON Works_on.wCompanyId = Employee.CompanyId\r\n\r\nORDER BY \r\n    Employee.Fname , Employee.Lname;\r\n";
            try
            {
                con.Open();
                SqlCommand Mang_Main_cmd = new SqlCommand(Mang_Main_Q, con);
                Mang_Main_dt.Load(Mang_Main_cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }

            return Mang_Main_dt;
        }

        public DataTable Mang_Main_Table_info()
        {
            DataTable Mang_Main_info_dt = new DataTable();
            string Mang_Main_info_Q = "select Employee.Fname + ' ' + Employee.Lname ,lCompanyId, ExperienceYears , EmploymentDate ,\r\nSalary,eEmail,Degree_Enrollment,Legal_Concentration,ManagerId,National_Id\r\nfrom [User]\r\njoin \r\nEmployee on Email=eEmail\r\njoin\r\nLawyer on CompanyId=Lawyer.lCompanyId\r\nwhere ManagerId is not null\r\norder by Fname,Lname asc;\r\n";
            try
            {
                con.Open();
                SqlCommand Mang_Main_info_cmd = new SqlCommand(Mang_Main_info_Q, con);
                Mang_Main_info_dt.Load(Mang_Main_info_cmd.ExecuteReader());
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }

            return Mang_Main_info_dt;
        }

        public void InsertInCC(string Address, string PhoneNumber, string Company_Name, string Company_Email, string Commercial_Office_Name, string Company_Type,
           float Foreign_Contribution_Percent, string Company_Status_Directors, string Board_Status,
           int Commercial_Record_History/*, string Service*/)
        {
            con.Open();
            string Q1 = "insert into [User]\r\n([Address],PhoneNumber,Email) Values(@Address,@PhoneNumber,@Email);";
            SqlCommand InsertInCC_cmd1 = new SqlCommand(Q1, con);
            InsertInCC_cmd1.Parameters.AddWithValue("@Address", Address);
            InsertInCC_cmd1.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            InsertInCC_cmd1.Parameters.AddWithValue("@Email", Company_Email);


            string Q2 = "insert into Client_Company\r\n(cName ,cEmail,Commercial_Office_Name ,Type ,Foreign_Contribution_percent ,Company_Status ,Directors_Board_Status ,Commercial_Record_History)\r\nValues (@cName,@cEmail,@Commercial_Office_Name,@Type,@Foreign_Contribution_percent,@Company_Status,@Directors_Board_Status,@Commercial_Record_History);\r\n";

            SqlCommand InsertInCC_cmd2 = new SqlCommand(Q2, con);
            InsertInCC_cmd2.Parameters.AddWithValue("@cName", Company_Name);
            InsertInCC_cmd2.Parameters.AddWithValue("@cEmail", Company_Email);
            InsertInCC_cmd2.Parameters.AddWithValue("@Commercial_Office_Name", Commercial_Office_Name);
            InsertInCC_cmd2.Parameters.AddWithValue("@Type", Company_Type);
            InsertInCC_cmd2.Parameters.AddWithValue("@Foreign_Contribution_percent", Foreign_Contribution_Percent);
            InsertInCC_cmd2.Parameters.AddWithValue("@Company_Status", Company_Status_Directors);
            InsertInCC_cmd2.Parameters.AddWithValue("@Directors_Board_Status", Board_Status);
            InsertInCC_cmd2.Parameters.AddWithValue("@Commercial_Record_History", Commercial_Record_History);

            try
            {

                InsertInCC_cmd1.ExecuteNonQuery();
                InsertInCC_cmd2.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }

        }

        public void acceptBill(int billId)
        {
            string query = "UPDATE Bill\r\nSET [status] = 'approved'\r\nWHERE Bill_Id =" + billId;
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }

        }

        public void rejectBill(int billId)
        {
            string query = "UPDATE Bill\r\nSET [status] = 'declined'\r\nWHERE Bill_Id =" + billId;
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                con.Close();
            }

        }

    }
}
