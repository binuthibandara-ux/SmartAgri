
using Managers;
using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace SmartAgri1
{
    public partial class AdminReports : System.Web.UI.Page
    {
        private readonly AdminReportManager reportManager =
            new AdminReportManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check Admin access
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblReportDate.Text =
                    DateTime.Now.ToString("dd MMMM yyyy, hh:mm tt");

                LoadStatistics();

                LoadDistrictReport();

                LoadCharts();
            }
        }

        // ==========================================
        // 1. LOAD SYSTEM STATISTICS
        // ==========================================

        private void LoadStatistics()
        {
            DataTable dt =
                reportManager.GetSystemStatistics();

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            lblTotalUsers.Text = row["TotalUsers"].ToString();

            lblTotalFarmers.Text = row["TotalFarmers"].ToString();

            lblTotalOfficers.Text = row["TotalOfficers"].ToString();

            lblTotalFarms.Text = row["TotalFarms"].ToString();

            lblTotalFields.Text = row["TotalFields"].ToString();

            lblTotalCrops.Text = row["TotalCrops"].ToString();

            lblTotalDistricts.Text = row["TotalDistricts"].ToString();

            lblCropRecommendations.Text =
                row["CropRecommendations"].ToString();

            lblDiseaseRecords.Text =
                row["DiseaseRecords"].ToString();

            lblYieldPredictions.Text =
                row["YieldPredictions"].ToString();

            
        }

        // ==========================================
        // 2. LOAD DISTRICT REPORT
        // ==========================================

        private void LoadDistrictReport()
        {
            DataTable dt =
                reportManager.GetDistrictReport();

            gvDistrictReport.DataSource = dt;

            gvDistrictReport.DataBind();
        }

        // ==========================================
        // 3. LOAD ALL CHARTS
        // ==========================================

        private void LoadCharts()
        {
            DataTable districtData =
                reportManager.GetDistrictReport();

            DataTable monthlyData =
                reportManager.GetMonthlyUserRegistrations();

            DataTable aiData =
                reportManager.GetAIUsageReport();


            // District chart data

            List<string> districts = new List<string>();

            List<int> farmerCounts = new List<int>();

            List<int> farmCounts = new List<int>();

            foreach (DataRow row in districtData.Rows)
            {
                districts.Add(row["District"].ToString());

                farmerCounts.Add(
                    Convert.ToInt32(row["TotalFarmers"]));

                farmCounts.Add(
                    Convert.ToInt32(row["TotalFarms"]));
            }


            // Monthly registration chart data

            List<string> months = new List<string>();

            List<int> monthlyUsers = new List<int>();

            foreach (DataRow row in monthlyData.Rows)
            {
                months.Add(row["MonthLabel"].ToString());

                monthlyUsers.Add(
                    Convert.ToInt32(row["TotalUsers"]));
            }


            // AI usage chart data

            List<int> aiCounts = new List<int>();

            if (aiData.Rows.Count > 0)
            {
                DataRow row = aiData.Rows[0];

                aiCounts.Add(
                    Convert.ToInt32(row["CropRecommendations"]));

                aiCounts.Add(
                    Convert.ToInt32(row["DiseaseDetections"]));

                aiCounts.Add(
                    Convert.ToInt32(row["YieldPredictions"]));
            }


            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            string districtJson =
                serializer.Serialize(districts);

            string farmerJson =
                serializer.Serialize(farmerCounts);

            string farmJson =
                serializer.Serialize(farmCounts);

            string monthJson =
                serializer.Serialize(months);

            string monthlyUserJson =
                serializer.Serialize(monthlyUsers);

            string aiJson =
                serializer.Serialize(aiCounts);


            string script = @"

                // ==================================
                // FARMERS BY DISTRICT
                // ==================================

                new Chart(
                    document.getElementById('farmersChart'),
                    {
                        type: 'bar',

                        data: {
                            labels: " + districtJson + @",

                            datasets: [{
                                label: 'Total Farmers',

                                data: " + farmerJson + @",

                                backgroundColor: '#23834a',

                                borderRadius: 6
                            }]
                        },

                        options: {
                            responsive: true,

                            maintainAspectRatio: false,

                            plugins: {
                                legend: {
                                    display: false
                                }
                            },

                            scales: {
                                y: {
                                    beginAtZero: true,

                                    ticks: {
                                        precision: 0
                                    }
                                }
                            }
                        }
                    }
                );


                // ==================================
                // FARM DISTRIBUTION
                // ==================================

                new Chart(
                    document.getElementById('farmsChart'),
                    {
                        type: 'doughnut',

                        data: {
                            labels: " + districtJson + @",

                            datasets: [{
                                data: " + farmJson + @",

                                backgroundColor: [
                                    '#23834a',
                                    '#62a878',
                                    '#a3cfae',
                                    '#d0e8d5',
                                    '#e6f2e8',
                                    '#80b98f',
                                    '#3c7650',
                                    '#b4d7bd',
                                    '#4f9565'
                                ],

                                borderWidth: 2,

                                borderColor: '#ffffff'
                            }]
                        },

                        options: {
                            responsive: true,

                            maintainAspectRatio: false,

                            plugins: {
                                legend: {
                                    position: 'bottom'
                                }
                            }
                        }
                    }
                );


                // ==================================
                // MONTHLY USER REGISTRATIONS
                // ==================================

                new Chart(
                    document.getElementById('registrationChart'),
                    {
                        type: 'line',

                        data: {
                            labels: " + monthJson + @",

                            datasets: [{
                                label: 'New Users',

                                data: " + monthlyUserJson + @",

                                borderColor: '#23834a',

                                backgroundColor: 'rgba(35,131,74,0.15)',

                                fill: true,

                                tension: 0.35
                            }]
                        },

                        options: {
                            responsive: true,

                            maintainAspectRatio: false,

                            plugins: {
                                legend: {
                                    display: true
                                }
                            },

                            scales: {
                                y: {
                                    beginAtZero: true,

                                    ticks: {
                                        precision: 0
                                    }
                                }
                            }
                        }
                    }
                );


                // ==================================
                // AI FEATURE USAGE
                // ==================================

                new Chart(
                    document.getElementById('aiUsageChart'),
                    {
                        type: 'bar',

                        data: {
                            labels: [
                                'Crop Recommendations',
                                'Disease Detections',
                                'Yield Predictions'
                            ],

                            datasets: [{
                                label: 'Total Records',

                                data: " + aiJson + @",

                                backgroundColor: [
                                    '#23834a',
                                    '#62a878',
                                    '#a3cfae'
                                ],

                                borderRadius: 6
                            }]
                        },

                        options: {
                            indexAxis: 'y',

                            responsive: true,

                            maintainAspectRatio: false,

                            plugins: {
                                legend: {
                                    display: false
                                }
                            },

                            scales: {
                                x: {
                                    beginAtZero: true,

                                    ticks: {
                                        precision: 0
                                    }
                                }
                            }
                        }
                    }
                );

            ";

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "SmartAgriCharts",
                script,
                true
            );
        }


        // ==========================================
        // 4. EXPORT DISTRICT REPORT
        // ==========================================

        protected void btnExportDistrict_Click(
            object sender, EventArgs e)
        {
            DataTable dt =
                reportManager.GetDistrictReport();

            ExportToCsv(
                dt,
                "SmartAgri_District_Report.csv");
        }


        // ==========================================
        // 5. EXPORT SYSTEM STATISTICS
        // ==========================================

        protected void btnExportSystem_Click(
            object sender, EventArgs e)
        {
            DataTable dt =
                reportManager.GetSystemStatistics();

            ExportToCsv(
                dt,
                "SmartAgri_System_Report.csv");
        }


        // ==========================================
        // 6. CSV EXPORT FUNCTION
        // ==========================================

        private void ExportToCsv(
            DataTable dt, string fileName)
        {
            if (dt == null || dt.Columns.Count == 0)
                return;

            StringBuilder csv = new StringBuilder();

            // Column headings

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                csv.Append(EscapeCsv(
                    dt.Columns[i].ColumnName));

                if (i < dt.Columns.Count - 1)
                    csv.Append(",");
            }

            csv.AppendLine();


            // Data rows

            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string value =
                        row[i] == DBNull.Value
                        ? ""
                        : row[i].ToString();

                    csv.Append(EscapeCsv(value));

                    if (i < dt.Columns.Count - 1)
                        csv.Append(",");
                }

                csv.AppendLine();
            }


            // Prepare download

            Response.Clear();

            Response.Buffer = true;

            Response.ContentType = "text/csv";

            Response.ContentEncoding = Encoding.UTF8;

            Response.AddHeader(
                "Content-Disposition",
                "attachment; filename=" + fileName);


            // UTF-8 BOM for Excel

            Response.BinaryWrite(
                Encoding.UTF8.GetPreamble());

            Response.Write(csv.ToString());

            Response.Flush();

            HttpContext.Current.ApplicationInstance
                .CompleteRequest();
        }


        // ==========================================
        // 7. CSV VALUE ESCAPING
        // ==========================================

        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "\"\"";

            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }
    }
}
