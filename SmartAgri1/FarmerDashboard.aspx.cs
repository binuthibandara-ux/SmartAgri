
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;

namespace SmartAgri1
{
    public partial class FarmerDashboard : Page
    {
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
                LoadFarmerDetails();
                LoadDashboardStatistics();
            }
        }

        private void LoadFarmerDetails()
        {
            string firstName = Convert.ToString(Session["FirstName"]);

            if (string.IsNullOrWhiteSpace(firstName))
                firstName = Convert.ToString(Session["UserName"]);

            if (string.IsNullOrWhiteSpace(firstName))
                firstName = "Farmer";

            lblWelcomeName.Text = Server.HtmlEncode(firstName);
            lblTopName.Text = Server.HtmlEncode(firstName);
            lblInitial.Text = Server.HtmlEncode(
                firstName.Substring(0, 1).ToUpper());

            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            lblGreeting.Text = GetGreeting();
        }

        private void LoadDashboardStatistics()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["SmartAgriDB"]
                ?.ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                lblMessageIfAvailable(
                    "Database connection 'SmartAgriDB' was not found.");
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 1. Count farms belonging to this farmer
                    string farmQuery = @"
                SELECT COUNT(*)
                FROM Farms f
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE fr.UserID = @UserID;";

                    using (SqlCommand cmd = new SqlCommand(farmQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        lblFarms.Text = Convert.ToString(cmd.ExecuteScalar());
                    }


                    string cropQuery = @"
    SELECT COUNT(*)
    FROM FieldCrops fc
    INNER JOIN Fields fld
        ON fc.FieldID = fld.FieldID
    INNER JOIN Farms f
        ON fld.FarmID = f.FarmID
    INNER JOIN Farmers fr
        ON f.FarmerID = fr.FarmerID
    WHERE fr.UserID = @UserID;";

                    using (SqlCommand cmd = new SqlCommand(cropQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        lblCrops.Text = Convert.ToString(cmd.ExecuteScalar());
                    }


                    // 3. Count disease detection records for this farmer
                    string scanQuery = @"
                SELECT COUNT(*)
                FROM DiseaseRecords dr
                INNER JOIN FieldCrops fc
                    ON dr.FieldCropID = fc.FieldCropID
                INNER JOIN Fields fld
                    ON fc.FieldID = fld.FieldID
                INNER JOIN Farms f
                    ON fld.FarmID = f.FarmID
                INNER JOIN Farmers fr
                    ON f.FarmerID = fr.FarmerID
                WHERE fr.UserID = @UserID;";

                    using (SqlCommand cmd = new SqlCommand(scanQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        lblScans.Text = Convert.ToString(cmd.ExecuteScalar());
                    }
                

                // 4. Get the latest saved predicted yield for this farmer
                string yieldQuery = @"
    SELECT COALESCE(SUM(yp.PredictedYield), 0)
    FROM YieldPredictions yp
    INNER JOIN FieldCrops fc
        ON yp.FieldCropID = fc.FieldCropID
    INNER JOIN Fields fld
        ON fc.FieldID = fld.FieldID
    INNER JOIN Farms f
        ON fld.FarmID = f.FarmID
    INNER JOIN Farmers fr
        ON f.FarmerID = fr.FarmerID
    WHERE fr.UserID = @UserID;";

                using (SqlCommand cmd = new SqlCommand(yieldQuery, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    decimal totalYield = Convert.ToDecimal(cmd.ExecuteScalar());

                    lblYield.Text = totalYield.ToString("N2") + " kg";
                }
            }
          }

            catch (Exception ex)
            {
                lblFarms.Text = "—";
                lblCrops.Text = "—";
                lblScans.Text = "—";
                lblYield.Text = "—";

                System.Diagnostics.Debug.WriteLine(
                    "Dashboard statistics error: " + ex.ToString());

                lblMessageIfAvailable(
                    "Could not load dashboard data. Check the Visual Studio Output window.");
            }
        }



        private void lblMessageIfAvailable(string message)
        {
            // The current dashboard markup has no message label.
            // This method is a placeholder for adding one later.
            System.Diagnostics.Debug.WriteLine(message);
        }

        private string GetGreeting()
        {
            int hour = DateTime.Now.Hour;

            if (hour < 12)
                return "Good Morning";

            if (hour < 17)
                return "Good Afternoon";

            return "Good Evening";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}
