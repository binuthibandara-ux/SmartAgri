
using System;
using System.Data;
using System.Web.UI;
using Managers;

namespace SmartAgri1
{
    public partial class FarmerProfile : Page
    {
        private readonly AdminFarmerManager manager =
            new AdminFarmerManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check admin authorization
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                !string.Equals(
                    Session["Role"].ToString(),
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Check whether a farmer was selected
            if (Session["SelectedFarmerID"] == null)
            {
                Response.Redirect("Farmers.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadFarmerProfile();
            }
        }

        private void LoadFarmerProfile()
        {
            int farmerID;

            if (!int.TryParse(
                Session["SelectedFarmerID"].ToString(),
                out farmerID))
            {
                ShowError("Invalid farmer ID.");
                return;
            }

            // Load personal information
            DataTable profile = manager.GetFarmerProfile(farmerID);

            if (profile == null || profile.Rows.Count == 0)
            {
                ShowError("Farmer profile could not be found.");
                return;
            }

            DataRow row = profile.Rows[0];

            lblFarmerID.Text = row["FarmerID"].ToString();

            lblFirstName.Text = SafeValue(row["FirstName"]);
            lblLastName.Text = SafeValue(row["LastName"]);

            lblFarmerName.Text =
                (SafeValue(row["FirstName"]) + " " +
                 SafeValue(row["LastName"])).Trim();

            lblEmail.Text = SafeValue(row["Email"]);
            lblPhone.Text = SafeValue(row["Phone"]);
            lblDistrict.Text = SafeValue(row["District"]);
            lblUsername.Text = SafeValue(row["Username"]);

            lblCreatedAt.Text =
                FormatDate(row["CreatedAt"]);

            lblAccountCreatedAt.Text =
                FormatDate(row["AccountCreatedAt"]);

            // Load the farmer's farms
            DataTable farms = manager.GetFarmerFarms(farmerID);

            gvFarms.DataSource = farms;
            gvFarms.DataBind();

            lblTotalFarms.Text = farms.Rows.Count.ToString();

            // Load the farmer's fields
            DataTable fields = manager.GetFarmerFields(farmerID);

            gvFields.DataSource = fields;
            gvFields.DataBind();

            lblTotalFields.Text = fields.Rows.Count.ToString();
        }

        private string SafeValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return "Not provided";

            string result = value.ToString().Trim();

            return string.IsNullOrEmpty(result)
                ? "Not provided"
                : result;
        }

        private string FormatDate(object value)
        {
            if (value == null || value == DBNull.Value)
                return "Not available";

            DateTime date;

            if (DateTime.TryParse(value.ToString(), out date))
                return date.ToString("dd MMM yyyy");

            return "Not available";
        }

        private void ShowError(string message)
        {
            pnlProfile.Visible = false;
            lblError.Visible = true;
            lblError.Text = message;
        }
    }
}
