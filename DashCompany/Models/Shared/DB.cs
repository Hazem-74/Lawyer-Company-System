using System.Data.SqlClient;
using System.Data;
using System.Numerics;
using System.Collections.Specialized;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DashCompany.Models.Shared
{
    public class DB
    {
        public SqlConnection con { get; set; }
        public DB()
        {
            string conStr = "Data Source=desktop-rhbpk2l;Initial Catalog=Test9;Integrated Security=True";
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

        public DataTable retrievePendingBills()
        {
            DataTable dt = new DataTable();
            string query = "SELECT\r\n    B.Bill_Id,\r\n    S.subTaskName AS Subtask,\r\n    C.cName AS ClientName,\r\n    B.Amount,\r\n    B.Payment_Location,\r\n    B.Payment_Gateway,\r\n    P.pCompanyId AS LawyerId,\r\n    B.[Date]\r\n   FROM\r\n    Bill AS B\r\nINNER JOIN\r\n    SubTask AS S ON S.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n    Client_Company AS C ON C.cEmail = B.bClientEmail\r\nINNER JOIN\r\n    PAYS AS P ON P.pBill_Id = B.Bill_Id\r\nWHERE\r\n    B.[Status] = 'pending'";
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
            string query = "SELECT\r\n    B.Bill_Id,\r\n    S.subTaskName AS Subtask,\r\n    C.cName AS ClientName,\r\n    B.Amount,\r\n    B.Payment_Location,\r\n    B.Payment_Gateway,\r\n\t(E.Fname +' '+ E.Lname)as [Lawyer Name],\r\n    B.[Date],\r\nB.[Status]\r\nFROM\r\n    Bill AS B\r\nINNER JOIN\r\n    SubTask AS S ON S.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n    Client_Company AS C ON C.cEmail = B.bClientEmail\r\nINNER JOIN\r\n    SubTask AS st ON st.sBill_Id = B.Bill_Id\r\nINNER JOIN\r\n\tWORKS_ON as W on w.wTask_Id = st.subTask_Id\r\nINNER JOIN\r\n\tEmployee as E on E.CompanyId = W.wCompanyId\r\nWHERE\r\n    B.[Status] NOT LIKE 'pending' ORDER BY\r\n\tB.[Date] desc";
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
