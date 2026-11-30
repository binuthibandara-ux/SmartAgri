using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using DataAccess;
using Business;
using Microsoft.Data.SqlClient;

namespace Business
{
    public class UserManager
    {
        private DB_Operation db = new DB_Operation();

        public bool EmailExists(string email) 
        {
            string sql =
                  "SELECT COUNT(*) FROM Users WHERE Email = @Email";

            SqlParameter[] parm =
            {
              new SqlParameter("@Email", email)
            };
            return Convert.ToInt32(db.exeScalar(sql, parm)) > 0;
        }
        public int RegisterUser(
          string username,
          string passwordHash,
          string email,
          string role
        )
        { 
          string sql = @"
                INSERT INTO Users
                    (Username, PasswordHash, Email, Role)
                VALUES
                    (@Username, @PasswordHash, @Email, @Role);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] param =
               {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@Email", email),
                new SqlParameter("@Role", role)
            };

            return Convert.ToInt32(db.exeScalar(sql, param));
        }

        public User GetUserByEmail(string email)
        {
            string sql = @"
                SELECT UserID, Username, Email, Role,
                       IsActive, CreatedAt
                FROM Users
                WHERE Email = @Email";

            DataTable dt = db.GetTable(sql, new[]
            {
                new SqlParameter("@Email", email)
            });

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = Convert.ToString(row["Username"]),
                Email = Convert.ToString(row["Email"]),
                Role = Convert.ToString(row["Role"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }
    }
}

   