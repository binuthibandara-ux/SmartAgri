
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;
using DataAccess;
using Business;

namespace Managers
{
    public class UserManager
    {
        private readonly DB_Operation db = new DB_Operation();

        private string ConnectionString
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["SmartAgriDB"].ConnectionString;
            }
        }

        // Check whether an email already exists
        public bool EmailExists(string email)
        {
            string sql =
                "SELECT COUNT(*) FROM Users WHERE Email = @Email";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Email", email.Trim())
            };

            return Convert.ToInt32(
                db.exeScalar(sql, parameters)) > 0;
        }

        // Register a basic user account
        public int RegisterUser(
            string username,
            string passwordHash,
            string email,
            string role)
        {
            string sql = @"
                INSERT INTO Users
                    (Username, PasswordHash, Email, Role,
                     IsActive, CreatedAt)
                VALUES
                    (@Username, @PasswordHash, @Email, @Role,
                     1, GETDATE());

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@Email", email),
                new SqlParameter("@Role", role)
            };

            return Convert.ToInt32(
                db.exeScalar(sql, parameters));
        }

        // Retrieve public user details
        public User GetUserByEmail(string email)
        {
            string sql = @"
                SELECT UserID, Username, Email, Role,
                       IsActive, CreatedAt
                FROM Users
                WHERE Email = @Email";

            DataTable dt = db.GetTable(sql, new[]
            {
                new SqlParameter("@Email", email.Trim())
            });

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                UserName = Convert.ToString(row["Username"]),
                Email = Convert.ToString(row["Email"]),
                Role = Convert.ToString(row["Role"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }

        // Register farmer (existing self-registration)
        public bool RegisterFarmer(
            string fullName,
            string email,
            string phone,
            string password,
            string district)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            if (EmailExists(email))
                return false;

            string[] nameParts = fullName.Trim().Split(
                new char[] { ' ' },
                2,
                StringSplitOptions.RemoveEmptyEntries);

            string firstName = nameParts[0];
            string lastName = nameParts.Length > 1
                ? nameParts[1]
                : "";

            string username = email.Trim().Split('@')[0];
            string passwordHash = HashPassword(password);

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction())
                {
                    try
                    {
                        string userSql = @"
                            INSERT INTO Users
                                (Username, PasswordHash, Email,
                                 Role, IsActive, CreatedAt)
                            VALUES
                                (@Username, @PasswordHash, @Email,
                                 'Farmer', 1, GETDATE());

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int userID;

                        using (SqlCommand cmd =
                            new SqlCommand(userSql, con, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@Username", username);
                            cmd.Parameters.AddWithValue(
                                "@PasswordHash", passwordHash);
                            cmd.Parameters.AddWithValue(
                                "@Email", email.Trim());

                            userID = Convert.ToInt32(
                                cmd.ExecuteScalar());
                        }

                        string farmerSql = @"
                            INSERT INTO Farmers
                                (UserID, FirstName, LastName,
                                 Phone, District)
                            VALUES
                                (@UserID, @FirstName, @LastName,
                                 @Phone, @District)";

                        using (SqlCommand cmd =
                            new SqlCommand(farmerSql, con, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@UserID", userID);
                            cmd.Parameters.AddWithValue(
                                "@FirstName", firstName);
                            cmd.Parameters.AddWithValue(
                                "@LastName", lastName);

                            cmd.Parameters.Add(
                                "@Phone", SqlDbType.VarChar, 20).Value =
                                string.IsNullOrWhiteSpace(phone)
                                    ? (object)DBNull.Value
                                    : phone.Trim();

                            cmd.Parameters.Add(
                                "@District", SqlDbType.VarChar, 50).Value =
                                string.IsNullOrWhiteSpace(district)
                                    ? (object)DBNull.Value
                                    : district.Trim();

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool RegisterAgriculturalOfficer(
     string username,
     string email,
     string password,
     string employeeNumber,
     string firstName,
     string lastName,
     string phone,
     string officeName,
     string district,
     string designation)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["SmartAgriDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Insert login account
                        string userQuery = @"
                    INSERT INTO Users
                    (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
                    VALUES
                    (@Username, @PasswordHash, @Email,
                     'AgriculturalOfficer', 1, GETDATE());

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int userID;

                        using (SqlCommand cmd = new SqlCommand(userQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username;
                            cmd.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 255).Value =
                                HashPassword(password);
                            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;

                            userID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Insert officer profile
                        string officerQuery = @"
                    INSERT INTO Officers
                    (UserID, EmployeeNumber, FirstName, LastName,
                     Phone, OfficeName, District, Designation, CreatedAt)
                    VALUES
                    (@UserID, @EmployeeNumber, @FirstName, @LastName,
                     @Phone, @OfficeName, @District, @Designation, GETDATE());";

                        using (SqlCommand cmd = new SqlCommand(officerQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                            cmd.Parameters.Add("@EmployeeNumber", SqlDbType.VarChar, 30).Value = employeeNumber;
                            cmd.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = firstName;
                            cmd.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = lastName;

                            cmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value =
                                string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone;

                            cmd.Parameters.Add("@OfficeName", SqlDbType.VarChar, 100).Value =
                                string.IsNullOrWhiteSpace(officeName) ? (object)DBNull.Value : officeName;

                            cmd.Parameters.Add("@District", SqlDbType.VarChar, 50).Value =
                                string.IsNullOrWhiteSpace(district) ? (object)DBNull.Value : district;

                            cmd.Parameters.Add("@Designation", SqlDbType.VarChar, 100).Value =
                                string.IsNullOrWhiteSpace(designation) ? (object)DBNull.Value : designation;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private void AddNullableParameter(
            SqlCommand cmd,
            string name,
            SqlDbType type,
            int size,
            string value)
        {
            cmd.Parameters.Add(name, type, size).Value =
                string.IsNullOrWhiteSpace(value)
                    ? (object)DBNull.Value
                    : value.Trim();
        }

        // Password hashing - same format used by existing accounts
        private string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (var random =
                System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            using (var pbkdf2 =
                new System.Security.Cryptography.Rfc2898DeriveBytes(
                    password, salt, 100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }

        // Verify password
        private bool VerifyPassword(
            string password,
            string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            string[] parts = storedHash.Split(':');

            if (parts.Length != 2)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] expected = Convert.FromBase64String(parts[1]);

                using (var pbkdf2 =
                    new System.Security.Cryptography.Rfc2898DeriveBytes(
                        password, salt, 100000))
                {
                    byte[] actual = pbkdf2.GetBytes(32);

                    if (actual.Length != expected.Length)
                        return false;

                    int difference = 0;

                    for (int i = 0; i < actual.Length; i++)
                        difference |= actual[i] ^ expected[i];

                    return difference == 0;
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }



        // Login for farmers, officers and administrators
        public User Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return null;

            string sql = @"
                SELECT
                    u.UserID,
                    u.Username,
                    u.PasswordHash,
                    u.Email,
                    u.Role,
                    u.IsActive,
                    u.CreatedAt
                FROM Users u
                WHERE u.Email = @Email";

            DataTable dt = db.GetTable(sql, new[]
            {
                new SqlParameter("@Email", email.Trim())
            });

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            if (!Convert.ToBoolean(row["IsActive"]))
                return null;

            if (!VerifyPassword(
                password,
                Convert.ToString(row["PasswordHash"])))
                return null;

            return new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                UserName = Convert.ToString(row["Username"]),
                Email = Convert.ToString(row["Email"]),
                Role = Convert.ToString(row["Role"]),
                IsActive = true,
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }

        // Get farmer profile by user ID
        public Farmer GetFarmerByUserID(int userID)
        {
            string sql = @"
                SELECT FarmerID, UserID, FirstName,
                       LastName, Phone, District
                FROM Farmers
                WHERE UserID = @UserID";

            DataTable dt = db.GetTable(sql, new[]
            {
                new SqlParameter("@UserID", userID)
            });

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new Farmer
            {
                FarmerID = Convert.ToInt32(row["FarmerID"]),
                UserID = Convert.ToInt32(row["UserID"]),
                FirstName = Convert.ToString(row["FirstName"]),
                LastName = row["LastName"] == DBNull.Value
                    ? ""
                    : Convert.ToString(row["LastName"]),
                Phone = row["Phone"] == DBNull.Value
                    ? ""
                    : Convert.ToString(row["Phone"]),
                District = row["District"] == DBNull.Value
                    ? ""
                    : Convert.ToString(row["District"])
            };
        }

        // Create an Admin account
public bool CreateAdminAccount(
    string username,
    string email,
    string password)
{
    if (string.IsNullOrWhiteSpace(username) ||
        string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(password))
    {
        return false;
    }

    if (password.Length < 8)
    {
        return false;
    }

    if (EmailExists(email))
    {
        return false;
    }

    string passwordHash = HashPassword(password);

    string sql = @"
        INSERT INTO Users
        (
            Username,
            PasswordHash,
            Email,
            Role,
            IsActive,
            CreatedAt
        )
        VALUES
        (
            @Username,
            @PasswordHash,
            @Email,
            'Admin',
            1,
            GETDATE()
        )";

    SqlParameter[] parameters =
    {
        new SqlParameter("@Username", username.Trim()),
        new SqlParameter("@PasswordHash", passwordHash),
        new SqlParameter("@Email", email.Trim())
    };

    return db.exeQuery(sql, parameters) > 0;
}

        public string DiagnoseLogin(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
            {
                return "EMPTY_INPUT";
            }

            string sql = @"
        SELECT UserID, PasswordHash, IsActive
        FROM Users
        WHERE Email = @Email";

            DataTable dt = db.GetTable(sql, new[]
            {
        new SqlParameter("@Email", email.Trim())
    });

            if (dt.Rows.Count == 0)
                return "USER_NOT_FOUND";

            DataRow row = dt.Rows[0];

            int userID = Convert.ToInt32(row["UserID"]);

            if (!Convert.ToBoolean(row["IsActive"]))
                return "ACCOUNT_INACTIVE";

            string storedHash = Convert.ToString(row["PasswordHash"]);

            bool passwordMatches = VerifyPassword(password, storedHash);

            if (!passwordMatches)
                return "PASSWORD_MISMATCH | UserID: " + userID;

            return "PASSWORD_MATCH | UserID: " + userID;
        }
    }
}

