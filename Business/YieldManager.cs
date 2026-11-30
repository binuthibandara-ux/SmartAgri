
using DataAccess;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net;
using System.Text;


namespace Business
{
    public class YieldManager
    {
        private readonly DB_Operation db = new DB_Operation();

        private readonly string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["SmartAgriDB"]?.ConnectionString;

        // 1. Get all fields belonging to the logged-in farmer.
        public DataTable GetFields(int userID)
        {
            string sql = @"
                SELECT DISTINCT
                    fld.FieldID,
                    fld.FieldName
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

        // 2. Get planted crops belonging to a selected field.
        public DataTable GetPlantedCrops(int fieldID, int userID)
        {
            string sql = @"
                SELECT
                    fc.FieldCropID,
                    c.CropName
                FROM FieldCrops fc
                INNER JOIN Crops c ON fc.CropID = c.CropID
                INNER JOIN Fields fld ON fc.FieldID = fld.FieldID
                INNER JOIN Farms f ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                WHERE fld.FieldID = @FieldID
                  AND fr.UserID = @UserID
                ORDER BY c.CropName;";

            return db.GetTable(sql, new SqlParameter[]
            {
                new SqlParameter("@FieldID", fieldID),
                new SqlParameter("@UserID", userID)
            });
        }

        // 3. Verify that a planted crop belongs to this farmer.
        public bool OwnsFieldCrop(int fieldCropID, int userID)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM FieldCrops fc
                INNER JOIN Fields fld ON fc.FieldID = fld.FieldID
                INNER JOIN Farms f ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                WHERE fc.FieldCropID = @FieldCropID
                  AND fr.UserID = @UserID;";

            object result = db.exeScalar(sql, new SqlParameter[]
            {
                new SqlParameter("@FieldCropID", fieldCropID),
                new SqlParameter("@UserID", userID)
            });

            return Convert.ToInt32(result) > 0;
        }

        // 4. Send input values to the Python yield prediction API.
        public Dictionary<string, object> PredictYield(
            int fieldCropID,
            int userID,
            double rainfall,
            double temperature,
            double humidity)
        {
            if (!OwnsFieldCrop(fieldCropID, userID))
            {
                throw new InvalidOperationException(
                    "The selected planted crop does not belong to this farmer.");
            }

            if (double.IsNaN(rainfall) || double.IsInfinity(rainfall) ||
                double.IsNaN(temperature) || double.IsInfinity(temperature) ||
                double.IsNaN(humidity) || double.IsInfinity(humidity))
            {
                throw new ArgumentException(
                    "Rainfall, temperature and humidity must be valid numbers.");
            }

            string apiUrl =
     System.Configuration.ConfigurationManager
         .AppSettings["YieldApiUrl"];

            if (string.IsNullOrWhiteSpace(apiUrl))
            {
                throw new InvalidOperationException(
                    "YieldApiUrl is missing from Web.config.");
            }

            var input = new Dictionary<string, object>
{
    { "Rainfall", rainfall },
    { "Temperature", temperature },
    { "Humidity", humidity }
};

            string json = JsonConvert.SerializeObject(input);

            using (WebClient client = new WebClient())
            {
                client.Headers[HttpRequestHeader.ContentType] =
                    "application/json";

                client.Encoding = Encoding.UTF8;

                string response = client.UploadString(
                    apiUrl, "POST", json);

                Dictionary<string, object> result =
                    JsonConvert.DeserializeObject
                    <Dictionary<string, object>>(response);

                if (result == null ||
                    !result.ContainsKey("predicted_yield"))
                {
                    throw new InvalidOperationException(
                        "The Python API response does not contain " +
                        "predicted_yield.");
                }

                return result;
            }
        }

        // 5. Get previous harvest records for a selected planted crop.
        // Assumes HarvestRecords contains FieldCropID and ActualYield.
        public DataTable GetHarvestHistory(int fieldCropID, int userID)
        {
            string sql = @"
                SELECT
                    hr.ActualYield,
                    hr.HarvestDate
                FROM HarvestRecords hr
                INNER JOIN FieldCrops fc
                    ON hr.FieldCropID = fc.FieldCropID
                INNER JOIN Fields fld
                    ON fc.FieldID = fld.FieldID
                INNER JOIN Farms f
                    ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE fc.FieldCropID = @FieldCropID
                  AND fr.UserID = @UserID
                ORDER BY hr.HarvestDate DESC;";

            return db.GetTable(sql, new SqlParameter[]
            {
                new SqlParameter("@FieldCropID", fieldCropID),
                new SqlParameter("@UserID", userID)
            });
        }
        public bool SaveYieldPrediction(
     int fieldCropID,
     int userID,
     double predictedYield,
     double? confidenceScore)
        {
            if (!OwnsFieldCrop(fieldCropID, userID))
            {
                throw new InvalidOperationException(
                    "The selected crop does not belong to this farmer.");
            }

            string sql = @"
        INSERT INTO YieldPredictions
        (
            FieldCropID,
            PredictedYield,
            YieldUnit,
            ConfidenceScore,
            ModelVersion,
            PredictionDate
        )
        VALUES
        (
            @FieldCropID,
            @PredictedYield,
            @YieldUnit,
            @ConfidenceScore,
            @ModelVersion,
            GETDATE()
        );";

            int rowsAffected = db.exeQuery(
                sql,
                new SqlParameter[]
                {
            new SqlParameter("@FieldCropID", fieldCropID),
            new SqlParameter("@PredictedYield", predictedYield),
            new SqlParameter("@YieldUnit", "kg"),
            new SqlParameter(
                "@ConfidenceScore",
                confidenceScore.HasValue
                    ? (object)confidenceScore.Value
                    : DBNull.Value),
            new SqlParameter("@ModelVersion", "Prototype-v1")
                });

            return rowsAffected > 0;
        }


        public DataTable GetPredictionHistory(int fieldCropID, int userID)
        {
            if (!OwnsFieldCrop(fieldCropID, userID))
            {
                throw new InvalidOperationException(
                    "The selected crop does not belong to this farmer.");
            }

            string sql = @"
        SELECT
            PredictionDate,
            PredictedYield,
            YieldUnit,
            ConfidenceScore,
            ModelVersion
        FROM YieldPredictions
        WHERE FieldCropID = @FieldCropID
        ORDER BY PredictionDate DESC;";

            return db.GetTable(sql, new SqlParameter[]
            {
        new SqlParameter("@FieldCropID", fieldCropID)
            });
        }

    }
}

