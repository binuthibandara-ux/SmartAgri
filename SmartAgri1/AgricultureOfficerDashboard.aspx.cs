using Managers;
using System;
using Business;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SmartAgri1
{
    public partial class AgricultureOfficerDashboard : System.Web.UI.Page
    {
        SmartAgri service = new SmartAgri();
        private readonly OfficerDashboardManager dashboardManager =
       new OfficerDashboardManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Allow only logged-in Agricultural Officers
            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "AgriculturalOfficer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string name = Convert.ToString(Session["FirstName"]);

                if (string.IsNullOrWhiteSpace(name))
                {
                    name = Convert.ToString(Session["UserName"]);
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    name = "Officer";
                }

                lblOfficerName.Text = Server.HtmlEncode(name);
                lblWelcomeName.Text = Server.HtmlEncode(name);
                lblInitial.Text = Server.HtmlEncode(
                    name.Substring(0, 1).ToUpperInvariant());

                lblDate.Text = DateTime.Now.ToString(
                    "dddd, dd MMMM yyyy");

                int officerID = Convert.ToInt32(Session["UserID"]);

                string district =
                    dashboardManager.GetAssignedDistrict(officerID);

                lblDistrict.Text = Server.HtmlEncode(district);

                LoadDashboardCards();
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx");
        }

        private void LoadDashboardCards()
        {
            int officerID = Convert.ToInt32(Session["UserID"]);

            lblAssignedFarmers.Text =
                dashboardManager.GetAssignedFarmers(officerID).ToString();

            lblFarmersMonitored.Text =
                dashboardManager.GetFarmersMonitored(officerID).ToString();

            lblDiseaseReports.Text =
                dashboardManager.GetDiseaseReports(officerID).ToString();

            lblPendingCases.Text =
                dashboardManager.GetPendingCases(officerID).ToString();
        }
    }
    }

    
