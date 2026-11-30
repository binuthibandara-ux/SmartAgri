
using System;
using System.Data;
using System.Security.Cryptography;
using DataAccess;
using Microsoft.Data.SqlClient;

namespace Managers
{
    public class OfficerProfileManager
    {
        private readonly DB_Operation db = new DB_Operation();

        // Get the profile of the logged-in officer
        public DataTable GetProfile(int userID)
        {
            string query = @"
                SELECT
                    U.UserID,
                    U.Username,
                    U.Email,
                    U.Role,
                    U.CreatedAt AS AccountCreatedAt,
                    O.OfficerID,
                    O.EmployeeNumber,
                    O.FirstName,
                    O.LastName,
                    O.Phone,
                    O.OfficeName,
                    O.District,
                    O.Designation
                FROM Users U
                INNER JOIN Officers O
                    ON U.UserID = O.UserID
                WHERE U.UserID = @UserID
                  AND U.Role = 'AgriculturalOfficer'
                  AND U.IsActive = 1";

            SqlParameter[] parameters =
            {
                new SqlParameter("@UserID", userID)
            };

            return db.GetTable(query, parameters);
        }

        // Check whether another user already uses this email
        public bool IsEmailAlreadyUsed(string email, int userID)
        {
            string query = @"
                SELECT COUNT(1)
                FROM Users
                WHERE Email = @Email
                  AND UserID <> @UserID";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@UserID", userID)
            };

            object result = db.exeScalar(query, parameters);

            return Convert.ToInt32(result) > 0;
        }

        // Update permitted profile information
        public void UpdateProfile(int userID, string email, string phone)
        {
            string query = @"
                UPDATE Users
                SET Email = @Email
                WHERE UserID = @UserID
                  AND Role = 'AgriculturalOfficer';

                UPDATE Officers
                SET Phone = @Phone
                WHERE UserID = @UserID;";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@UserID", userID)
            };

            db.exeQuery(query, parameters);
        }

        // Change the officer's password
        public bool ChangePassword(
            int userID,
            string currentPassword,
            string newPassword)
        {
            // Get the existing password hash
            string selectQuery = @"
                SELECT PasswordHash
                FROM Users
                WHERE UserID = @UserID
                  AND Role = 'AgriculturalOfficer'
                  AND IsActive = 1";

            SqlParameter[] selectParameters =
            {
                new SqlParameter("@UserID", userID)
            };

            DataTable dt = db.GetTable(
                selectQuery,
                selectParameters);

            // Check whether the officer account exists
            if (dt == null || dt.Rows.Count == 0)
            {
                return false;
            }

            string storedHash =
                Convert.ToString(dt.Rows[0]["PasswordHash"]);

            // Verify the current password
            if (!VerifyPassword(currentPassword, storedHash))
            {
                return false;
            }

            // Hash the new password using the existing algorithm
            string newPasswordHash = HashPassword(newPassword);

            // Update the password in the database
            string updateQuery = @"
                UPDATE Users
                SET PasswordHash = @PasswordHash
                WHERE UserID = @UserID
                  AND Role = 'AgriculturalOfficer'
                  AND IsActive = 1";

            SqlParameter[] updateParameters =
            {
                new SqlParameter("@PasswordHash", SqlDbType.VarChar, 255)
                {
                    Value = newPasswordHash
                },
                new SqlParameter("@UserID", userID)
            };

            int rowsAffected = db.exeQuery(
     updateQuery,
     updateParameters);

            if (rowsAffected <= 0)
            {
                return false;
            }

            // Read the newly saved password hash
            string checkQuery = @"
    SELECT PasswordHash
    FROM Users
    WHERE UserID = @UserID
      AND Role = 'AgriculturalOfficer'
      AND IsActive = 1";

            DataTable checkTable = db.GetTable(
                checkQuery,
                selectParameters);

            if (checkTable.Rows.Count == 0)
            {
                return false;
            }

            // Verify the new password against the saved database hash
            string savedHash = Convert.ToString(
                checkTable.Rows[0]["PasswordHash"]);

            return VerifyPassword(newPassword, savedHash);
        }

        // Generate password hash
        // Uses the same algorithm as UserManager.cs
        private string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (var random =
                RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            using (var pbkdf2 =
                new Rfc2898DeriveBytes(
                    password,
                    salt,
                    100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }

        // Verify the existing password
        // Uses the same algorithm as UserManager.cs
        private bool VerifyPassword(
            string password,
            string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            string[] parts = storedHash.Split(':');

            if (parts.Length != 2)
            {
                return false;
            }

            try
            {
                byte[] salt =
                    Convert.FromBase64String(parts[0]);

                byte[] expected =
                    Convert.FromBase64String(parts[1]);

                if (salt.Length != 16 || expected.Length != 32)
                {
                    return false;
                }

                using (var pbkdf2 =
                    new Rfc2898DeriveBytes(
                        password,
                        salt,
                        100000))
                {
                    byte[] actual = pbkdf2.GetBytes(32);

                    if (actual.Length != expected.Length)
                    {
                        return false;
                    }

                    int difference = 0;

                    for (int i = 0; i < actual.Length; i++)
                    {
                        difference |= actual[i] ^ expected[i];
                    }

                    return difference == 0;
                }
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
