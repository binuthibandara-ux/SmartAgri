using DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Business
{
    public class OfficerManager
    {
        private readonly DB_Operation db = new DB_Operation();

        private int GetCount(string sql, int officerUserID)
        {
            object value = db.exeScalar(
                sql,
                new[]
                {
                    new SqlParameter("@OfficerUserID", officerUserID)
                });

            return Convert.ToInt32(value);
        }

        public int GetAssignedFarmers(int officerUserID)
        {
            string sql = @"
                SELECT COUNT(DISTINCT FarmerID)
                FROM OfficerFarmerAssignments
                WHERE OfficerUserID = @OfficerUserID
                  AND IsActive = 1";

            return GetCount(sql, officerUserID);
        }

        public int GetFarmersMonitored(int officerUserID)
        {
            string sql = @"
                SELECT COUNT(DISTINCT FarmerID)
                FROM FarmerMonitoring
                WHERE OfficerUserID = @OfficerUserID
                  AND MonitoringDate >= @MonthStart
                  AND MonitoringDate < @NextMonthStart";

            DateTime today = DateTime.Today;
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);
            DateTime nextMonthStart = monthStart.AddMonths(1);

            object value = db.exeScalar(
                sql,
                new[]
                {
                    new SqlParameter("@OfficerUserID", officerUserID),
                    new SqlParameter("@MonthStart", monthStart),
                    new SqlParameter("@NextMonthStart", nextMonthStart)
                });

            return Convert.ToInt32(value);
        }

        public int GetDiseaseReports(int officerUserID)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM DiseaseRecords d
                INNER JOIN FieldCrops fc
                    ON d.FieldCropID = fc.FieldCropID
                INNER JOIN Fields f
                    ON fc.FieldID = f.FieldID
                INNER JOIN Farms fa
                    ON f.FarmID = fa.FarmID
                INNER JOIN OfficerFarmerAssignments a
                    ON fa.FarmerID = a.FarmerID
                WHERE a.OfficerUserID = @OfficerUserID
                  AND a.IsActive = 1";

            return GetCount(sql, officerUserID);
        }

        public int GetPendingCases(int officerUserID)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM DiseaseRecords d
                INNER JOIN FieldCrops fc
                    ON d.FieldCropID = fc.FieldCropID
                INNER JOIN Fields f
                    ON fc.FieldID = f.FieldID
                INNER JOIN Farms fa
                    ON f.FarmID = fa.FarmID
                INNER JOIN OfficerFarmerAssignments a
                    ON fa.FarmerID = a.FarmerID
                WHERE a.OfficerUserID = @OfficerUserID
                  AND a.IsActive = 1
                  AND d.CaseStatus = 'Pending'";

            return GetCount(sql, officerUserID);
        }

        public List<OfficerDiseaseReport> GetRecentReports(
            int officerUserID)
        {
            string sql = @"
                SELECT TOP 5
                    d.DiseaseRecordID,
                    fr.FirstName + ' ' + fr.LastName AS FarmerName,
                    c.CropName,
                    d.DiseaseName,
                    d.DetectedDate,
                    d.CaseStatus
                FROM DiseaseRecords d
                INNER JOIN FieldCrops fc
                    ON d.FieldCropID = fc.FieldCropID
                INNER JOIN Crops c
                    ON fc.CropID = c.CropID
                INNER JOIN Fields f
                    ON fc.FieldID = f.FieldID
                INNER JOIN Farms fa
                    ON f.FarmID = fa.FarmID
                INNER JOIN Farmers fr
                    ON fa.FarmerID = fr.FarmerID
                INNER JOIN OfficerFarmerAssignments a
                    ON fr.FarmerID = a.FarmerID
                WHERE a.OfficerUserID = @OfficerUserID
                  AND a.IsActive = 1
                ORDER BY d.DetectedDate DESC";

            DataTable table = db.GetTable(
                sql,
                new[]
                {
                    new SqlParameter("@OfficerUserID", officerUserID)
                });

            List<OfficerDiseaseReport> reports =
                new List<OfficerDiseaseReport>();

            foreach (DataRow row in table.Rows)
            {
                reports.Add(new OfficerDiseaseReport
                {
                    DiseaseRecordID =
                        Convert.ToInt32(row["DiseaseRecordID"]),

                    FarmerName =
                        Convert.ToString(row["FarmerName"]) ?? "",

                    CropName =
                        Convert.ToString(row["CropName"]) ?? "",

                    DiseaseName =
                        row["DiseaseName"] == DBNull.Value
                            ? "Not identified"
                            : Convert.ToString(row["DiseaseName"]) ?? "",

                    ReportedDate =
                        Convert.ToDateTime(row["DetectedDate"])
                            .ToString("dd MMM yyyy"),

                    CaseStatus =
                        Convert.ToString(row["CaseStatus"]) ?? "Pending"
                });
            }

            return reports;
        }

        public AgricultureOfficerDashboardData GetDashboardData(int officerUserID)
        {
            AgricultureOfficerDashboardData result = new AgricultureOfficerDashboardData();

            try
            {
                result.AssignedFarmers =
                    GetAssignedFarmers(officerUserID);

                result.FarmersMonitored =
                    GetFarmersMonitored(officerUserID);

                result.DiseaseReports =
                    GetDiseaseReports(officerUserID);

                result.PendingCases =
                    GetPendingCases(officerUserID);

                result.RecentReports =
                    GetRecentReports(officerUserID);

                result.Success = true;
                result.Message = "Dashboard data loaded successfully.";
            }
            catch (Exception)
            {
                result.Success = false;
                result.Message = "Unable to load dashboard data.";
            }

            return result;
        }
    
    public string GetAssignedDistrict(int officerUserID)
        {
            string sql = @"
        SELECT District
        FROM Officers
        WHERE UserID = @OfficerUserID";

            object value = db.exeScalar(
                sql,
                new[]
                {
            new SqlParameter("@OfficerUserID", officerUserID)
                });

            if (value == null || value == DBNull.Value)
            {
                return "Not assigned";
            }

            string district = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(district))
            {
                return "Not assigned";
            }

            return district;
        }
    }
}
