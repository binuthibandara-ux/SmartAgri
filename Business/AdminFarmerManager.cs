
using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace Managers
{
    public class AdminFarmerManager
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SmartAgriDB"].ConnectionString;

        // Get all farmers, including their registered farm and field counts.
        public DataTable GetFarmers(string search)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    f.FarmerID,
                    f.UserID,
                    f.FirstName,
                    f.LastName,
                    (f.FirstName + ' ' + f.LastName) AS FullName,
                    u.Username,
                    u.Email,
                    f.Phone,
                    f.District,
                    f.CreatedAt,
                    (SELECT COUNT(*)
                     FROM Farms fa
                     WHERE fa.FarmerID = f.FarmerID) AS FarmCount,
                    (SELECT COUNT(*)
                     FROM Fields fi
                     INNER JOIN Farms fa ON fi.FarmID = fa.FarmID
                     WHERE fa.FarmerID = f.FarmerID) AS FieldCount
                FROM Farmers f
                INNER JOIN Users u ON f.UserID = u.UserID
                WHERE u.Role = 'Farmer'
                  AND (
                    @Search = ''
                    OR f.FirstName LIKE '%' + @Search + '%'
                    OR f.LastName LIKE '%' + @Search + '%'
                    OR u.Username LIKE '%' + @Search + '%'
                    OR u.Email LIKE '%' + @Search + '%'
                    OR f.Phone LIKE '%' + @Search + '%'
                    OR f.District LIKE '%' + @Search + '%'
                  )
                ORDER BY f.CreatedAt DESC;";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100)
                    .Value = (search ?? "").Trim();

                adapter.Fill(dt);
            }

            return dt;
        }

        // Total registered farmers.
        public int GetTotalFarmers()
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM Farmers f INNER JOIN Users u " +
                "ON f.UserID = u.UserID WHERE u.Role = 'Farmer'");
        }

        // Total registered farms.
        public int GetTotalFarms()
        {
            return ExecuteCount("SELECT COUNT(*) FROM Farms");
        }

        // Total registered fields.
        public int GetTotalFields()
        {
            return ExecuteCount("SELECT COUNT(*) FROM Fields");
        }

        // Number of districts containing registered farmers.
        public int GetTotalDistricts()
        {
            return ExecuteCount(
                @"SELECT COUNT(DISTINCT District)
                  FROM Farmers
                  WHERE District IS NOT NULL
                  AND LTRIM(RTRIM(District)) <> ''");
        }

        private int ExecuteCount(string query)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Get one farmer's complete profile.
        public DataTable GetFarmerProfile(int farmerID)
        {
            DataTable dt = new DataTable();

            string query = @"
    SELECT
        f.FarmerID,
        f.UserID,
        f.FirstName,
        f.LastName,
        f.Phone,
        f.District,
        f.CreatedAt,
        u.Username,
        u.Email,
        u.CreatedAt AS AccountCreatedAt
    FROM Farmers f
    INNER JOIN Users u ON f.UserID = u.UserID
    WHERE f.FarmerID = @FarmerID";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@FarmerID", SqlDbType.Int).Value = farmerID;
                adapter.Fill(dt);
            }

            return dt;
        }

        // Get all farms belonging to one farmer.
        public DataTable GetFarmerFarms(int farmerID)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    fa.FarmID,
                    fa.FarmName,
                    fa.Location,
                    fa.District,
                    fa.TotalArea,
                    fa.AreaUnit,
                    fa.CreatedAt,
                    COUNT(fi.FieldID) AS FieldCount
                FROM Farms fa
                LEFT JOIN Fields fi ON fa.FarmID = fi.FarmID
                WHERE fa.FarmerID = @FarmerID
                GROUP BY
                    fa.FarmID, fa.FarmName, fa.Location,
                    fa.District, fa.TotalArea, fa.AreaUnit,
                    fa.CreatedAt
                ORDER BY fa.CreatedAt DESC;";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@FarmerID", SqlDbType.Int).Value = farmerID;
                adapter.Fill(dt);
            }

            return dt;
        }

        // Get fields belonging to a farmer's farms.
        public DataTable GetFarmerFields(int farmerID)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    fi.FieldID,
                    fi.FieldName,
                    fi.Area,
                    fi.SoilType,
                    fi.Latitude,
                    fi.Longitude,
                    fa.FarmName
                FROM Fields fi
                INNER JOIN Farms fa ON fi.FarmID = fa.FarmID
                WHERE fa.FarmerID = @FarmerID
                ORDER BY fa.FarmName, fi.FieldName;";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@FarmerID", SqlDbType.Int).Value = farmerID;
                adapter.Fill(dt);
            }

            return dt;
        }
    }
}

