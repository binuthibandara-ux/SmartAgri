
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Net.Mail;
using System.Web.UI;

namespace SmartAgri1
{
    public partial class Profile : Page
    {
        private string ConnectionString
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["SmartAgriDB"]
                    .ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Farmer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            string query = @"
                SELECT
                    u.Username,
                    u.Email,
                    f.FirstName,
                    f.LastName,
                    f.Phone,
                    f.District
                FROM Users u
                INNER JOIN Farmers f
                    ON u.UserID = f.UserID
                WHERE u.UserID = @UserID
                AND u.Role = 'Farmer'
                AND u.IsActive = 1";

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value =
                        userID;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtUsername.Text =
                                Convert.ToString(reader["Username"]);

                            txtEmail.Text =
                                Convert.ToString(reader["Email"]);

                            txtFirstName.Text =
                                Convert.ToString(reader["FirstName"]);

                            txtLastName.Text =
                                Convert.ToString(reader["LastName"]);

                            txtPhone.Text =
                                Convert.ToString(reader["Phone"]);

                            txtDistrict.Text =
                                Convert.ToString(reader["District"]);
                        }
                        else
                        {
                            ShowMessage(
                                "Farmer profile was not found.", false);
                        }
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowMessage(
                    "Email, first name and last name are required.",
                    false);
                return;
            }

            try
            {
                MailAddress email =
                    new MailAddress(txtEmail.Text.Trim());
            }
            catch
            {
                ShowMessage(
                    "Please enter a valid email address.", false);
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction())
                {
                    try
                    {
                        string userQuery = @"
                            UPDATE Users
                            SET Email = @Email
                            WHERE UserID = @UserID
                            AND Role = 'Farmer'
                            AND IsActive = 1";

                        using (SqlCommand cmd =
                            new SqlCommand(userQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@Email",
                                SqlDbType.VarChar, 100).Value =
                                txtEmail.Text.Trim();

                            cmd.Parameters.Add("@UserID",
                                SqlDbType.Int).Value = userID;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new Exception(
                                    "User account could not be updated.");
                            }
                        }

                        string farmerQuery = @"
                            UPDATE Farmers
                            SET FirstName = @FirstName,
                                LastName = @LastName,
                                Phone = @Phone,
                                District = @District
                            WHERE UserID = @UserID";

                        using (SqlCommand cmd =
                            new SqlCommand(farmerQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@FirstName",
                                SqlDbType.VarChar, 50).Value =
                                txtFirstName.Text.Trim();

                            cmd.Parameters.Add("@LastName",
                                SqlDbType.VarChar, 50).Value =
                                txtLastName.Text.Trim();

                            AddNullableParameter(
                                cmd, "@Phone", 20, txtPhone.Text);

                            AddNullableParameter(
                                cmd, "@District", 50, txtDistrict.Text);

                            cmd.Parameters.Add("@UserID",
                                SqlDbType.Int).Value = userID;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new Exception(
                                    "Farmer details could not be updated.");
                            }
                        }

                        transaction.Commit();

                        Session["FirstName"] =
                            txtFirstName.Text.Trim();

                        ShowMessage(
                            "Profile updated successfully!", true);

                        LoadProfile();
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
            int size,
            string value)
        {
            cmd.Parameters.Add(name, SqlDbType.VarChar, size).Value =
                string.IsNullOrWhiteSpace(value)
                    ? (object)DBNull.Value
                    : value.Trim();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            string query = @"
                UPDATE Users
                SET IsActive = 0
                WHERE UserID = @UserID
                AND Role = 'Farmer'
                AND IsActive = 1";

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@UserID",
                        SqlDbType.Int).Value = userID;

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result == 1)
                    {
                        Session.Clear();
                        Session.Abandon();

                        Response.Redirect("Login.aspx");
                    }
                    else
                    {
                        ShowMessage(
                            "Could not deactivate your profile.", false);
                    }
                }
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.ForeColor = success
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;
        }
    }
}
