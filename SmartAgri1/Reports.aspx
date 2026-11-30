
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Reports.aspx.cs"
    Inherits="SmartAgri1.Reports" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Crop Recommendation History - SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport"
        content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
        rel="stylesheet" />

    <link href="css/Reports.css" rel="stylesheet" />

    
<script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

</head>

<body>
<form id="form1" runat="server">

    <div class="reports-page">


        <main class="container py-4">
        
    <!-- Back to Dashboard -->
    <div class="mb-3">
        <a href="FarmerDashboard.aspx"
           class="btn btn-outline-success">
            <i class="bi bi-arrow-left"></i> Back to Dashboard
        </a>
    </div>
            <!-- Page heading -->
            <div class="page-heading mb-4">
                <span class="eyebrow">
                    FARMER MANAGEMENT
                </span>

                <h2>Crop Recommendation History</h2>

                <p>
                    View and manage your previous AI crop
                    recommendations.
                </p>
            </div>

            <!-- Summary card -->
            
<!-- SUMMARY CARDS -->
<div class="row g-3 mb-4">

    <div class="col-md-4">
        <div class="summary-card h-100">
            <div class="summary-icon">
                <i class="bi bi-file-earmark-bar-graph"></i>
            </div>
            <div>
                <h6>Total Recommendations</h6>
                <h2>
                    <asp:Label ID="lblTotalRecommendations"
                        runat="server" Text="0" />
                </h2>
            </div>
        </div>
    </div>

    <div class="col-md-4">
        <div class="summary-card h-100">
            <div class="summary-icon">
                <i class="bi bi-flower2"></i>
            </div>
            <div>
                <h6>Different Crops</h6>
                <h2>
                    <asp:Label ID="lblDifferentCrops"
                        runat="server" Text="0" />
                </h2>
            </div>
        </div>
    </div>

    <div class="col-md-4">
        <div class="summary-card h-100">
            <div class="summary-icon">
                <i class="bi bi-bullseye"></i>
            </div>
            <div>
                <h6>Average AI Confidence</h6>
                <h2>
                    <asp:Label ID="lblAverageConfidence"
                        runat="server" Text="0.00%" />
                </h2>
            </div>
        </div>
    </div>

</div>


            <!-- Filter section -->
            <section class="reports-card mb-4">

                <div class="section-heading">
                    <span class="step-number">01</span>

                    <div>
                        <h5>Filter Recommendations</h5>
                        <p>
                            Search using farm, crop and date.
                        </p>
                    </div>
                </div>

                <div class="row g-3">

                    <div class="col-md-6">
                        <label class="form-label">
                            Farm
                        </label>

                        <asp:DropDownList
                            ID="ddlFarm"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            Crop
                        </label>

                        <asp:DropDownList
                            ID="ddlCrop"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            From Date
                        </label>

                        <asp:TextBox
                            ID="txtFromDate"
                            runat="server"
                            TextMode="Date"
                            CssClass="form-control">
                        </asp:TextBox>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            To Date
                        </label>

                        <asp:TextBox
                            ID="txtToDate"
                            runat="server"
                            TextMode="Date"
                            CssClass="form-control">
                        </asp:TextBox>
                    </div>

                </div>

                <div class="filter-actions mt-4">

                    <asp:Button
                        ID="btnApplyFilters"
                        runat="server"
                        Text="Apply Filters"
                        CssClass="btn-primary-green"
                        OnClick="btnApplyFilters_Click" />

                    <asp:Button
                        ID="btnResetFilters"
                        runat="server"
                        Text="Reset"
                        CssClass="btn-secondary-green"
                        OnClick="btnResetFilters_Click" />

                </div>

            </section>

            <!-- History table -->
            <section class="reports-card">

                <div class="section-heading">
                    <span class="step-number">02</span>

                    <div>
                        <h5>Recommendation Records</h5>
                        <p>
                            Your previous AI-generated crop
                            recommendations.
                        </p>
                    </div>
                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvCropHistory"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table report-table"
                        GridLines="None"
                        EmptyDataText="No crop recommendations found."
                        UseAccessibleHeader="true">

                        <Columns>

                            <asp:BoundField
                                DataField="FarmName"
                                HeaderText="Farm" />

                            <asp:BoundField
                                DataField="FieldName"
                                HeaderText="Field" />

                            <asp:BoundField
                                DataField="RecommendedCrop"
                                HeaderText="Recommended Crop" />

                            <asp:BoundField
                                DataField="ConfidenceScore"
                                HeaderText="Confidence"
                                DataFormatString="{0:N2}%" />

                            <asp:BoundField
                                DataField="RecommendationReason"
                                HeaderText="Reason" />

                            <asp:BoundField
                                DataField="ModelVersion"
                                HeaderText="Model Version" />

                            <asp:BoundField
                                DataField="CreatedAt"
                                HeaderText="Date"
                                DataFormatString="{0:dd MMM yyyy HH:mm}" />

                        </Columns>

                    </asp:GridView>

                </div>

               
