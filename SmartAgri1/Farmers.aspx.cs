
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Managers;

namespace SmartAgri1
{
    public partial class Farmers : System.Web.UI.Page
    {
        private readonly AdminFarmerManager manager =
            new AdminFarmerManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Allow only Admin users.
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadSummary();
                LoadFarmers();
            }
        }

        // Load summary card values.
        private void LoadSummary()
        {
            lblTotalFarmers.Text =
                manager.GetTotalFarmers().ToString();

            lblTotalFarms.Text =
                manager.GetTotalFarms().ToString();

            lblTotalFields.Text =
                manager.GetTotalFields().ToString();

            lblTotalDistricts.Text =
                manager.GetTotalDistricts().ToString();
        }

        // Load farmer records into GridView.
        private void LoadFarmers()
        {
            DataTable dt = manager.GetFarmers(txtSearch.Text.Trim());

            gvFarmers.DataSource = dt;
            gvFarmers.DataBind();
        }

        // Search button.
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadFarmers();
        }

        // Clear search.
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";

            LoadFarmers();
        }

        // Handle View Profile button.
        protected void gvFarmers_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewProfile")
            {
                int farmerID;

                if (int.TryParse(e.CommandArgument.ToString(), out farmerID))
                {
                    Session["SelectedFarmerID"] = farmerID;

                    // Profile details will be displayed in the next step.
                    Response.Redirect("FarmerProfile.aspx");
                }
            }
        }
    }
}
