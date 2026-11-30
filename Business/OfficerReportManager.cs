
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccess;

namespace Managers
{
    public class OfficerReportManager
    {
        private readonly DB_Operation db = new DB_Operation();

        private SqlParameter[] CreateParameters(
            int officerUserID,
            string district,
            DateTime startDate,
            DateTime endDate)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@OfficerUserID", officerUserID),
                new SqlParameter("@District",
                    string.IsNullOrWhiteSpace(district)
                    ? (object)DBNull.Value
                    : district),
                new SqlParameter("@StartDate", startDate),
                new SqlParameter("@EndDate", endDate)
            };
        }

        // 1. Get districts assigned to the logged-in officer
        public DataTable GetDistricts(int officerUserID)
        {
            string sql = @"
                SELECT DISTINCT
                    COALESCE(
                        NULLIF(FA.District, ''),
                        F.District
                    ) AS District
                FROM dbo.OfficerFarmerAssignments A
                INNER JOIN dbo.Farmers F
                    ON A.FarmerID = F.FarmerID
                LEFT JOIN dbo.Farms FA
                    ON FA.FarmerID = F.FarmerID
                WHERE A.OfficerUserID = @OfficerUserID
                  AND A.IsActive = 1
                  AND COALESCE(
                        NULLIF(FA.District, ''),
                        F.District
                      ) IS NOT NULL
                ORDER BY District";

            SqlParameter[] parameters =
            {
                new SqlParameter("@OfficerUserID", officerUserID)
            };

            return db.GetTable(sql, parameters);
        }

        // 2. Get report summary
        public DataTable GetSummary(
            int officerUserID,
            string district,
            DateTime startDate,
            DateTime endDate)
        {
            string sql = @"
                WITH AssignedFarmers AS
                (
                    SELECT DISTINCT
                        F.FarmerID,
                        F.District
                    FROM dbo.Farmers F
                    INNER JOIN dbo.OfficerFarmerAssignments A
                        ON F.FarmerID = A.FarmerID
                    WHERE A.OfficerUserID = @OfficerUserID
                      AND A.IsActive = 1
                )

                SELECT

                (
                    SELECT COUNT(DISTINCT AF.FarmerID)
                    FROM AssignedFarmers AF
                    WHERE @District IS NULL
                       OR EXISTS
                       (
                           SELECT 1
                           FROM dbo.Farms FA
                           WHERE FA.FarmerID = AF.FarmerID
                             AND FA.District = @District
                       )
                       OR (
                           NOT EXISTS
                           (
                               SELECT 1
                               FROM dbo.Farms FA
                               WHERE FA.FarmerID = AF.FarmerID
                           )
                           AND AF.District = @District
                       )
                ) AS TotalFarmers,

                (
                    SELECT COUNT(DISTINCT FA.FarmID)
                    FROM dbo.Farms FA
                    INNER JOIN AssignedFarmers AF
                        ON FA.FarmerID = AF.FarmerID
                    WHERE @District IS NULL
                       OR FA.District = @District
                ) AS TotalFarms,

                (
                    SELECT COUNT(DISTINCT FL.FieldID)
                    FROM dbo.Fields FL
                    INNER JOIN dbo.Farms FA
                        ON FL.FarmID = FA.FarmID
                    INNER JOIN AssignedFarmers AF
                        ON FA.FarmerID = AF.FarmerID
                    WHERE @District IS NULL
                       OR FA.District = @District
                ) AS TotalFields,

                (
                    SELECT ISNULL(SUM(FL.Area), 0)
                    FROM dbo.Fields FL
                    INNER JOIN dbo.Farms FA
                        ON FL.FarmID = FA.FarmID
                    INNER JOIN AssignedFarmers AF
                        ON FA.FarmerID = AF.FarmerID
                    WHERE @District IS NULL
                       OR FA.District = @District
                ) AS TotalCultivatedArea,

                (
                    SELECT COUNT(*)
                    FROM dbo.DiseaseRecords DR
                    INNER JOIN dbo.FieldCrops FC
                        ON DR.FieldCropID = FC.FieldCropID
                    INNER JOIN dbo.Fields FL
                        ON FC.FieldID = FL.FieldID
                    INNER JOIN dbo.Farms FA
                        ON FL.FarmID = FA.FarmID
                    INNER JOIN AssignedFarmers AF
                        ON FA.FarmerID = AF.FarmerID
                    WHERE DR.DetectedDate >= @StartDate
                      AND DR.DetectedDate < DATEADD(DAY, 1, @EndDate)
                      AND (@District IS NULL OR FA.District = @District)
                ) AS TotalDiseaseReports,

                (
                    SELECT COUNT(*)
                    FROM dbo.DiseaseRecords DR
                    INNER JOIN dbo.FieldCrops FC
                        ON DR.FieldCropID = FC.FieldCropID
                    INNER JOIN dbo.Fields FL
                        ON FC.FieldID = FL.FieldID
                    INNER JOIN dbo.Farms FA
                        ON FL.FarmID = FA.FarmID
                    INNER JOIN AssignedFarmers AF
                        ON FA.FarmerID = AF.FarmerID
                    WHERE DR.DetectedDate >= @StartDate
                      AND DR.DetectedDate < DATEADD(DAY, 1, @EndDate)
                      AND DR.CaseStatus = 'Follow-up Required'
                      AND (@District IS NULL OR FA.District = @District)
                ) AS FollowUpCases,

                (
                    SELECT COUNT(*)
                    FROM dbo.FarmerMonitoring FM
                    INNER JOIN AssignedFarmers AF
                        ON FM.FarmerID = AF.FarmerID
                    LEFT JOIN dbo.Farms FA
                        ON FA.FarmerID = AF.FarmerID
                       AND FA.FarmID IN
                       (
                           SELECT FL.FarmID
                           FROM dbo.Fields FL
                           WHERE FL.FieldID = FM.FieldID
                       )
                    WHERE FM.MonitoringDate >= @StartDate
                      AND FM.MonitoringDate < DATEADD(DAY, 1, @EndDate)
                      AND (@District IS NULL OR
                           COALESCE(NULLIF(FA.District, ''),
                                    AF.District) = @District)
                ) AS MonitoringRecords,

                (
                    SELECT COUNT(*)
                    FROM dbo.FarmerMonitoring FM
                    INNER JOIN AssignedFarmers AF
                        ON FM.FarmerID = AF.FarmerID
                    LEFT JOIN dbo.Farms FA
                        ON FA.FarmerID = AF.FarmerID
                       AND FA.FarmID IN
                       (
                           SELECT FL.FarmID
                           FROM dbo.Fields FL
                           WHERE FL.FieldID = FM.FieldID
                       )
                    WHERE FM.MonitoringDate >= @StartDate
                      AND FM.MonitoringDate < DATEADD(DAY, 1, @EndDate)
                      AND FM.FollowUpRequired = 1
                      AND (@District IS NULL OR
                           COALESCE(NULLIF(FA.District, ''),
                                    AF.District) = @District)
                ) AS MonitoringFollowUps;

            ";

            return db.GetTable(
                sql,
                CreateParameters(
                    officerUserID,
                    district,
                    startDate,
                    endDate));
        }

        // 3. Get crop distribution
        public DataTable GetCropDistribution(
            int officerUserID,
            string district)
        {
            string sql = @"
                SELECT
                    C.CropName,
                    COUNT(DISTINCT FC.FieldCropID) AS FieldCount
                FROM dbo.OfficerFarmerAssignments A
                INNER JOIN dbo.Farms FA
                    ON A.FarmerID = FA.FarmerID
                INNER JOIN dbo.Fields FL
                    ON FA.FarmID = FL.FarmID
                INNER JOIN dbo.FieldCrops FC
                    ON FL.FieldID = FC.FieldID
                INNER JOIN dbo.Crops C
                    ON FC.CropID = C.CropID
                WHERE A.OfficerUserID = @OfficerUserID
                  AND A.IsActive = 1
                  AND (@District IS NULL OR FA.District = @District)
                GROUP BY C.CropName
                ORDER BY FieldCount DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@OfficerUserID", officerUserID),
                new SqlParameter("@District",
                    string.IsNullOrWhiteSpace(district)
                    ? (object)DBNull.Value
                    : district)
            };

            return db.GetTable(sql, parameters);
        }

        // 4. Get disease analysis
        public DataTable GetDiseaseSummary(
            int officerUserID,
            string district,
            DateTime startDate,
            DateTime endDate)
        {
            string sql = @"
                SELECT
                    DR.DiseaseName,
                    COUNT(*) AS TotalCases,
                    SUM(
                        CASE
                            WHEN DR.CaseStatus = 'Follow-up Required'
                            THEN 1 ELSE 0
                        END
                    ) AS FollowUpCases
                FROM dbo.OfficerFarmerAssignments A
                INNER JOIN dbo.Farms FA
                    ON A.FarmerID = FA.FarmerID
                INNER JOIN dbo.Fields FL
                    ON FA.FarmID = FL.FarmID
                INNER JOIN dbo.FieldCrops FC
                    ON FL.FieldID = FC.FieldID
                INNER JOIN dbo.DiseaseRecords DR
                    ON FC.FieldCropID = DR.FieldCropID
                WHERE A.OfficerUserID = @OfficerUserID
                  AND A.IsActive = 1
                  AND DR.DetectedDate >= @StartDate
                  AND DR.DetectedDate < DATEADD(DAY, 1, @EndDate)
                  AND (@District IS NULL OR FA.District = @District)
                GROUP BY DR.DiseaseName
                ORDER BY TotalCases DESC";

            return db.GetTable(
                sql,
                CreateParameters(
                    officerUserID,
                    district,
                    startDate,
                    endDate));
        }
    }
}
