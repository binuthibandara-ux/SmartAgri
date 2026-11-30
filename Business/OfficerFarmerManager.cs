
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccess;

namespace Managers
{
    public class OfficerFarmerManager
    {
        private DB_Operation db = new DB_Operation();

        // Get farmers assigned to this officer
        public DataTable GetAssignedFarmers(int officerID)
        {
            string sql = @"
                SELECT
                    F.FarmerID,
                    F.FirstName + ' ' + F.LastName AS FarmerName,
                    F.Phone,
                    F.District,
                    (
                        SELECT COUNT(*)
                        FROM Farms FA
                        WHERE FA.FarmerID = F.FarmerID
                    ) AS FarmCount
                FROM OfficerFarmerAssignments A
                INNER JOIN Farmers F
                    ON A.FarmerID = F.FarmerID
                INNER JOIN Users U
                    ON F.UserID = U.UserID
                WHERE A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1
                    AND U.Role = 'Farmer'
                    AND U.IsActive = 1
                ORDER BY F.FirstName";

            SqlParameter[] param =
            {
                new SqlParameter("@OfficerID", officerID)
            };

            return db.GetTable(sql, param);
        }

        // Get farms belonging to a farmer assigned to this officer
        public DataTable GetFarmerFarms(int farmerID, int officerID)
        {
            string sql = @"
                SELECT
                    FA.FarmID,
                    FA.FarmName,
                    FA.Location,
                    FA.District,
                    FA.TotalArea,
                    FA.AreaUnit
                FROM Farms FA
                INNER JOIN OfficerFarmerAssignments A
                    ON FA.FarmerID = A.FarmerID
                WHERE FA.FarmerID = @FarmerID
                    AND A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1
                ORDER BY FA.FarmName";

            SqlParameter[] param =
            {
                new SqlParameter("@FarmerID", farmerID),
                new SqlParameter("@OfficerID", officerID)
            };

            return db.GetTable(sql, param);
        }

        // Count assigned farmers
        public int GetTotalFarmers(int officerID)
        {
            string sql = @"
                SELECT COUNT(DISTINCT A.FarmerID)
                FROM OfficerFarmerAssignments A
                INNER JOIN Farmers F ON A.FarmerID = F.FarmerID
                INNER JOIN Users U ON F.UserID = U.UserID
                WHERE A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1
                    AND U.Role = 'Farmer'
                    AND U.IsActive = 1";

            SqlParameter[] param =
            {
                new SqlParameter("@OfficerID", officerID)
            };

            object result = db.exeScalar(sql, param);

            return result == null || result == DBNull.Value
                ? 0
                : Convert.ToInt32(result);
        }

        // Count farms belonging to assigned farmers
        public int GetTotalFarms(int officerID)
        {
            string sql = @"
                SELECT COUNT(DISTINCT FA.FarmID)
                FROM Farms FA
                INNER JOIN OfficerFarmerAssignments A
                    ON FA.FarmerID = A.FarmerID
                WHERE A.OfficerUserID = @OfficerID
                    AND A.IsActive = 1";

            SqlParameter[] param =
            {
                new SqlParameter("@OfficerID", officerID)
            };

            object result = db.exeScalar(sql, param);

            return result == null || result == DBNull.Value
                ? 0
                : Convert.ToInt32(result);
        }
    

    // Record a monitoring visit for an assigned farmer
public bool RecordMonitoring(
    int officerID,
    int farmerID,
    DateTime monitoringDate,
    string cropHealthStatus,
    string notes,
    bool followUpRequired)
        {
            string sql = @"
        INSERT INTO FarmerMonitoring
        (
            OfficerUserID,
            FarmerID,
            FieldID,
            MonitoringDate,
            CropHealthStatus,
            Notes,
            FollowUpRequired,
            CreatedAt
        )
        SELECT
            @OfficerID,
            @FarmerID,
            NULL,
            @MonitoringDate,
            @CropHealthStatus,
            @Notes,
            @FollowUpRequired,
            GETDATE()
        WHERE EXISTS
        (
            SELECT 1
            FROM OfficerFarmerAssignments
            WHERE OfficerUserID = @OfficerID
              AND FarmerID = @FarmerID
              AND IsActive = 1
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters =
            {
        new SqlParameter("@OfficerID", officerID),
        new SqlParameter("@FarmerID", farmerID),
        new SqlParameter("@MonitoringDate", monitoringDate),
        new SqlParameter("@CropHealthStatus", cropHealthStatus),
        new SqlParameter("@Notes",
            string.IsNullOrWhiteSpace(notes)
                ? (object)DBNull.Value
                : notes),
        new SqlParameter("@FollowUpRequired", followUpRequired)
    };

            object result = db.exeScalar(sql, parameters);

            return result != null && result != DBNull.Value;
        }
    }
}
