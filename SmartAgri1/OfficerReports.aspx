
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="OfficerReports.aspx.cs"
    Inherits="SmartAgri1.OfficerReports" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Agricultural Reports | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />

    
<script src="https://cdn.jsdelivr.net/npm/chart.js"></script>


    <style>
        body {
            background: #f4f7f3;
            font-family: Arial, sans-serif;
            color: #26352a;
        }

        .sidebar {
            width: 245px;
            min-height: 100vh;
            background: #174d32;
            position: fixed;
            left: 0;
            top: 0;
            padding: 25px 15px;
            color: white;
        }

        .brand {
            font-size: 23px;
            font-weight: bold;
            margin-bottom: 35px;
            text-align: center;
        }

        .sidebar a {
            display: block;
            padding: 12px 15px;
            margin-bottom: 8px;
            border-radius: 8px;
            color: #e6f1e9;
            text-decoration: none;
        }

        .sidebar a:hover,
        .sidebar a.active {
            background: #2c7049;
            color: white;
        }

        .main-content {
            margin-left: 245px;
            padding: 30px;
        }

        .page-heading {
            font-weight: 700;
            color: #174d32;
        }

        .filter-card,
        .report-card {
            background: white;
            border-radius: 13px;
            padding: 22px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(0,0,0,.05);
        }

        .stat-card {
            background: white;
            border-radius: 13px;
            padding: 22px;
            min-height: 135px;
            box-shadow: 0 3px 12px rgba(0,0,0,.05);
        }

        .stat-icon {
            font-size: 27px;
            color: #23834b;
        }

        .stat-value {
            font-size: 27px;
            font-weight: bold;
            color: #174d32;
            margin-top: 8px;
        }

        .stat-label {
            color: #718075;
            font-size: 14px;
        }

        .section-title {
            color: #174d32;
            font-size: 19px;
            font-weight: bold;
            margin-bottom: 18px;
        }

        .table thead th {
            background: #e8f2eb;
            color: #174d32;
            border: none;
        }

        .btn-green {
            background: #1d7041;
            color: white;
            border: none;
        }

        .btn-green:hover {
            background: #14532d;
            color: white;
        }

        .report-subtitle {
            color: #718075;
            font-size: 14px;
        }

        
.chart-card {
    background: #ffffff;
    border-radius: 13px;
    padding: 22px;
    margin-bottom: 22px;
    box-shadow: 0 3px 12px rgba(0,0,0,.05);
    height: 100%;
}

.chart-container {
    position: relative;
    height: 320px;
    width: 100%;
}

.chart-description {
    color: #718075;
    font-size: 13px;
    margin-top: -10px;
    margin-bottom: 18px;
}

@media (max-width: 576px) {
    .chart-container {
        height: 270px;
    }
}

@media print {
    .chart-card {
        box-shadow: none;
        border: 1px solid #ddd;
    }

    .chart-container {
        break-inside: avoid;
    }
}


        @media print {
            .sidebar,
            .filter-card,
            .no-print {
                display: none !important;
            }

            .main-content {
                margin: 0;
                padding: 10px;
            }

            body {
                background: white;
            }

            .report-card,
            .stat-card {
                box-shadow: none;
                border: 1px solid #ddd;
                break-inside: avoid;
            }
        }

        @media (max-width: 768px) {
            .sidebar {
                position: relative;
                width: 100%;
                min-height: auto;
            }

            .main-content {
                margin-left: 0;
                padding: 15px;
            }
        }
    </style>
</head>

<body>

