
using System;
using Microsoft.Data.SqlClient;
using DataAccess;

namespace Managers
{
    public class OfficerDashboardManager
    {
        private readonly DB_Operation db = new DB_Operation();

        private int GetCount(string sql, int officerID)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@OfficerID", officerID)
            };

            object result = db.exeScalar(sql, parameters);

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToInt32(result);
        }

        // 1. Assigned Farmers
        public int GetAssignedFarmers(int officerID)
        {
            string sql = @"
                SELECT COUNT(DISTINCT A.FarmerID)
                FROM OfficerFarmerAssignments A
                INNER JOIN Farmers F
                    ON F.FarmerID = A.FarmerID
                INNER JOIN Users FarmerUser
                    ON FarmerUser.UserID = F.UserID
                INNER JOIN Users OfficerUser
                    ON OfficerUser.UserID = A.OfficerUserID
                WHERE A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1
                    AND FarmerUser.Role = 'Farmer'
                    AND FarmerUser.IsActive = 1
                    AND OfficerUser.Role = 'AgriculturalOfficer'
                    AND OfficerUser.IsActive = 1";

            return GetCount(sql, officerID);
        }

        // 2. Farmers Monitored
        public int GetFarmersMonitored(int officerID)
        {
            string sql = @"
                SELECT COUNT(DISTINCT FM.FarmerID)
                FROM FarmerMonitoring FM
                INNER JOIN OfficerFarmerAssignments A
                    ON A.OfficerUserID = FM.OfficerUserID
                    AND A.FarmerID = FM.FarmerID
                    AND A.IsActive = 1
                WHERE FM.OfficerUserID = @OfficerID";

            return GetCount(sql, officerID);
        }

        // 3. Disease Reports
        public int GetDiseaseReports(int officerID)
        {
            string sql = @"
                SELECT COUNT(DISTINCT DR.DiseaseRecordID)
                FROM DiseaseRecords DR
                INNER JOIN FieldCrops FC
                    ON FC.FieldCropID = DR.FieldCropID
                INNER JOIN Fields FL
                    ON FL.FieldID = FC.FieldID
                INNER JOIN Farms FA
                    ON FA.FarmID = FL.FarmID
                INNER JOIN OfficerFarmerAssignments A
                    ON A.FarmerID = FA.FarmerID
                WHERE A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1";

            return GetCount(sql, officerID);
        }

        // 4. Pending Cases
        public int GetPendingCases(int officerID)
        {
            string sql = @"
                SELECT COUNT(DISTINCT DR.DiseaseRecordID)
                FROM DiseaseRecords DR
                INNER JOIN FieldCrops FC
                    ON FC.FieldCropID = DR.FieldCropID
                INNER JOIN Fields FL
                    ON FL.FieldID = FC.FieldID
                INNER JOIN Farms FA
                    ON FA.FarmID = FL.FarmID
                INNER JOIN OfficerFarmerAssignments A
                    ON A.FarmerID = FA.FarmerID
                WHERE A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1
                    AND LOWER(LTRIM(RTRIM(DR.CaseStatus))) = 'pending'";

            return GetCount(sql, officerID);
        }

        // 5. Get Assigned District
        public string GetAssignedDistrict(int officerID)
        {
            string sql = @"
        SELECT District
        FROM Officers
        WHERE UserID = @OfficerID";

            SqlParameter[] parameters =
            {
        new SqlParameter("@OfficerID", officerID)
    };

            object result = db.exeScalar(sql, parameters);

            if (result == null || result == DBNull.Value)
            {
                return "Not assigned";
            }

            string district = Convert.ToString(result);

            if (string.IsNullOrWhiteSpace(district))
            {
                return "Not assigned";
            }

            return district;
        }
    }
}

