
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccess;

namespace Managers
{
    public class FarmManager
    {
        private readonly DB_Operation db = new DB_Operation();

        // Get all farms belonging to the logged-in user
        public DataTable GetFarms(int userID)
        {
            string sql = @"
                SELECT f.FarmID, f.FarmName, f.Location,
                       f.District, f.TotalArea, f.AreaUnit
                FROM Farms f
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE fr.UserID = @UserID
                ORDER BY f.FarmID DESC";

            SqlParameter[] param =
            {
                new SqlParameter("@UserID", userID)
            };

            return db.GetTable(sql, param);
        }

        // Add a farm for the logged-in user
        public int AddFarm(
            int userID,
            string farmName,
            string location,
            string district,
            decimal totalArea,
            string areaUnit)
        {
            string sql = @"
                INSERT INTO Farms
                    (FarmerID, FarmName, Location, District,
                     TotalArea, AreaUnit, CreatedAt)
                SELECT FarmerID, @FarmName, @Location, @District,
                       @TotalArea, @AreaUnit, GETDATE()
                FROM Farmers
                WHERE UserID = @UserID";

            SqlParameter[] param =
            {
                new SqlParameter("@UserID", userID),
                new SqlParameter("@FarmName", farmName),
                new SqlParameter("@Location",
                    (object)location ?? DBNull.Value),
                new SqlParameter("@District",
                    (object)district ?? DBNull.Value),
                new SqlParameter("@TotalArea", totalArea),
                new SqlParameter("@AreaUnit", areaUnit)
            };

            return db.exeQuery(sql, param);
        }

        // Check that this farm belongs to the logged-in user
        public bool OwnsFarm(int userID, int farmID)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM Farms f
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE f.FarmID = @FarmID
                  AND fr.UserID = @UserID";

            SqlParameter[] param =
            {
                new SqlParameter("@FarmID", farmID),
                new SqlParameter("@UserID", userID)
            };

            object result = db.exeScalar(sql, param);

            return Convert.ToInt32(result) > 0;
        }

        // Update a farm belonging to the logged-in user
        public int UpdateFarm(
            int userID,
            int farmID,
            string farmName,
            string location,
            string district,
            decimal totalArea,
            string areaUnit)
        {
            string sql = @"
                UPDATE f
                SET f.FarmName = @FarmName,
                    f.Location = @Location,
                    f.District = @District,
                    f.TotalArea = @TotalArea,
                    f.AreaUnit = @AreaUnit
                FROM Farms f
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE f.FarmID = @FarmID
                  AND fr.UserID = @UserID";

            SqlParameter[] param =
            {
                new SqlParameter("@FarmID", farmID),
                new SqlParameter("@UserID", userID),
                new SqlParameter("@FarmName", farmName),
                new SqlParameter("@Location",
                    (object)location ?? DBNull.Value),
                new SqlParameter("@District",
                    (object)district ?? DBNull.Value),
                new SqlParameter("@TotalArea", totalArea),
                new SqlParameter("@AreaUnit", areaUnit)
            };

            return db.exeQuery(sql, param);
        }

        // Delete a farm belonging to the logged-in user
        public int DeleteFarm(int userID, int farmID)
        {
            string sql = @"
                DELETE f
                FROM Farms f
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE f.FarmID = @FarmID
                  AND fr.UserID = @UserID";

            SqlParameter[] param =
            {
                new SqlParameter("@FarmID", farmID),
                new SqlParameter("@UserID", userID)
            };

            return db.exeQuery(sql, param);
        }
    }
}
