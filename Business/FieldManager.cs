using DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Business
{
    public class FieldManager
    {
        private readonly DB_Operation db = new DB_Operation();

        // Get fields from a farm owned by this farmer.
        public DataTable GetFields(int userID, int farmID)
        {
            string sql = @"
                SELECT fld.FieldID, fld.FieldName,
                       fld.Area, fld.SoilType,fld.Latitude,fld.Longitude
                FROM Fields fld
                INNER JOIN Farms f ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                WHERE f.FarmID = @FarmID
                  AND fr.UserID = @UserID
                ORDER BY fld.FieldID";

            return db.GetTable(sql, new SqlParameter[]
            {
                new SqlParameter("@FarmID", farmID),
                new SqlParameter("@UserID", userID)
            });
        }

        // Add a field to an owned farm.
     public int AddField(
    int userID,
    int farmID,
    string fieldName,
    decimal area,
    string soilType,
    decimal latitude,
    decimal longitude)
        {
            
        string sql = @"
                INSERT INTO Fields (FarmID, FieldName, Area, SoilType, Latitude, Longitude)
                SELECT f.FarmID, @FieldName, @Area, @SoilType, @Latitude, @Longitude
                FROM Farms f
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                WHERE f.FarmID = @FarmID
                  AND fr.UserID = @UserID";

            return db.exeQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@FarmID", farmID),
                new SqlParameter("@UserID", userID),
                new SqlParameter("@FieldName", fieldName),
                new SqlParameter("@Area", area),
                new SqlParameter("@SoilType", soilType),
                new SqlParameter("@Latitude", latitude),
                new SqlParameter("@Longitude", longitude)
            });
        }

        // Update a field belonging to an owned farm.
        public int UpdateField(int userID, int fieldID,
            string fieldName, decimal area, string soilType)
        {
            string sql = @"
                UPDATE fld
                SET FieldName = @FieldName,
                    Area = @Area,
                    SoilType = @SoilType
                FROM Fields fld
                INNER JOIN Farms f ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                WHERE fld.FieldID = @FieldID
                  AND fr.UserID = @UserID";

            return db.exeQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@FieldID", fieldID),
                new SqlParameter("@UserID", userID),
                new SqlParameter("@FieldName", fieldName),
                new SqlParameter("@Area", area),
                new SqlParameter("@SoilType", soilType)

            });
        }

        // Delete a field belonging to an owned farm.
        public int DeleteField(int userID, int fieldID)
        {
            string sql = @"
                DELETE fld
                FROM Fields fld
                INNER JOIN Farms f ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                WHERE fld.FieldID = @FieldID
                  AND fr.UserID = @UserID";

            return db.exeQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@FieldID", fieldID),
                new SqlParameter("@UserID", userID)
            });
        }

        // Get crops planted in fields within an owned farm.
        public DataTable GetPlantedCrops(int userID, int farmID)
        {
            string sql = @"
                SELECT fld.FieldName, c.CropName,
                       fc.PlantingDate, fc.ExpectedHarvestDate,
                       fc.Status
                FROM FieldCrops fc
                INNER JOIN Fields fld ON fc.FieldID = fld.FieldID
                INNER JOIN Farms f ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
                INNER JOIN Crops c ON fc.CropID = c.CropID
                WHERE f.FarmID = @FarmID
                  AND fr.UserID = @UserID
                ORDER BY fc.PlantingDate DESC";

            return db.GetTable(sql, new SqlParameter[]
            {
                new SqlParameter("@FarmID", farmID),
                new SqlParameter("@UserID", userID)
            });
        }


        // Get all fields belonging to a farmer across their farms.
        public DataTable GetFieldsByUserId(int userID)
        {
            string sql = @"
                SELECT
                    fld.FieldID,
                    fld.FieldName,
                    f.FarmName
                FROM Fields fld
                INNER JOIN Farms f
                    ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE fr.UserID = @UserID
                ORDER BY f.FarmName, fld.FieldName;";

            return db.GetTable(sql, new SqlParameter[]
            {
                new SqlParameter("@UserID", userID)
            });
        }

        // Verify that the selected field belongs to this farmer.
        public bool FieldBelongsToUser(int userID, int fieldID)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM Fields fld
                INNER JOIN Farms f
                    ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE fld.FieldID = @FieldID
                  AND fr.UserID = @UserID;";

            object result = db.exeScalar(sql, new SqlParameter[]
            {
                new SqlParameter("@FieldID", fieldID),
                new SqlParameter("@UserID", userID)
            });

            return Convert.ToInt32(result) > 0;
        }

    }
}
  