<div class="export-actions mt-3">

    <asp:Button
        ID="btnPrintReport"
        runat="server"
        Text="Print Report"
        CssClass="btn-primary-green"
        OnClientClick="window.print(); return false;" />

    <asp:Button
        ID="btnExportCSV"
        runat="server"
        Text="Export CSV"
        CssClass="btn-secondary-green"
        OnClick="btnExportCSV_Click" />

</div>


            </section>

            
<!-- ANALYTICS DASHBOARD -->
<section class="analytics-section mb-4">

    <div class="analytics-heading mb-3">
        <div>
            <span class="eyebrow">VISUAL INSIGHTS</span>
            <h4>Recommendation Analytics</h4>
            <p>
                Understand your AI crop recommendations through visual reports.
            </p>
        </div>
        <div class="analytics-heading-icon">
            <i class="bi bi-graph-up-arrow"></i>
        </div>
    </div>

    <div class="row g-3">

        <!-- CROP DISTRIBUTION -->
        <div class="col-lg-6">
            <div class="chart-card">

                <div class="chart-title">
                    <div>
                        <h5>Crop Distribution</h5>
                        <p>Most frequently recommended crops</p>
                    </div>
                    <i class="bi bi-bar-chart-line"></i>
                </div>

                <div class="chart-container">
                    <canvas id="cropDistributionChart"></canvas>
                </div>

            </div>
        </div>

        <!-- CONFIDENCE ANALYSIS -->
        <div class="col-lg-6">
            <div class="chart-card">

                <div class="chart-title">
                    <div>
                        <h5>AI Confidence Analysis</h5>
                        <p>Confidence levels of recommendations</p>
                    </div>
                    <i class="bi bi-pie-chart"></i>
                </div>

                <div class="chart-container">
                    <canvas id="confidenceChart"></canvas>
                </div>

            </div>
        </div>

        <!-- MONTHLY TREND -->
        <div class="col-12">
            <div class="chart-card">

                <div class="chart-title">
                    <div>
                        <h5>Monthly Recommendation Trends</h5>
                        <p>Number of AI recommendations generated each month</p>
                    </div>
                    <i class="bi bi-activity"></i>
                </div>

                <div class="chart-container chart-container-large">
                    <canvas id="monthlyTrendChart"></canvas>
                </div>

            </div>
        </div>

    </div>

</section>


            <!-- Status message -->
            <asp:Label
                ID="lblMessage"
                runat="server"
                CssClass="status-message">
            </asp:Label>

        </main>

    </div>

    
<script>

function renderFarmerCharts(
    cropLabels,
    cropValues,
    confidenceValues,
    monthLabels,
    monthValues) {

    // Destroy previous charts before creating updated ones
    [
        "cropDistributionChart",
        "confidenceChart",
        "monthlyTrendChart"
    ].forEach(function (id) {

        const existingChart = Chart.getChart(id);

        if (existingChart) {
            existingChart.destroy();
        }
    });


    // 1. CROP DISTRIBUTION - BAR CHART
    new Chart(
        document.getElementById("cropDistributionChart"),
        {
            type: "bar",

            data: {
                labels: cropLabels,

                datasets: [{
                    label: "Recommendations",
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
                            text: "Number of Recommendations"
                        }
                    }
                }
            }
        }
    );


    // 2. CONFIDENCE ANALYSIS - DOUGHNUT CHART
    new Chart(
        document.getElementById("confidenceChart"),
        {
            type: "doughnut",

            data: {
                labels: [
                    "High (80% and above)",
                    "Medium (60% - 79.99%)",
                    "Low (Below 60%)"
                ],

                datasets: [{
                    data: confidenceValues,

                    backgroundColor: [
                        "#23834b",
                        "#e6a23c",
                        "#dc5b50"
                    ],

                    borderWidth: 3,
                    borderColor: "#ffffff"
                }]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,

                cutout: "65%",

                plugins: {
                    legend: {
                        position: "bottom"
                    }
                }
            }
        }
    );


    // 3. MONTHLY TRENDS - LINE CHART
    new Chart(
        document.getElementById("monthlyTrendChart"),
        {
            type: "line",

            data: {
                labels: monthLabels,

                datasets: [{
                    label: "Recommendations",
                    data: monthValues,

                    borderColor: "#23834b",
                    backgroundColor: "rgba(35, 131, 75, 0.12)",

                    borderWidth: 3,
                    fill: true,
                    tension: 0.35,

                    pointRadius: 5,
                    pointBackgroundColor: "#23834b"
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
                            text: "Number of Recommendations"
                        }
                    }
                }
            }
        }
    );

}

</script>
</form>
</body>
</html>



