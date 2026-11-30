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
        private string connection = "Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=SmartAgriDB; Integrated Security=true; TrustServerCertificate=True";


        public int exeQuery(string sql, SqlParameter[] param = null)
        {
            using (SqlConnection con = new SqlConnection(connection))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (param != null)
                {
                    cmd.Parameters.AddRange(param);
                }

                con.Open();

                return cmd.ExecuteNonQuery();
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
        public object exeScalar(string sql, SqlParameter[] param=null)
        {
            using (SqlConnection con = new SqlConnection(connection))
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (param != null) {
                        cmd.Parameters.AddRange(param);
                    }
                    con.Open();
                    return cmd.ExecuteScalar();
                }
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

        public DataTable GetTable(
            string query,
            SqlParameter[] param = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connection))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (param != null)
                {
                    cmd.Parameters.AddRange(param);
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

    }
}

