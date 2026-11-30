
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccess;

namespace Managers
{
    public class OfficerCropHealthManager
    {
        private DB_Operation db = new DB_Operation();

        // Get disease reports from assigned farmers
        public DataTable GetDiseaseReports(int officerID)
        {
            string sql = @"
                SELECT
                    DR.DiseaseRecordID,
                    DR.ImagePath,
                    DR.DiseaseName,
                    DR.ConfidenceScore,
                    DR.DetectedDate,
                    DR.Recommendation,
                    ISNULL(DR.CaseStatus, 'Pending') AS CaseStatus,

                    F.FarmerID,
                    F.FirstName + ' ' + F.LastName AS FarmerName,

                    FA.FarmName,
                    C.CropName

                FROM DiseaseRecords DR

                INNER JOIN FieldCrops FC
                    ON DR.FieldCropID = FC.FieldCropID

                INNER JOIN Fields FL
                    ON FC.FieldID = FL.FieldID

                INNER JOIN Farms FA
                    ON FL.FarmID = FA.FarmID

                INNER JOIN Farmers F
                    ON FA.FarmerID = F.FarmerID

                INNER JOIN Crops C
                    ON FC.CropID = C.CropID

                INNER JOIN OfficerFarmerAssignments A
                    ON F.FarmerID = A.FarmerID

                WHERE A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1

                ORDER BY DR.DetectedDate DESC";

            SqlParameter[] param =
            {
                new SqlParameter("@OfficerID", officerID)
            };

            return db.GetTable(sql, param);
        }

        // Get one report belonging to an assigned farmer
        public DataTable GetDiseaseReportDetails(
            int diseaseRecordID, int officerID)
        {
            string sql = @"
                SELECT
                    DR.DiseaseRecordID,
                    DR.ImagePath,
                    DR.DiseaseName,
                    DR.ConfidenceScore,
                    DR.DetectedDate,
                    DR.Recommendation,
                    ISNULL(DR.CaseStatus, 'Pending') AS CaseStatus,
                    DR.OfficerNotes,

                    F.FirstName + ' ' + F.LastName AS FarmerName,
                    FA.FarmName,
                    C.CropName

                FROM DiseaseRecords DR

                INNER JOIN FieldCrops FC
                    ON DR.FieldCropID = FC.FieldCropID

                INNER JOIN Fields FL
                    ON FC.FieldID = FL.FieldID

                INNER JOIN Farms FA
                    ON FL.FarmID = FA.FarmID

                INNER JOIN Farmers F
                    ON FA.FarmerID = F.FarmerID

                INNER JOIN Crops C
                    ON FC.CropID = C.CropID

                INNER JOIN OfficerFarmerAssignments A
                    ON F.FarmerID = A.FarmerID

                WHERE DR.DiseaseRecordID = @RecordID
                    AND A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1";

            SqlParameter[] param =
            {
                new SqlParameter("@RecordID", diseaseRecordID),
                new SqlParameter("@OfficerID", officerID)
            };

            return db.GetTable(sql, param);
        }

        // Save officer review
        public bool SaveDiseaseReview(
            int diseaseRecordID,
            int officerID,
            string caseStatus,
            string officerNotes)
        {
            string sql = @"
                UPDATE DR
                SET
                    DR.CaseStatus = @CaseStatus,
                    DR.ReviewedByUserID = @OfficerID,
                    DR.ReviewedAt = GETDATE(),
                    DR.OfficerNotes = @OfficerNotes

                FROM DiseaseRecords DR

                INNER JOIN FieldCrops FC
                    ON DR.FieldCropID = FC.FieldCropID

                INNER JOIN Fields FL
                    ON FC.FieldID = FL.FieldID

                INNER JOIN Farms FA
                    ON FL.FarmID = FA.FarmID

                INNER JOIN OfficerFarmerAssignments A
                    ON FA.FarmerID = A.FarmerID

                WHERE DR.DiseaseRecordID = @RecordID
                    AND A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1";

            SqlParameter[] param =
            {
                new SqlParameter("@CaseStatus", caseStatus),
                new SqlParameter("@OfficerID", officerID),
                new SqlParameter("@OfficerNotes",
                    string.IsNullOrWhiteSpace(officerNotes)
                        ? (object)DBNull.Value
                        : officerNotes),
                new SqlParameter("@RecordID", diseaseRecordID)
            };

            return db.exeQuery(sql, param) > 0;
        }
    }
}
