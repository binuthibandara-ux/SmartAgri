
using System;
using System.Globalization;
using System.Data;
using System.Web.UI;
using Managers;

namespace SmartAgri1
{
    public partial class AIActivity : Page
    {
        private readonly AIActivityManager manager = new AIActivityManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadActivities();
            }
        }

        private void LoadActivities()
        {
            try
            {
                string search = txtSearch.Text.Trim();

                DateTime? fromDate = null;
                DateTime? toDate = null;

                if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
                {
                    DateTime parsedDate;

                    if (!DateTime.TryParseExact(
                        txtFromDate.Text,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out parsedDate))
                    {
                        ShowMessage("Please enter a valid From date.");
                        return;
                    }

                    fromDate = parsedDate.Date;
                }

                if (!string.IsNullOrWhiteSpace(txtToDate.Text))
                {
                    DateTime parsedDate;

                    if (!DateTime.TryParseExact(
                        txtToDate.Text,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out parsedDate))
                    {
                        ShowMessage("Please enter a valid To date.");
                        return;
                    }

                    toDate = parsedDate.Date;
                }

                if (fromDate.HasValue && toDate.HasValue &&
                    fromDate.Value.Date > toDate.Value.Date)
                {
                    ShowMessage("From date cannot be later than To date.");
                    return;
                }

                DataTable cropData = manager.GetCropRecommendations(
                    search, fromDate, toDate);

                DataTable yieldData = manager.GetYieldPredictions(
                    search, fromDate, toDate);

                DataTable diseaseData = manager.GetDiseaseRecords(
                    search, fromDate, toDate);

                gvCropRecommendations.DataSource = cropData;
                gvCropRecommendations.DataBind();

                gvYieldPredictions.DataSource = yieldData;
                gvYieldPredictions.DataBind();

                gvDiseaseRecords.DataSource = diseaseData;
                gvDiseaseRecords.DataBind();

                int cropCount = manager.GetCropRecommendationCount();
                int yieldCount = manager.GetYieldPredictionCount();
                int diseaseCount = manager.GetDiseaseDetectionCount();

                lblCropCount.Text = cropCount.ToString();
                lblYieldCount.Text = yieldCount.ToString();
                lblDiseaseCount.Text = diseaseCount.ToString();

                lblTotalActivities.Text =
                    (cropCount + yieldCount + diseaseCount).ToString();

                lblMessage.Text = "";
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load AI activities: " + ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadActivities();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";

            lblMessage.Text = "";

            LoadActivities();
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
        }
    }
}