<form id="form1" runat="server">

    <!-- SIDEBAR -->
    <div class="sidebar no-print">

        <div class="brand">
            <i class="bi bi-flower1"></i> SmartAgri
        </div>

        <a href="AgricultureOfficerDashboard.aspx">
            <i class="bi bi-speedometer2 me-2"></i> Dashboard
        </a>

        <a href="OfficerFarmers.aspx">
            <i class="bi bi-people me-2"></i> Assigned Farmers
        </a>

        <a href="OfficerCropHealth.aspx">
            <i class="bi bi-heart-pulse me-2"></i> Crop Health
        </a>

        <a href="OfficerRecommendations.aspx">
            <i class="bi bi-lightbulb me-2"></i> Crop Recommendations
        </a>

        <a href="OfficerNotifications.aspx">
            <i class="bi bi-bell me-2"></i> Notifications
        </a>

        <a href="OfficerReports.aspx" class="active">
            <i class="bi bi-file-earmark-bar-graph me-2"></i> Reports
        </a>

        <a href="Login.aspx" class="mt-4">
            <i class="bi bi-box-arrow-right me-2"></i> Logout
        </a>

    </div>


    <!-- MAIN CONTENT -->
    <div class="main-content">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 class="page-heading">Agricultural Reports</h2>
                <p class="report-subtitle">
                    District-level agricultural summaries and analysis
                </p>
            </div>

            <div class="no-print">
                <asp:Button ID="btnPrint"
                    runat="server"
                    Text="Print / Save PDF"
                    CssClass="btn btn-green"
                    OnClientClick="window.print(); return false;" />
            </div>
        </div>


        <!-- FILTERS -->
        <div class="filter-card no-print">

            <h5 class="section-title">
                <i class="bi bi-funnel me-2"></i> Report Filters
            </h5>

            <div class="row g-3">

                <div class="col-md-4">
                    <label class="form-label">District</label>

                    <asp:DropDownList ID="ddlDistrict"
                        runat="server"
                        CssClass="form-select">
                    </asp:DropDownList>
                </div>

                <div class="col-md-3">
                    <label class="form-label">Start Date</label>

                    <asp:TextBox ID="txtStartDate"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="col-md-3">
                    <label class="form-label">End Date</label>

                    <asp:TextBox ID="txtEndDate"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="col-md-2 d-flex align-items-end">
                    <asp:Button ID="btnGenerate"
                        runat="server"
                        Text="Generate"
                        CssClass="btn btn-green w-100"
                        OnClick="btnGenerate_Click" />
                </div>

            </div>

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="text-danger mt-3 d-block">
            </asp:Label>

        </div>


        <!-- REPORT INFORMATION -->
        <div class="report-card">

            <h5 class="section-title">Report Overview</h5>

            <p class="report-subtitle">
                District:
                <asp:Label ID="lblSelectedDistrict"
                    runat="server"
                    Text="All assigned districts">
                </asp:Label>
                |
                Period:
                <asp:Label ID="lblReportPeriod"
                    runat="server">
                </asp:Label>
            </p>

        </div>


        <!-- SUMMARY CARDS -->
        <div class="row g-3 mb-4">

            <div class="col-md-3 col-sm-6">
                <div class="stat-card">
                    <i class="bi bi-people stat-icon"></i>
                    <div class="stat-value">
                        <asp:Label ID="lblFarmers" runat="server" Text="0" />
                    </div>
                    <div class="stat-label">Assigned Farmers</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="stat-card">
                    <i class="bi bi-house stat-icon"></i>
                    <div class="stat-value">
                        <asp:Label ID="lblFarms" runat="server" Text="0" />
                    </div>
                    <div class="stat-label">Total Farms</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="stat-card">
                    <i class="bi bi-grid stat-icon"></i>
                    <div class="stat-value">
                        <asp:Label ID="lblFields" runat="server" Text="0" />
                    </div>
                    <div class="stat-label">Total Fields</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="stat-card">
                    <i class="bi bi-rulers stat-icon"></i>
                    <div class="stat-value">
                        <asp:Label ID="lblArea" runat="server" Text="0" />
                    </div>
                    <div class="stat-label">Total Field Area</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="stat-card">
                    <i class="bi bi-bug stat-icon"></i>
                    <div class="stat-value">
                        <asp:Label ID="lblDiseaseReports" runat="server" Text="0" />
                    </div>
                    <div class="stat-label">Disease Reports</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="stat-card">
                    <i class="bi bi-exclamation-circle stat-icon"></i>
                    <div class="stat-value">
                        <asp:Label ID="lblDiseaseFollowUps" runat="server" Text="0" />
                    </div>
                    <div class="stat-label">Disease Follow-ups</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="stat-card">
                    <i class="bi bi-clipboard-check stat-icon"></i>
                    <div class="stat-value">
                        <asp:Label ID="lblMonitoring" runat="server" Text="0" />
                    </div>
                    <div class="stat-label">Monitoring Records</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="stat-card">
                    <i class="bi bi-calendar-check stat-icon"></i>
                    <div class="stat-value">
                        <asp:Label ID="lblMonitoringFollowUps" runat="server" Text="0" />
                    </div>
                    <div class="stat-label">Monitoring Follow-ups</div>
                </div>
            </div>

        </div>

        
