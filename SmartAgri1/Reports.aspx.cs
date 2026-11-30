
using Business;
using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace SmartAgri1
{
    public partial class Reports : System.Web.UI.Page
    {
        private readonly ReportManager reportManager =
            new ReportManager();

        private int CurrentUserID
        {
            get
            {
                return Convert.ToInt32(Session["UserID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "Farmer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadFilters();
                LoadReports();
            }
        }

        // LOAD FARM AND CROP FILTERS
        private void LoadFilters()
        {
            try
            {
                DataTable farms =
                    reportManager.GetFarms(CurrentUserID);

                ddlFarm.Items.Clear();
                ddlFarm.DataSource = farms;
                ddlFarm.DataTextField = "FarmName";
                ddlFarm.DataValueField = "FarmID";
                ddlFarm.DataBind();

                ddlFarm.Items.Insert(
                    0, new ListItem("All Farms", "0"));

                DataTable crops =
                    reportManager.GetCrops(CurrentUserID);

                ddlCrop.Items.Clear();
                ddlCrop.DataSource = crops;
                ddlCrop.DataTextField = "CropName";
                ddlCrop.DataValueField = "CropID";
                ddlCrop.DataBind();

                ddlCrop.Items.Insert(
                    0, new ListItem("All Crops", "0"));
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to load filters: " + ex.Message);
            }
        }

        // GET FROM DATE
        private DateTime? GetFromDate()
        {
            if (string.IsNullOrWhiteSpace(txtFromDate.Text))
                return null;

            DateTime date;

            if (DateTime.TryParseExact(
                txtFromDate.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
            {
                return date.Date;
            }

            throw new Exception("Invalid From Date.");
        }

        // GET TO DATE
        private DateTime? GetToDate()
        {
            if (string.IsNullOrWhiteSpace(txtToDate.Text))
                return null;

            DateTime date;

            if (DateTime.TryParseExact(
                txtToDate.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
            {
                return date.Date;
            }

            throw new Exception("Invalid To Date.");
        }

        // GET FARM ID
        private int? GetFarmID()
        {
            int farmID;

            if (int.TryParse(
                ddlFarm.SelectedValue, out farmID) &&
                farmID > 0)
            {
                return farmID;
            }

            return null;
        }

        // GET CROP ID
        private int? GetCropID()
        {
            int cropID;

            if (int.TryParse(
                ddlCrop.SelectedValue, out cropID) &&
                cropID > 0)
            {
                return cropID;
            }

            return null;
        }

        // LOAD REPORTS
        private void LoadReports()
        {
            try
            {
                DateTime? fromDate = GetFromDate();
                DateTime? toDate = GetToDate();

                if (fromDate.HasValue &&
                    toDate.HasValue &&
                    fromDate.Value.Date > toDate.Value.Date)
                {
                    gvCropHistory.DataSource = null;
                    gvCropHistory.DataBind();

                    lblTotalRecommendations.Text = "0";
                    lblDifferentCrops.Text = "0";
                    lblAverageConfidence.Text = "0.00%";

                    ShowMessage(
                        "From Date cannot be later than To Date.");

                    RenderCharts(new DataTable());
                    return;
                }

                int? farmID = GetFarmID();
                int? cropID = GetCropID();

                DataTable history =
                    reportManager.GetCropRecommendationHistory(
                        CurrentUserID,
                        fromDate,
                        toDate,
                        farmID,
                        cropID);

                gvCropHistory.DataSource = history;
                gvCropHistory.DataBind();

                // UPDATE SUMMARY AND GRAPHS
                UpdateSummary(history);
                RenderCharts(history);

                if (history.Rows.Count == 0)
                {
                    ShowMessage(
                        "No crop recommendation records found.");
                }
                else
                {
                    ShowMessage("");
                }
            }
            catch (Exception ex)
            {
                gvCropHistory.DataSource = null;
                gvCropHistory.DataBind();

                lblTotalRecommendations.Text = "0";
                lblDifferentCrops.Text = "0";
                lblAverageConfidence.Text = "0.00%";

                RenderCharts(new DataTable());

                ShowMessage(
                    "Unable to load reports: " + ex.Message);
            }
        }

        // UPDATE SUMMARY CARDS
        private void UpdateSummary(DataTable history)
        {
            lblTotalRecommendations.Text =
                history.Rows.Count.ToString("N0");

            HashSet<string> differentCrops =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            decimal totalConfidence = 0;
            int confidenceCount = 0;

            foreach (DataRow row in history.Rows)
            {
                string crop =
                    Convert.ToString(row["RecommendedCrop"]);

                if (!string.IsNullOrWhiteSpace(crop))
                    differentCrops.Add(crop);

                if (row["ConfidenceScore"] != DBNull.Value)
                {
                    decimal confidence =
                        Convert.ToDecimal(
                            row["ConfidenceScore"]);

                    totalConfidence += confidence;
                    confidenceCount++;
                }
            }

            lblDifferentCrops.Text =
                differentCrops.Count.ToString("N0");

            decimal averageConfidence =
                confidenceCount > 0
                ? totalConfidence / confidenceCount
                : 0;

            lblAverageConfidence.Text =
                averageConfidence.ToString("N2") + "%";
        }

        // PREPARE AND RENDER CHART DATA
        private void RenderCharts(DataTable history)
        {
            Dictionary<string, int> cropCounts =
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase);

            SortedDictionary<DateTime, int> monthlyCounts =
                new SortedDictionary<DateTime, int>();

            int highConfidence = 0;
            int mediumConfidence = 0;
            int lowConfidence = 0;

            foreach (DataRow row in history.Rows)
            {
                // CROP DISTRIBUTION
                string crop =
                    Convert.ToString(row["RecommendedCrop"]);

                if (!string.IsNullOrWhiteSpace(crop))
                {
                    if (cropCounts.ContainsKey(crop))
                        cropCounts[crop]++;
                    else
                        cropCounts.Add(crop, 1);
                }

                // MONTHLY RECOMMENDATION TREND
                if (row["CreatedAt"] != DBNull.Value)
                {
                    DateTime createdAt =
                        Convert.ToDateTime(row["CreatedAt"]);

                    DateTime month =
                        new DateTime(
                            createdAt.Year,
                            createdAt.Month,
                            1);

                    if (monthlyCounts.ContainsKey(month))
                        monthlyCounts[month]++;
                    else
                        monthlyCounts.Add(month, 1);
                }

                // CONFIDENCE DISTRIBUTION
                if (row["ConfidenceScore"] != DBNull.Value)
                {
                    decimal confidence =
                        Convert.ToDecimal(
                            row["ConfidenceScore"]);

                    if (confidence >= 80)
                        highConfidence++;

                    else if (confidence >= 60)
                        mediumConfidence++;

                    else
                        lowConfidence++;
                }
            }

            // ORDER CROPS BY RECOMMENDATION COUNT
            List<KeyValuePair<string, int>> cropList =
                new List<KeyValuePair<string, int>>(
                    cropCounts);

            cropList.Sort(
                delegate (
                    KeyValuePair<string, int> a,
                    KeyValuePair<string, int> b)
                {
                    return b.Value.CompareTo(a.Value);
                });

            List<string> cropLabels =
                new List<string>();

            List<int> cropValues =
                new List<int>();

            foreach (KeyValuePair<string, int> item in cropList)
            {
                cropLabels.Add(item.Key);
                cropValues.Add(item.Value);
            }

            // CONFIDENCE VALUES
            List<int> confidenceValues =
                new List<int>
                {
                    highConfidence,
                    mediumConfidence,
                    lowConfidence
                };

            // MONTHLY TREND VALUES
            List<string> monthLabels =
                new List<string>();

            List<int> monthValues =
                new List<int>();

            foreach (
                KeyValuePair<DateTime, int> item
                in monthlyCounts)
            {
                monthLabels.Add(
                    item.Key.ToString("MMM yyyy"));

                monthValues.Add(item.Value);
            }

            // CONVERT TO JSON
            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            string cropLabelsJson =
                serializer.Serialize(cropLabels);

            string cropValuesJson =
                serializer.Serialize(cropValues);

            string confidenceValuesJson =
                serializer.Serialize(confidenceValues);

            string monthLabelsJson =
                serializer.Serialize(monthLabels);

            string monthValuesJson =
                serializer.Serialize(monthValues);

            // PREVENT CLOSING SCRIPT SEQUENCES
            cropLabelsJson =
                cropLabelsJson.Replace("</", "<\\/");

            monthLabelsJson =
                monthLabelsJson.Replace("</", "<\\/");

            string script =
                "renderFarmerCharts(" +
                cropLabelsJson + "," +
                cropValuesJson + "," +
                confidenceValuesJson + "," +
                monthLabelsJson + "," +
                monthValuesJson +
                ");";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "FarmerReportCharts",
                script,
                true);
        }

        // APPLY FILTERS
        protected void btnApplyFilters_Click(
            object sender, EventArgs e)
        {
            LoadReports();
        }

        // RESET FILTERS
        protected void btnResetFilters_Click(
            object sender, EventArgs e)
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";

            if (ddlFarm.Items.Count > 0)
                ddlFarm.SelectedIndex = 0;

            if (ddlCrop.Items.Count > 0)
                ddlCrop.SelectedIndex = 0;

            LoadReports();
        }

        // EXPORT CSV
        protected void btnExportCSV_Click(
            object sender, EventArgs e)
        {
            try
            {
                DateTime? fromDate = GetFromDate();
                DateTime? toDate = GetToDate();

                if (fromDate.HasValue &&
                    toDate.HasValue &&
                    fromDate.Value.Date > toDate.Value.Date)
                {
                    ShowMessage(
                        "From Date cannot be later than To Date.");

                    return;
                }

                DataTable history =
                    reportManager.GetCropRecommendationHistory(
                        CurrentUserID,
                        fromDate,
                        toDate,
                        GetFarmID(),
                        GetCropID());

                StringBuilder csv = new StringBuilder();

                for (int i = 0; i < history.Columns.Count; i++)
                {
                    csv.Append(
                        EscapeCSV(
                            history.Columns[i].ColumnName));

                    if (i < history.Columns.Count - 1)
                        csv.Append(",");
                }

                csv.AppendLine();

                foreach (DataRow row in history.Rows)
                {
                    for (int i = 0; i < history.Columns.Count; i++)
                    {
                        string value =
                            row[i] == DBNull.Value
                            ? ""
                            : Convert.ToString(
                                row[i],
                                CultureInfo.InvariantCulture);

                        csv.Append(EscapeCSV(value));

                        if (i < history.Columns.Count - 1)
                            csv.Append(",");
                    }

                    csv.AppendLine();
                }

                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "text/csv";
                Response.ContentEncoding = Encoding.UTF8;

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment; filename=Crop_Recommendation_History.csv");

                Response.BinaryWrite(
                    Encoding.UTF8.GetPreamble());

                Response.Write(csv.ToString());
                Response.Flush();

                HttpContext.Current.ApplicationInstance
                    .CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "CSV export failed: " + ex.Message);
            }
        }

        // ESCAPE CSV VALUES
        private string EscapeCSV(string value)
        {
            if (value == null)
                return "";

            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }

        // DISPLAY STATUS MESSAGE
        private void ShowMessage(string message)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);
        }
    }
}
