using Microsoft.Data.SqlClient;
using System;
using System.Configuration;
using System.Data;

namespace Managers
{
    public class AdminUserManager
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SmartAgriDB"].ConnectionString;

        public DataTable GetUsers(string search, string role, string status)
        {
            DataTable table = new DataTable();

            string sql = @"
                SELECT
                    u.UserID,
                    u.Username,
                    u.Email,
                    u.Role,
                    u.IsActive,

                    CASE
                        WHEN u.Role = 'Farmer'
                            THEN LTRIM(RTRIM(
                                ISNULL(f.FirstName, '') + ' ' +
                                ISNULL(f.LastName, '')))
                        WHEN u.Role = 'AgriculturalOfficer'
                            THEN LTRIM(RTRIM(
                                ISNULL(o.FirstName, '') + ' ' +
                                ISNULL(o.LastName, '')))
                        ELSE u.Username
                    END AS FullName,

                    CASE
                        WHEN u.Role = 'Farmer' THEN f.District
                        WHEN u.Role = 'AgriculturalOfficer' THEN o.District
                        ELSE NULL
                    END AS District

                FROM Users u

                LEFT JOIN Farmers f
                    ON u.UserID = f.UserID

                LEFT JOIN Officers o
                    ON u.UserID = o.UserID

                WHERE u.Role IN ('Farmer', 'AgriculturalOfficer')

                AND (
                    @Search = ''
                    OR u.Username LIKE '%' + @Search + '%'
                    OR u.Email LIKE '%' + @Search + '%'
                    OR f.FirstName LIKE '%' + @Search + '%'
                    OR f.LastName LIKE '%' + @Search + '%'
                    OR o.FirstName LIKE '%' + @Search + '%'
                    OR o.LastName LIKE '%' + @Search + '%'
                )

                AND (@Role = 'All' OR u.Role = @Role)

                AND (
                    @Status = 'All'
                    OR (@Status = 'Active' AND u.IsActive = 1)
                    OR (@Status = 'Inactive' AND u.IsActive = 0)
                )

                ORDER BY u.CreatedAt DESC;";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@Search", SqlDbType.VarChar, 100)
                    .Value = search ?? "";

                cmd.Parameters.Add("@Role", SqlDbType.VarChar, 30)
                    .Value = string.IsNullOrWhiteSpace(role) ? "All" : role;

                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 20)
                    .Value = string.IsNullOrWhiteSpace(status) ? "All" : status;

                adapter.Fill(table);
            }

            return table;
        }

        public UserCounts GetUserCounts()
        {
            UserCounts counts = new UserCounts();

            string sql = @"
                SELECT
                    COUNT(*) AS TotalUsers,
                    SUM(CASE WHEN Role = 'Farmer' THEN 1 ELSE 0 END) AS Farmers,
                    SUM(CASE WHEN Role = 'AgriculturalOfficer' THEN 1 ELSE 0 END) AS Officers,
                    SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveUsers
                FROM Users
                WHERE Role IN ('Farmer', 'AgriculturalOfficer');";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        counts.TotalUsers = Convert.ToInt32(reader["TotalUsers"]);
                        counts.Farmers = Convert.ToInt32(reader["Farmers"]);
                        counts.Officers = Convert.ToInt32(reader["Officers"]);
                        counts.ActiveUsers = Convert.ToInt32(reader["ActiveUsers"]);
                    }
                }
            }

            return counts;
        }

        public void UpdateUserStatus(int userID, bool isActive)
        {
            string sql = @"
                UPDATE Users
                SET IsActive = @IsActive
                WHERE UserID = @UserID
                AND Role IN ('Farmer', 'AgriculturalOfficer');";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                con.Open();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                    throw new Exception("User account was not found.");
            }
        }
    }

    public class UserCounts
    {
        public int TotalUsers { get; set; }
        public int Farmers { get; set; }
        public int Officers { get; set; }
        public int ActiveUsers { get; set; }
    }
}