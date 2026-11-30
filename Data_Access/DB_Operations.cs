using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DataAccess
{
    public class DB_Operation
    {
        private string connection = "Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=SmartAgriDB; Integrated Security=true";

        public int exeQuery(string sql)
        {
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connection);
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }
        public DataSet exeSelectQuery(String sql)
        {
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connection);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)

            {
                throw new Exception("Error: " + ex.Message);
            }

            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }
        public object exeScalar(string sql)
        {
            using (SqlConnection con = new SqlConnection(connection))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
       
public object? exeScalar(string sql, SqlParameter[] param)
        {
            using (SqlConnection con = new SqlConnection(connection))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(param);
                con.Open();

                return cmd.ExecuteScalar();
            }
        }


        public DataSet ExeSearch(string query)
        {
            SqlConnection con = new SqlConnection(connection);
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataTable GetTable(string query, SqlParameter[] param)
        {
            SqlConnection con = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddRange(param);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);
            return dt;
        }
    }
}

