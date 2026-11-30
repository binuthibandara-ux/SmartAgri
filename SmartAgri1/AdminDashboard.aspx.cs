using Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SmartAgri1
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        SmartAgri servvice = new SmartAgri();
        protected void Page_Load(object sender, EventArgs e)
        {
            // Only logged-in admins may open this page
            if (Session["UserID"] == null || (string)Session["Role"] != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string name = Session["FirstName"] as string;

                if (string.IsNullOrEmpty(name))
                    name = Session["UserName"] as string ?? "Admin";

                lblWelcomeName.Text = Server.HtmlEncode(name);
                lblTopName.Text = Server.HtmlEncode(name);
                lblInitial.Text = name.Substring(0, 1).ToUpper();

                lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
                lblGreeting.Text = GetGreeting();

                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                // Call the web method
                AdminDashboardResponses response =
                    servvice.GetAdminDashboardData();

                if (response != null && response.Success)
                {
                    // Display dashboard statistics
                    lblTotalFarmers.Text =
                        response.TotalFarmers.ToString();

                    lblTotalFarms.Text =
                        response.TotalFarms.ToString();

                    lblAIPredictions.Text =
                        response.TotalAIPredictions.ToString();

                    lblActiveUsers.Text =
                        response.ActiveUsers.ToString();

                    // Display recent users
                    DataTable dt = response.RecentUsers;

                    lblNoUsers.Visible =
                        dt == null || dt.Rows.Count == 0;

                    rptRecentUsers.Visible =
                        dt != null && dt.Rows.Count > 0;

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        rptRecentUsers.DataSource = dt;
                        rptRecentUsers.DataBind();
                    }
                }
                else
                {
                    lblTotalFarmers.Text = "0";
                    lblTotalFarms.Text = "0";
                    lblAIPredictions.Text = "0";
                    lblActiveUsers.Text = "0";

                    lblNoUsers.Visible = true;

                    string message = response?.Message
                        ?? "Unable to load dashboard data.";

                    // Optional: display the message in a Label
                    // such as lblError, if you have one.
                }
            }
            catch (Exception)
            {
                lblTotalFarmers.Text = "0";
                lblTotalFarms.Text = "0";
                lblAIPredictions.Text = "0";
                lblActiveUsers.Text = "0";

                lblNoUsers.Visible = true;

                // Log the exception while debugging.
            }
        }


        private string GetGreeting()
        {
            int hour = DateTime.Now.Hour;

            if (hour < 12) return "Good Morning";
            if (hour < 17) return "Good Afternoon";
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
    