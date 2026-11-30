
using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Configuration;
using Business;

namespace Managers
{
    public class AIActivityManager
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["SmartAgriDB"].ConnectionString;

        // 1. Get Crop Recommendations
        public DataTable GetCropRecommendations(
            string search, DateTime? fromDate, DateTime? toDate)
        {
            string sql = @"
                SELECT
                    cr.RecommendationID AS ActivityID,
                    cr.UserID,
                    f.FirstName + ' ' + f.LastName AS FarmerName,
                    u.Email,
                    fa.FarmName,
                    fi.FieldName,
                    cr.RecommendedCrop AS PredictionResult,
                    CAST(cr.Confidence AS DECIMAL(10,2)) AS Confidence,
                    cr.RecommendationDate AS ActivityDate,
                    cr.Nitrogen,
                    cr.Phosphorus,
                    cr.Potassium,
                    cr.SoilPH,
                    cr.Temperature,
                    cr.Humidity,
                    cr.Rainfall
                FROM CropRecommendationHistory cr
                INNER JOIN Users u ON cr.UserID = u.UserID
                LEFT JOIN Farmers f ON u.UserID = f.UserID
                LEFT JOIN Fields fi ON cr.FieldID = fi.FieldID
                LEFT JOIN Farms fa ON fi.FarmID = fa.FarmID
                WHERE
                    (@Search = ''
                     OR f.FirstName LIKE '%' + @Search + '%'
                     OR f.LastName LIKE '%' + @Search + '%'
                     OR cr.RecommendedCrop LIKE '%' + @Search + '%')
                    AND (@FromDate IS NULL OR cr.RecommendationDate >= @FromDate)
                    AND (@ToDate IS NULL OR cr.RecommendationDate < DATEADD(DAY, 1, @ToDate))
                ORDER BY cr.RecommendationDate DESC";

            return ExecuteQuery(sql, search, fromDate, toDate);
        }

        // 2. Get Yield Predictions
        public DataTable GetYieldPredictions(
            string search, DateTime? fromDate, DateTime? toDate)
        {
            string sql = @"
                SELECT
                    yp.PredictionID AS ActivityID,
                    fr.UserID,
                    fr.FirstName + ' ' + fr.LastName AS FarmerName,
                    u.Email,
                    fa.FarmName,
                    fi.FieldName,
                    c.CropName,
                    CAST(yp.PredictedYield AS DECIMAL(18,2)) AS PredictedYield,
                    yp.YieldUnit,
                    CAST(yp.ConfidenceScore AS DECIMAL(10,2)) AS Confidence,
                    yp.ModelVersion,
                    yp.PredictionDate AS ActivityDate
                FROM YieldPredictions yp
                INNER JOIN FieldCrops fc ON yp.FieldCropID = fc.FieldCropID
                INNER JOIN Fields fi ON fc.FieldID = fi.FieldID
                INNER JOIN Farms fa ON fi.FarmID = fa.FarmID
                INNER JOIN Farmers fr ON fa.FarmerID = fr.FarmerID
                INNER JOIN Users u ON fr.UserID = u.UserID
                LEFT JOIN Crops c ON fc.CropID = c.CropID
                WHERE
                    (@Search = ''
                     OR fr.FirstName LIKE '%' + @Search + '%'
                     OR fr.LastName LIKE '%' + @Search + '%'
                     OR c.CropName LIKE '%' + @Search + '%')
                    AND (@FromDate IS NULL OR yp.PredictionDate >= @FromDate)
                    AND (@ToDate IS NULL OR yp.PredictionDate < DATEADD(DAY, 1, @ToDate))
                ORDER BY yp.PredictionDate DESC";

            return ExecuteQuery(sql, search, fromDate, toDate);
        }

        // 3. Get Disease Detection Records
        public DataTable GetDiseaseRecords(
            string search, DateTime? fromDate, DateTime? toDate)
        {
            string sql = @"
                SELECT
                    dr.DiseaseRecordID AS ActivityID,
                    fr.UserID,
                    fr.FirstName + ' ' + fr.LastName AS FarmerName,
                    u.Email,
                    fa.FarmName,
                    fi.FieldName,
                    c.CropName,
                    dr.DiseaseName AS PredictionResult,
                    CAST(dr.ConfidenceScore AS DECIMAL(10,2)) AS Confidence,
                    dr.DetectedDate AS ActivityDate,
                    dr.ImagePath,
                    dr.Recommendation,
                    dr.CaseStatus,
                    dr.ReviewedByUserID,
                    dr.ReviewedAt,
                    dr.OfficerNotes
                FROM DiseaseRecords dr
                INNER JOIN FieldCrops fc ON dr.FieldCropID = fc.FieldCropID
                INNER JOIN Fields fi ON fc.FieldID = fi.FieldID
                INNER JOIN Farms fa ON fi.FarmID = fa.FarmID
                INNER JOIN Farmers fr ON fa.FarmerID = fr.FarmerID
                INNER JOIN Users u ON fr.UserID = u.UserID
                LEFT JOIN Crops c ON fc.CropID = c.CropID
                WHERE
                    (@Search = ''
                     OR fr.FirstName LIKE '%' + @Search + '%'
                     OR fr.LastName LIKE '%' + @Search + '%'
                     OR dr.DiseaseName LIKE '%' + @Search + '%')
                    AND (@FromDate IS NULL OR dr.DetectedDate >= @FromDate)
                    AND (@ToDate IS NULL OR dr.DetectedDate < DATEADD(DAY, 1, @ToDate))
                ORDER BY dr.DetectedDate DESC";

            return ExecuteQuery(sql, search, fromDate, toDate);
        }

        // Common database method
        private DataTable ExecuteQuery(
            string sql, string search,
            DateTime? fromDate, DateTime? toDate)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100)
                    .Value = search ?? "";

                cmd.Parameters.Add("@FromDate", SqlDbType.DateTime)
                    .Value = fromDate.HasValue
                        ? (object)fromDate.Value.Date
                        : DBNull.Value;

                cmd.Parameters.Add("@ToDate", SqlDbType.DateTime)
                    .Value = toDate.HasValue
                        ? (object)toDate.Value.Date
                        : DBNull.Value;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        // 4. Summary counts
        public int GetCropRecommendationCount()
        {
            return GetCount("SELECT COUNT(*) FROM CropRecommendationHistory");
        }

        public int GetYieldPredictionCount()
        {
            return GetCount("SELECT COUNT(*) FROM YieldPredictions");
        }

        public int GetDiseaseDetectionCount()
        {
            return GetCount("SELECT COUNT(*) FROM DiseaseRecords");
        }

        private int GetCount(string sql)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
