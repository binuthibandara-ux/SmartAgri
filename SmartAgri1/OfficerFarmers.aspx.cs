
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Managers;
using System.Globalization;

namespace SmartAgri1
{
    public partial class OfficerFarmers : System.Web.UI.Page
    {
        private readonly OfficerFarmerManager manager =
            new OfficerFarmerManager();

        private int CurrentOfficerID
        {
            get
            {
                return Convert.ToInt32(Session["UserID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "AgriculturalOfficer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadFarmers();
                LoadSummary();
                txtMonitoringDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }

            else if (ViewState["SelectedFarmerID"] != null)
            {
                pnlMonitoring.Visible = true;
            }
        }

        private void LoadFarmers()
        {
            DataTable farmers =
                manager.GetAssignedFarmers(CurrentOfficerID);

            gvFarmers.DataSource = farmers;
            gvFarmers.DataBind();
        }

        private void LoadSummary()
        {
            lblTotalFarmers.Text =
                manager.GetTotalFarmers(CurrentOfficerID).ToString();

            lblTotalFarms.Text =
                manager.GetTotalFarms(CurrentOfficerID).ToString();
        }

        protected void gvFarmers_SelectedIndexChanged(
      object sender, EventArgs e)
        {
            int farmerID = Convert.ToInt32(
                gvFarmers.SelectedDataKey.Value);

            ViewState["SelectedFarmerID"] = farmerID;

            string farmerName =
                HttpUtility.HtmlEncode(
                    gvFarmers.SelectedRow.Cells[1].Text);

            lblSelectedFarmer.Text =
                "Selected Farmer: " + farmerName;

            DataTable farms =
                manager.GetFarmerFarms(farmerID, CurrentOfficerID);

            gvFarms.DataSource = farms;
            gvFarms.DataBind();

            // Show the monitoring form after selecting a farmer
            pnlMonitoring.Visible = true;

            lblMonitoringMessage.Text = "";
        }

        protected void btnSaveMonitoring_Click(
    object sender, EventArgs e)
        {
            if (ViewState["SelectedFarmerID"] == null)
            {
                lblMonitoringMessage.Text =
                    "Please select a farmer first.";

                lblMonitoringMessage.CssClass =
                    "d-block mt-3 text-danger";

                return;
            }

            int farmerID =
                Convert.ToInt32(ViewState["SelectedFarmerID"]);

            DateTime monitoringDate;

            if (!DateTime.TryParseExact(
                txtMonitoringDate.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out monitoringDate))
            {
                lblMonitoringMessage.Text =
                    "Please select a valid monitoring date.";

                lblMonitoringMessage.CssClass =
                    "d-block mt-3 text-danger";

                return;
            }

            if (string.IsNullOrWhiteSpace(
                ddlCropHealthStatus.SelectedValue))
            {
                lblMonitoringMessage.Text =
                    "Please select the crop health status.";

                lblMonitoringMessage.CssClass =
                    "d-block mt-3 text-danger";

                return;
            }

            bool saved = manager.RecordMonitoring(
                CurrentOfficerID,
                farmerID,
                monitoringDate,
                ddlCropHealthStatus.SelectedValue,
                txtMonitoringNotes.Text.Trim(),
                chkFollowUp.Checked
            );

            if (saved)
            {
                lblMonitoringMessage.Text =
                    "Monitoring record saved successfully!";

                lblMonitoringMessage.CssClass =
                    "d-block mt-3 text-success";

                txtMonitoringNotes.Text = "";
                ddlCropHealthStatus.SelectedIndex = 0;
                chkFollowUp.Checked = false;
                txtMonitoringDate.Text =
                    DateTime.Today.ToString("yyyy-MM-dd");
            }
            else
            {
                lblMonitoringMessage.Text =
                    "Unable to save the record. Please check the farmer assignment.";

                lblMonitoringMessage.CssClass =
                    "d-block mt-3 text-danger";
            }
        }
    }
}
