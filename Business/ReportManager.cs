
using DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace Business
{
    public class ReportManager
    {
        private readonly DB_Operation db =
            new DB_Operation();

        // Get farms belonging to logged-in farmer
        public DataTable GetFarms(int userID)
        {
            string sql = @"
                SELECT
                    fa.FarmID,
                    fa.FarmName
                FROM Farms fa
                INNER JOIN Farmers fr
                    ON fa.FarmerID = fr.FarmerID
                WHERE fr.UserID = @UserID
                ORDER BY fa.FarmName";

            SqlParameter[] parameters =
            {
                new SqlParameter("@UserID", userID)
            };

            return db.GetTable(sql, parameters);
        }

        // Get crops belonging to logged-in farmer's fields

        public DataTable GetCrops(int userID)
        {
            string sql = @"
        SELECT DISTINCT
            c.CropID,
            c.CropName
        FROM CropRecommendationHistory cr
        INNER JOIN Crops c
            ON c.CropName = cr.RecommendedCrop
        WHERE cr.UserID = @UserID
        ORDER BY c.CropName";

            SqlParameter[] parameters =
            {
        new SqlParameter("@UserID", userID)
    };

            return db.GetTable(sql, parameters);
        }


        // Get crop recommendation history
        public DataTable GetCropRecommendationHistory(
            int userID,
            DateTime? fromDate,
            DateTime? toDate,
            int? farmID,
            int? cropID)
        {
            string sql = @"
        SELECT
            cr.RecommendationID,
            fa.FarmName,
            f.FieldName,
            cr.RecommendedCrop,
            cr.Confidence AS ConfidenceScore,
            CAST('' AS NVARCHAR(500)) AS RecommendationReason,
            CAST('' AS NVARCHAR(100)) AS ModelVersion,
            cr.RecommendationDate AS CreatedAt
        FROM CropRecommendationHistory cr
        INNER JOIN Fields f
            ON cr.FieldID = f.FieldID
        INNER JOIN Farms fa
            ON f.FarmID = fa.FarmID
        LEFT JOIN Crops c
            ON c.CropName = cr.RecommendedCrop
        WHERE cr.UserID = @UserID
            AND (@FromDate IS NULL
                 OR cr.RecommendationDate >= @FromDate)
            AND (@ToDate IS NULL
                 OR cr.RecommendationDate < DATEADD(DAY, 1, @ToDate))
            AND (@FarmID IS NULL
                 OR fa.FarmID = @FarmID)
            AND (@CropID IS NULL
                 OR c.CropID = @CropID)
        ORDER BY cr.RecommendationDate DESC";

            SqlParameter[] parameters =
            {
        new SqlParameter("@UserID", userID),

        new SqlParameter("@FromDate",
            (object)fromDate ?? DBNull.Value),

        new SqlParameter("@ToDate",
            (object)toDate ?? DBNull.Value),

        new SqlParameter("@FarmID",
            (object)farmID ?? DBNull.Value),

        new SqlParameter("@CropID",
            (object)cropID ?? DBNull.Value)
    };

            return db.GetTable(sql, parameters);
        }
    }
}

