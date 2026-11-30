
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace Managers
{
    public class CropManager
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SmartAgriDB"].ConnectionString;

        // GET ALL CROPS / SEARCH CROPS
        public DataTable GetCrops(string search)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT CropID, CropName, ScientificName,
                           CropCategory, GrowingPeriodDays, Description
                    FROM Crops
                    WHERE
                        (@Search = ''
                        OR CropName LIKE @Pattern
                        OR ScientificName LIKE @Pattern
                        OR CropCategory LIKE @Pattern)
                    ORDER BY CropName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.VarChar, 200)
                        .Value = search ?? "";

                    cmd.Parameters.Add("@Pattern", SqlDbType.VarChar, 202)
                        .Value = "%" + (search ?? "") + "%";

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // GET ONE CROP
        public DataTable GetCropByID(int cropID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT CropID, CropName, ScientificName,
                           CropCategory, GrowingPeriodDays, Description
                    FROM Crops
                    WHERE CropID = @CropID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@CropID", SqlDbType.Int).Value = cropID;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // ADD CROP
        public bool AddCrop(
            string cropName,
            string scientificName,
            string category,
            int growingPeriod,
            string description)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Crops
                    (CropName, ScientificName, CropCategory,
                     GrowingPeriodDays, Description)
                    VALUES
                    (@CropName, @ScientificName, @Category,
                     @GrowingPeriod, @Description)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddCropParameters(
                        cmd, cropName, scientificName,
                        category, growingPeriod, description);

                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // UPDATE CROP
        public bool UpdateCrop(
            int cropID,
            string cropName,
            string scientificName,
            string category,
            int growingPeriod,
            string description)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE Crops
                    SET CropName = @CropName,
                        ScientificName = @ScientificName,
                        CropCategory = @Category,
                        GrowingPeriodDays = @GrowingPeriod,
                        Description = @Description
                    WHERE CropID = @CropID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddCropParameters(
                        cmd, cropName, scientificName,
                        category, growingPeriod, description);

                    cmd.Parameters.Add("@CropID", SqlDbType.Int).Value = cropID;

                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // DELETE CROP
        public bool DeleteCrop(int cropID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Crops WHERE CropID = @CropID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@CropID", SqlDbType.Int).Value = cropID;

                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // TOTAL CROPS
        public int GetTotalCrops()
        {
            return ExecuteCount("SELECT COUNT(*) FROM Crops");
        }

        // TOTAL CROP CATEGORIES
        public int GetTotalCategories()
        {
            return ExecuteCount(
                "SELECT COUNT(DISTINCT CropCategory) FROM Crops " +
                "WHERE CropCategory IS NOT NULL AND LTRIM(RTRIM(CropCategory)) <> ''");
        }

        // AVERAGE GROWING PERIOD
        public int GetAverageGrowingDays()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query =
                    "SELECT ISNULL(AVG(CAST(GrowingPeriodDays AS DECIMAL(10,2))), 0) FROM Crops";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    return Convert.ToInt32(Math.Round(
                        Convert.ToDouble(cmd.ExecuteScalar())));
                }
            }
        }

        // COMMON CROP PARAMETERS
        private void AddCropParameters(
            SqlCommand cmd,
            string cropName,
            string scientificName,
            string category,
            int growingPeriod,
            string description)
        {
            cmd.Parameters.Add("@CropName", SqlDbType.VarChar, 100)
                .Value = cropName;

            cmd.Parameters.Add("@ScientificName", SqlDbType.VarChar, 150)
                .Value = string.IsNullOrWhiteSpace(scientificName)
                    ? (object)DBNull.Value : scientificName;

            cmd.Parameters.Add("@Category", SqlDbType.VarChar, 100)
                .Value = category;

            cmd.Parameters.Add("@GrowingPeriod", SqlDbType.Int)
                .Value = growingPeriod;

            cmd.Parameters.Add("@Description", SqlDbType.VarChar, -1)
                .Value = string.IsNullOrWhiteSpace(description)
                    ? (object)DBNull.Value : description;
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
    }
}

