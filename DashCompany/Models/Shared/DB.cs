using System.Data.SqlClient;
using System.Data;
using System.Numerics;

namespace DashCompany.Models.Shared
{
    public class DB
    {
        public SqlConnection con { get; set; }
        public DB()
        {
            string conStr = "Data Source=LAPTOP-T1233ON9\\MSSQLSERVER01;Initial Catalog=Test8;Integrated Security=True";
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
    }
}
