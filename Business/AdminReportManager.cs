
using System;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace Managers
{
    public class AdminReportManager
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SmartAgriDB"].ConnectionString;

        // ==========================================
        // 1. OVERALL SYSTEM STATISTICS
        // ==========================================

        public DataTable GetSystemStatistics()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM Users)
                        AS TotalUsers,

                    (SELECT COUNT(*) FROM Users
                     WHERE Role = 'Farmer')
                        AS TotalFarmers,

                    (SELECT COUNT(*) FROM Users
                     WHERE Role = 'Officer')
                        AS TotalOfficers,

                    (SELECT COUNT(*) FROM Farms)
                        AS TotalFarms,

                    (SELECT COUNT(*) FROM Fields)
                        AS TotalFields,

                    (SELECT COUNT(*) FROM Crops)
                        AS TotalCrops,

                    (SELECT COUNT(DISTINCT District)
                     FROM Farmers
                     WHERE District IS NOT NULL
                     AND LTRIM(RTRIM(District)) <> '')
                        AS TotalDistricts,

                    (SELECT COUNT(*) FROM CropRecommendationHistory)
                        AS CropRecommendations,

                    (SELECT COUNT(*) FROM DiseaseRecords)
                        AS DiseaseRecords,

                    (SELECT COUNT(*) FROM YieldPredictions)
                        AS YieldPredictions,

                    (SELECT COUNT(*) FROM YieldRecords)
                        AS YieldRecords,

                    (SELECT COUNT(*) FROM SoilRecords)
                        AS SoilRecords,

                    (SELECT COUNT(*) FROM WeatherRecords)
                        AS WeatherRecords,

                    (SELECT COUNT(*) FROM IrrigationRecords)
                        AS IrrigationRecords,

                    (SELECT COUNT(*) FROM Notifications)
                        AS Notifications";

            using (SqlConnection con =
                new SqlConnection(connectionString))
            using (SqlCommand cmd =
                new SqlCommand(query, con))
            using (SqlDataAdapter da =
                new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }

        // ==========================================
        // 2. DISTRICT-WISE REPORT
        // ==========================================

        public DataTable GetDistrictReport()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    ISNULL(
                        NULLIF(LTRIM(RTRIM(f.District)), ''),
                        'Not specified'
                    ) AS District,

                    COUNT(DISTINCT f.FarmerID)
                        AS TotalFarmers,

                    COUNT(DISTINCT fa.FarmID)
                        AS TotalFarms,

                    COUNT(DISTINCT fi.FieldID)
                        AS TotalFields

                FROM Farmers f

                LEFT JOIN Farms fa
                    ON f.FarmerID = fa.FarmerID

                LEFT JOIN Fields fi
                    ON fa.FarmID = fi.FarmID

                GROUP BY
                    ISNULL(
                        NULLIF(LTRIM(RTRIM(f.District)), ''),
                        'Not specified'
                    )

                ORDER BY District";

            using (SqlConnection con =
                new SqlConnection(connectionString))
            using (SqlCommand cmd =
                new SqlCommand(query, con))
            using (SqlDataAdapter da =
                new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }

        // ==========================================
        // 3. MONTHLY USER REGISTRATION REPORT
        // ==========================================

        public DataTable GetMonthlyUserRegistrations()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    YEAR(CreatedAt) AS RegistrationYear,
                    MONTH(CreatedAt) AS RegistrationMonth,

                    DATENAME(MONTH, CreatedAt) + ' ' +
                    CAST(YEAR(CreatedAt) AS VARCHAR(4))
                        AS MonthLabel,

                    COUNT(*) AS TotalUsers

                FROM Users

                WHERE CreatedAt >=
                    DATEADD(MONTH, -11, GETDATE())

                GROUP BY
                    YEAR(CreatedAt),
                    MONTH(CreatedAt),
                    DATENAME(MONTH, CreatedAt)

                ORDER BY
                    RegistrationYear,
                    RegistrationMonth";

            using (SqlConnection con =
                new SqlConnection(connectionString))
            using (SqlCommand cmd =
                new SqlCommand(query, con))
            using (SqlDataAdapter da =
                new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }

        // ==========================================
        // 4. AI FEATURE USAGE REPORT
        // ==========================================

        public DataTable GetAIUsageReport()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    (SELECT COUNT(*)
                     FROM CropRecommendationHistory)
                        AS CropRecommendations,

                    (SELECT COUNT(*)
                     FROM DiseaseRecords)
                        AS DiseaseDetections,

                    (SELECT COUNT(*)
                     FROM YieldPredictions)
                        AS YieldPredictions";

            using (SqlConnection con =
                new SqlConnection(connectionString))
            using (SqlCommand cmd =
                new SqlCommand(query, con))
            using (SqlDataAdapter da =
                new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }
    }
}
