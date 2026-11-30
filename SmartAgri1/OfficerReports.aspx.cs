
using System;
using System.Data;
using System.Globalization;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using Managers;

namespace SmartAgri1
{
    public partial class OfficerReports : Page
    {
        private readonly OfficerReportManager reportManager =
            new OfficerReportManager();

        private int CurrentOfficerID
        {
            get
            {
                return Session["UserID"] == null
                    ? 0
                    : Convert.ToInt32(Session["UserID"]);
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
                try
                {
                    SetDefaultDates();
                    LoadDistricts();
                    LoadReport();
                }
                catch (Exception ex)
                {
                    lblMessage.Text =
                        "Unable to load the report: " + ex.Message;
                }
            }
        }

        private void SetDefaultDates()
        {
            DateTime today = DateTime.Today;

            txtStartDate.Text = new DateTime(
                today.Year, 1, 1
            ).ToString("yyyy-MM-dd");

            txtEndDate.Text = today.ToString("yyyy-MM-dd");
        }

        private void LoadDistricts()
        {
            DataTable districts =
                reportManager.GetDistricts(CurrentOfficerID);

            ddlDistrict.DataSource = districts;
            ddlDistrict.DataTextField = "District";
            ddlDistrict.DataValueField = "District";
            ddlDistrict.DataBind();

            ddlDistrict.Items.Insert(
                0,
                new ListItem("All assigned districts", "")
            );
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            try
            {
                LoadReport();
            }
            catch (Exception ex)
            {
                lblMessage.Text =
                    "Error generating report: " + ex.Message;
            }
        }

        private void LoadReport()
        {
            DateTime startDate;
            DateTime endDate;

            if (!DateTime.TryParseExact(
                txtStartDate.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out startDate))
            {
                lblMessage.Text = "Please select a valid start date.";
                return;
            }

            if (!DateTime.TryParseExact(
                txtEndDate.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out endDate))
            {
                lblMessage.Text = "Please select a valid end date.";
                return;
            }

            if (startDate > endDate)
            {
                lblMessage.Text =
                    "Start date cannot be later than end date.";
                return;
            }

            string district = ddlDistrict.SelectedValue;

            lblSelectedDistrict.Text =
                string.IsNullOrWhiteSpace(district)
                ? "All assigned districts"
                : district;

            lblReportPeriod.Text =
                startDate.ToString("dd MMM yyyy") +
                " - " +
                endDate.ToString("dd MMM yyyy");

            // SUMMARY CARDS
            DataTable summary = reportManager.GetSummary(
                CurrentOfficerID,
                district,
                startDate,
                endDate
            );

            if (summary.Rows.Count > 0)
            {
                DataRow row = summary.Rows[0];

                lblFarmers.Text =
                    GetNumber(row, "TotalFarmers");

                lblFarms.Text =
                    GetNumber(row, "TotalFarms");

                lblFields.Text =
                    GetNumber(row, "TotalFields");

                decimal area = GetDecimal(
                    row, "TotalCultivatedArea");

                lblArea.Text = area.ToString("N2");

                lblDiseaseReports.Text =
                    GetNumber(row, "TotalDiseaseReports");

                lblDiseaseFollowUps.Text =
                    GetNumber(row, "FollowUpCases");

                lblMonitoring.Text =
                    GetNumber(row, "MonitoringRecords");

                lblMonitoringFollowUps.Text =
                    GetNumber(row, "MonitoringFollowUps");
            }

            // CROP DISTRIBUTION
            DataTable cropData =
                reportManager.GetCropDistribution(
                    CurrentOfficerID,
                    district
                );

            gvCropDistribution.DataSource = cropData;
            gvCropDistribution.DataBind();

            // DISEASE SUMMARY
            DataTable diseaseData =
                reportManager.GetDiseaseSummary(
                    CurrentOfficerID,
                    district,
                    startDate,
                    endDate
                );

            gvDiseaseSummary.DataSource = diseaseData;
            gvDiseaseSummary.DataBind();

            // UPDATE CHARTS
            RenderCharts(cropData, diseaseData);
        }

        // Prepare database data for Chart.js
        private void RenderCharts(
            DataTable cropData,
            DataTable diseaseData)
        {
            List<string> cropLabels = new List<string>();
            List<int> cropValues = new List<int>();

            foreach (DataRow row in cropData.Rows)
            {
                cropLabels.Add(
                    Convert.ToString(row["CropName"])
                );

                cropValues.Add(
                    Convert.ToInt32(row["FieldCount"])
                );
            }

            List<string> diseaseLabels = new List<string>();
            List<int> diseaseValues = new List<int>();
            List<int> followUpValues = new List<int>();

            foreach (DataRow row in diseaseData.Rows)
            {
                diseaseLabels.Add(
                    Convert.ToString(row["DiseaseName"])
                );

                diseaseValues.Add(
                    Convert.ToInt32(row["TotalCases"])
                );

                followUpValues.Add(
                    Convert.ToInt32(row["FollowUpCases"])
                );
            }

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            string cropLabelsJson =
                serializer.Serialize(cropLabels);

            string cropValuesJson =
                serializer.Serialize(cropValues);

            string diseaseLabelsJson =
                serializer.Serialize(diseaseLabels);

            string diseaseValuesJson =
                serializer.Serialize(diseaseValues);

            string followUpValuesJson =
                serializer.Serialize(followUpValues);

            // Protect the script from closing-tag sequences
            cropLabelsJson = cropLabelsJson.Replace("</", "<\\/");
            diseaseLabelsJson = diseaseLabelsJson.Replace("</", "<\\/");

            string script =
                "renderOfficerCharts(" +
                cropLabelsJson + "," +
                cropValuesJson + "," +
                diseaseLabelsJson + "," +
                diseaseValuesJson + "," +
                followUpValuesJson +
                ");";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "OfficerReportCharts",
                script,
                true
            );
        }

        private string GetNumber(DataRow row, string column)
        {
            if (row[column] == DBNull.Value)
                return "0";

            return Convert.ToInt32(row[column])
                .ToString("N0");
        }

        private decimal GetDecimal(DataRow row, string column)
        {
            if (row[column] == DBNull.Value)
                return 0;

            return Convert.ToDecimal(row[column]);
        }
    }
}
