
using DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Data;


namespace Managers
{
    public class DiseaseManager
    {
        private readonly DB_Operation db = new DB_Operation();

        // Save one disease detection result.
        public int SaveDiseaseRecord(
            int fieldCropID,
            string imagePath,
            string diseaseName,
            decimal confidenceScore,
            string recommendation)
        {
            string query = @"
                INSERT INTO DiseaseRecords
                (
                    FieldCropID,
                    ImagePath,
                    DiseaseName,
                    ConfidenceScore,
                    DetectedDate,
                    Recommendation
                )
                VALUES
                (
                    @FieldCropID,
                    @ImagePath,
                    @DiseaseName,
                    @ConfidenceScore,
                    GETDATE(),
                    @Recommendation
                )";

            SqlParameter[] parameters =
            {
                new SqlParameter("@FieldCropID", SqlDbType.Int)
                {
                    Value = fieldCropID
                },
                new SqlParameter("@ImagePath", SqlDbType.NVarChar, 500)
                {
                    Value = imagePath
                },
                new SqlParameter("@DiseaseName", SqlDbType.NVarChar, 150)
                {
                    Value = diseaseName
                },
                new SqlParameter("@ConfidenceScore", SqlDbType.Decimal)
                {
                    Precision = 5,
                    Scale = 2,
                    Value = confidenceScore
                },
                new SqlParameter("@Recommendation", SqlDbType.NVarChar, -1)
                {
                    Value = recommendation
                }
            };

            return db.exeQuery(query, parameters);
        }

        // Get records for a particular field crop.
        public DataTable GetDiseaseRecords(int fieldCropID)
        {
            string query = @"
                SELECT
                    DiseaseRecordID,
                    FieldCropID,
                    ImagePath,
                    DiseaseName,
                    ConfidenceScore,
                    DetectedDate,
                    Recommendation
                FROM DiseaseRecords
                WHERE FieldCropID = @FieldCropID
                ORDER BY DetectedDate DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@FieldCropID", SqlDbType.Int)
                {
                    Value = fieldCropID
                }
            };

            return db.GetTable(query, parameters);
        }
    }
}

