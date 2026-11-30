using DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Business
{
   public class AdminManager
    {
        private readonly DB_Operation db = new DB_Operation();

        private int Count(string sql) {

            try
            {
                return Convert.ToInt32(db.exeScalar(sql));
            }
            catch(Exception) {
                return 0;
            }
        
        }
        public int TotalFarmers() {
            
         return Count("SELECT COUNT(*) FROM Farmers");
        }

        public int TotalFarms()
        {
            return Count("SELECT COUNT(*) FROM Farms");
        }

        public int ActiveUsers()
        {
            return Count("SELECT COUNT(*) FROM Users WHERE IsActive = 1");
        }

        // Change the table name when you create your AI prediction table
        public int TotalAIPredictions()
        {
            string sql = @"
        SELECT
            (SELECT COUNT(*) FROM CropRecommendationHistory)
            +
            (SELECT COUNT(*) FROM DiseaseRecords)
            +
            (SELECT COUNT(*) FROM YieldPredictions)";

            return Count(sql);
        }

        public DataTable GetRecentUsers(int top)
        {
            string sql = @"
                SELECT TOP (@Top) Username, Email, Role, IsActive, CreatedAt
                FROM Users
                ORDER BY CreatedAt DESC";

            return db.GetTable(sql, new[]
            {
                new SqlParameter("@Top", top)
            });
        }
    }
}