<!-- CHART ANALYTICS -->
<div class="mb-4">

    <div class="mb-3">
        <h4 class="page-heading">
            <i class="bi bi-bar-chart-line me-2"></i>
            Agricultural Analytics
        </h4>
        <p class="report-subtitle">
            Visual analysis of crop cultivation and disease reports
        </p>
    </div>

    <div class="row g-3">

        <!-- CROP DISTRIBUTION CHART -->
        <div class="col-lg-6">
            <div class="chart-card">

                <h5 class="section-title">
                    <i class="bi bi-flower2 me-2"></i>
                    Crop Distribution
                </h5>

                <p class="chart-description">
                    Number of fields growing each crop
                </p>

                <div class="chart-container">
                    <canvas id="cropChart"></canvas>
                </div>

            </div>
        </div>

        <!-- DISEASE DISTRIBUTION CHART -->
        <div class="col-lg-6">
            <div class="chart-card">

                <h5 class="section-title">
                    <i class="bi bi-pie-chart me-2"></i>
                    Disease Distribution
                </h5>

                <p class="chart-description">
                    Distribution of detected crop diseases
                </p>

                <div class="chart-container">
                    <canvas id="diseaseChart"></canvas>
                </div>

            </div>
        </div>

        <!-- DISEASE FOLLOW-UP COMPARISON -->
        <div class="col-12">
            <div class="chart-card">

                <h5 class="section-title">
                    <i class="bi bi-clipboard-data me-2"></i>
                    Disease Follow-up Analysis
                </h5>

                <p class="chart-description">
                    Compare total detected cases with cases requiring follow-up
                </p>

                <div class="chart-container">
                    <canvas id="diseaseComparisonChart"></canvas>
                </div>

            </div>
        </div>

    </div>
</div>



        <!-- CROP DISTRIBUTION -->
        <div class="report-card">

            <h5 class="section-title">
                <i class="bi bi-flower2 me-2"></i> Crop Distribution
            </h5>

            <asp:GridView ID="gvCropDistribution"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-hover"
                GridLines="None"
                EmptyDataText="No crop records found.">

                <Columns>
                    <asp:BoundField
                        DataField="CropName"
                        HeaderText="Crop Name" />

                    <asp:BoundField
                        DataField="FieldCount"
                        HeaderText="Number of Fields" />
                </Columns>

            </asp:GridView>

        </div>


        <!-- DISEASE SUMMARY -->
        <div class="report-card">

            <h5 class="section-title">
                <i class="bi bi-heart-pulse me-2"></i> Disease Analysis
            </h5>

            <asp:GridView ID="gvDiseaseSummary"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-hover"
                GridLines="None"
                EmptyDataText="No disease reports found for this period.">

                <Columns>

                    <asp:BoundField
                        DataField="DiseaseName"
                        HeaderText="Disease Name" />

                    <asp:BoundField
                        DataField="TotalCases"
                        HeaderText="Total Cases" />

                    <asp:BoundField
                        DataField="FollowUpCases"
                        HeaderText="Follow-up Cases" />

                </Columns>

            </asp:GridView>

        </div>

        <div class="text-center text-muted small mt-4">
            SmartAgri - Agricultural Officer Report
        </div>

    </div>

    
<script>
function renderOfficerCharts(
    cropLabels,
    cropValues,
    diseaseLabels,
    diseaseValues,
    followUpValues) {

    // Destroy previous charts if they exist
    ["cropChart", "diseaseChart", "diseaseComparisonChart"]
        .forEach(function (id) {
            const existing = Chart.getChart(id);

            if (existing) {
                existing.destroy();
            }
        });

    // 1. Crop Distribution - Bar Chart
    new Chart(document.getElementById("cropChart"), {
        type: "bar",

        data: {
            labels: cropLabels,

            datasets: [{
                label: "Number of Fields",
                data: cropValues,
                backgroundColor: "#23834b",
                borderRadius: 7,
                maxBarThickness: 45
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
                    },
                    title: {
                        display: true,
                        text: "Number of Fields"
                    }
                },

                x: {
                    title: {
                        display: true,
                        text: "Crop Name"
                    }
                }
            }
        }
    });


    // 2. Disease Distribution - Doughnut Chart
    new Chart(document.getElementById("diseaseChart"), {
        type: "doughnut",

        data: {
            labels: diseaseLabels,

            datasets: [{
                data: diseaseValues,

                backgroundColor: [
                    "#198754",
                    "#e6a23c",
                    "#dc3545",
                    "#0d6efd",
                    "#6f42c1",
                    "#20c997",
                    "#fd7e14",
                    "#6c757d"
                ],

                borderWidth: 2,
                borderColor: "#ffffff"
            }]
        },

        options: {
            responsive: true,
            maintainAspectRatio: false,

            plugins: {
                legend: {
                    position: "bottom"
                }
            },

            cutout: "60%"
        }
    });


    // 3. Disease Follow-up Analysis - Grouped Bar Chart
    new Chart(document.getElementById("diseaseComparisonChart"), {
        type: "bar",

        data: {
            labels: diseaseLabels,

            datasets: [
                {
                    label: "Total Disease Cases",
                    data: diseaseValues,
                    backgroundColor: "#23834b",
                    borderRadius: 5
                },
                {
                    label: "Follow-up Cases",
                    data: followUpValues,
                    backgroundColor: "#e6a23c",
                    borderRadius: 5
                }
            ]
        },

        options: {
            responsive: true,
            maintainAspectRatio: false,

            plugins: {
                legend: {
                    position: "bottom"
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
    });
    }
</script>
</form>
</body>
</html>


</form>

</body>
</html>
