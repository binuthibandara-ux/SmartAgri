
using DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace Business
{
    public class IrrigationManager
    {
        private readonly DB_Operation db = new DB_Operation();

        // Load fields belonging to the logged-in farmer.
        public DataTable GetFields(int userID)
        {
            string sql = @"
                SELECT DISTINCT fld.FieldID, fld.FieldName
                FROM Fields fld
                INNER JOIN Farms f ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                WHERE fr.UserID = @UserID
                ORDER BY fld.FieldName;";

            return db.GetTable(sql, new SqlParameter[]
            {
                new SqlParameter("@UserID", userID)
            });
        }

        // Load crops currently growing in the selected field.
        public DataTable GetCropsForField(int fieldID, int userID)
        {
            string sql = @"
        SELECT DISTINCT
            c.CropID,
            c.CropName
        FROM FieldCrops fc
        INNER JOIN Crops c ON fc.CropID = c.CropID
        INNER JOIN Fields fld ON fc.FieldID = fld.FieldID
        INNER JOIN Farms f ON fld.FarmID = f.FarmID
        INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
        WHERE fc.FieldID = @FieldID
          AND fr.UserID = @UserID
          AND LTRIM(RTRIM(fc.Status)) = 'Growing'
        ORDER BY c.CropName;";

            return db.GetTable(sql, new SqlParameter[]
            {
        new SqlParameter("@FieldID", fieldID),
        new SqlParameter("@UserID", userID)
            });
        }

        // Check whether the field belongs to the farmer.
        public bool OwnsField(int fieldID, int userID)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM Fields fld
                INNER JOIN Farms f ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                WHERE fld.FieldID = @FieldID
                  AND fr.UserID = @UserID;";

            object result = db.exeScalar(sql, new SqlParameter[]
            {
                new SqlParameter("@FieldID", fieldID),
                new SqlParameter("@UserID", userID)
            });

            return Convert.ToInt32(result) > 0;
        }

        // Prototype decision only; this is not an ML prediction.
        public Dictionary<string, object> CalculateAdvice(
            int fieldID,
            int userID,
            double soilMoisture,
            double temperature,
            double humidity,
            double rainfall)
        {
            if (!OwnsField(fieldID, userID))
            {
                throw new InvalidOperationException(
                    "The selected field does not belong to this farmer.");
            }

            if (double.IsNaN(soilMoisture) ||
                double.IsInfinity(soilMoisture) ||
                soilMoisture < 0 || soilMoisture > 100)
            {
                throw new ArgumentException(
                    "Soil moisture must be between 0 and 100.");
            }

            if (double.IsNaN(temperature) ||
                double.IsInfinity(temperature) ||
                temperature < -20 || temperature > 70)
            {
                throw new ArgumentException(
                    "Enter a valid temperature.");
            }

            if (double.IsNaN(humidity) ||
                double.IsInfinity(humidity) ||
                humidity < 0 || humidity > 100)
            {
                throw new ArgumentException(
                    "Humidity must be between 0 and 100.");
            }

            if (double.IsNaN(rainfall) ||
                double.IsInfinity(rainfall) || rainfall < 0)
            {
                throw new ArgumentException(
                    "Rainfall must be zero or greater.");
            }

            string decision;
            string explanation;

            // Illustrative threshold for demonstrating the workflow.
            // Replace it with crop/soil-specific logic or a trained model.
            if (soilMoisture <= 30 && rainfall < 5)
            {
                decision = "Irrigation may be needed";
                explanation =
                    "Soil moisture is low and recent rainfall is limited. " +
                    "Check the crop and soil before watering.";
            }
            else
            {
                decision = "Irrigation not currently indicated";
                explanation =
                    "The prototype rule did not identify an immediate " +
                    "irrigation need. Continue monitoring field conditions.";
            }

            return new Dictionary<string, object>
            {
                { "WaterDecision", decision },
                { "SuggestedWaterAmount", null },
                { "Explanation", explanation }
            };
        }

        // Save the advice and the conditions used to calculate it.

        public bool SaveAdvice(
            int fieldID,
            int userID,
            double soilMoisture,
            double temperature,
            double humidity,
            double rainfall,
            string waterDecision,
            double? suggestedWaterAmount,
            string explanation)
        {
            if (!OwnsField(fieldID, userID))
            {
                throw new InvalidOperationException(
                    "The selected field does not belong to this farmer.");
            }

            string sql = @"
        INSERT INTO IrrigationRecords
        (
            FieldID,
            SoilMoisture,
            Temperature,
            Humidity,
            Rainfall,
            IrrigationLevel,
            RecommendedAmount,
            CreatedAt
        )
        VALUES
        (
            @FieldID,
            @SoilMoisture,
            @Temperature,
            @Humidity,
            @Rainfall,
            @WaterDecision,
            @SuggestedWaterAmount,
            GETDATE()
        );";

            int rows = db.exeQuery(sql, new SqlParameter[]
            {
        new SqlParameter("@FieldID", fieldID),
        new SqlParameter("@SoilMoisture", soilMoisture),
        new SqlParameter("@Temperature", temperature),
        new SqlParameter("@Humidity", humidity),
        new SqlParameter("@Rainfall", rainfall),
        new SqlParameter("@WaterDecision", waterDecision),
        new SqlParameter("@SuggestedWaterAmount",
            suggestedWaterAmount.HasValue
                ? (object)suggestedWaterAmount.Value
                : DBNull.Value)
            });

            return rows > 0;
        }


        // Retrieve saved advice for the selected field.
        public DataTable GetIrrigationHistory(int fieldID, int userID)
        {
            if (!OwnsField(fieldID, userID))
            {
                throw new InvalidOperationException(
                    "The selected field does not belong to this farmer.");
            }

            string sql = @"
        SELECT
            CreatedAt AS AdviceDate,
            IrrigationLevel AS WaterDecision,
            RecommendedAmount AS SuggestedWaterAmount,
            CAST('' AS VARCHAR(500)) AS Explanation
        FROM IrrigationRecords
        WHERE FieldID = @FieldID
        ORDER BY CreatedAt DESC;";

            return db.GetTable(sql, new SqlParameter[]
            {
        new SqlParameter("@FieldID", fieldID)
            });
        }

    }
}
