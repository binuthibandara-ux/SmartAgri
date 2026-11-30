
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AdminReports.aspx.cs"
    Inherits="SmartAgri1.AdminReports" %>

<!DOCTYPE html>
<html>
<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>SmartAgri - Admin Reports</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />

   <link href="<%= ResolveUrl("~/css/AdminReports.css") %>?v=2"
      rel="stylesheet"
      type="text/css" />
    <link rel="stylesheet"
        href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" />

    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

</head>

<body>

    <!-- ONE ASP.NET SERVER FORM FOR THE ENTIRE PAGE -->
    <form id="form1" runat="server">

        <div class="dashboard-wrapper">

            <!-- ================================= -->
            <!-- ADMIN SIDEBAR -->
            <!-- ================================= -->

            <aside class="sidebar" id="sidebar">

                <div class="sidebar-brand">

                    <img src="Images/agrilogo.png"
                         alt="SmartAgri Logo" />

                    <span>SmartAgri</span>

                </div>

                <div class="sidebar-menu">

                    <p class="sidebar-label">MAIN MENU</p>

                    <a href="AdminDashboard.aspx" class="nav-link">
                        <i class="bi bi-grid"></i>
                        <span>Dashboard</span>
                    </a>

                    <a href="Users.aspx" class="nav-link">
                        <i class="bi bi-people"></i>
                        <span>Users</span>
                    </a>

                    <a href="Farmers.aspx" class="nav-link">
                        <i class="bi bi-person-badge"></i>
                        <span>Farmers</span>
                    </a>

                    <a href="Crops.aspx" class="nav-link">
                        <i class="bi bi-flower1"></i>
                        <span>Crops</span>
                    </a>

                    <a href="AIActivity.aspx" class="nav-link">
                        <i class="bi bi-cpu"></i>
                        <span>AI Activity</span>
                    </a>

                    <a href="AdminReports.aspx" class="nav-link active">
                        <i class="bi bi-file-earmark-bar-graph"></i>
                        <span>Reports</span>
                    </a>

                    <a href="Notifications.aspx" class="nav-link">
                        <i class="bi bi-bell"></i>
                        <span>Notifications</span>
                    </a>

                </div>

                <div class="sidebar-footer">

                    <a href="Login.aspx" class="logout-btn">
                        <i class="bi bi-box-arrow-left"></i>
                        <span>Logout</span>
                    </a>

                </div>

            </aside>


            <!-- ================================= -->
            <!-- MAIN CONTENT -->
            <!-- ================================= -->

            <main class="main-content">

                <div class="reports-container">

                    <!-- ================================= -->
                    <!-- PAGE HEADER -->
                    <!-- ================================= -->

                    <div class="page-heading">

                        <div>

                            <span class="heading-label">
                                ADMINISTRATION
                            </span>

                            <h1>System Reports &amp; Analytics</h1>

                            <p>
                                Complete overview of SmartAgri users,
                                agricultural activities and AI services.
                            </p>

                            <p class="report-date">
                                Generated:
                                <asp:Label ID="lblReportDate" runat="server" />
                            </p>

                        </div>

                        <div class="header-actions no-print">

                            <button type="button"
                                class="print-btn"
                                onclick="window.print()">

                                <i class="bi bi-printer"></i>
                                Print / Save PDF

                            </button>

                        </div>

                    </div>


                    <!-- ================================= -->
                    <!-- SECTION 1: SYSTEM STATISTICS -->
                    <!-- ================================= -->

                    <section class="report-section">

                        <div class="section-heading">

                            <div>
                                <h2>Overall System Statistics</h2>

                                <p>
                                    Overview of registered users and
                                    agricultural resources.
                                </p>
                            </div>

                            <span class="section-tag">
                                System Overview
                            </span>

                        </div>

                        <div class="stats-grid">

                            <div class="stat-card">
                                <div class="stat-icon">US</div>
                                <span>Total Users</span>
                                <h3>
                                    <asp:Label ID="lblTotalUsers"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                            <div class="stat-card">
                                <div class="stat-icon">FA</div>
                                <span>Total Farmers</span>
                                <h3>
                                    <asp:Label ID="lblTotalFarmers"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                            <div class="stat-card">
                                <div class="stat-icon">OF</div>
                                <span>Total Officers</span>
                                <h3>
                                    <asp:Label ID="lblTotalOfficers"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                            <div class="stat-card">
                                <div class="stat-icon">FM</div>
                                <span>Total Farms</span>
                                <h3>
                                    <asp:Label ID="lblTotalFarms"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                            <div class="stat-card">
                                <div class="stat-icon">FL</div>
                                <span>Total Fields</span>
                                <h3>
                                    <asp:Label ID="lblTotalFields"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                            <div class="stat-card">
                                <div class="stat-icon">CR</div>
                                <span>Registered Crops</span>
                                <h3>
                                    <asp:Label ID="lblTotalCrops"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                            <div class="stat-card">
                                <div class="stat-icon">DS</div>
                                <span>Districts Covered</span>
                                <h3>
                                    <asp:Label ID="lblTotalDistricts"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                        </div>

                    </section>


                    <!-- ================================= -->
                    <!-- SECTION 2: AI ACTIVITIES -->
                    <!-- ================================= -->

                    <section class="report-section">

                        <div class="section-heading">

                            <div>
                                <h2>AI &amp; Agricultural Activities</h2>

                                <p>
                                    Usage statistics of SmartAgri's
                                    agricultural and AI features.
                                </p>
                            </div>

                            <span class="section-tag">
                                Activity Overview
                            </span>

                        </div>

                        <div class="stats-grid activity-grid">

                            <div class="stat-card">
                                <div class="stat-icon">AI</div>
                                <span>Crop Recommendations</span>
                                <h3>
                                    <asp:Label ID="lblCropRecommendations"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                            <div class="stat-card">
                                <div class="stat-icon">DI</div>
                                <span>Disease Detections</span>
                                <h3>
                                    <asp:Label ID="lblDiseaseRecords"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                            <div class="stat-card">
                                <div class="stat-icon">YP</div>
                                <span>Yield Predictions</span>
                                <h3>
                                    <asp:Label ID="lblYieldPredictions"
                                        runat="server" Text="0" />
                                </h3>
                            </div>

                        </div>

                    </section>


                    <!-- ================================= -->
                    <!-- SECTION 3: ANALYTICS CHARTS -->
                    <!-- ================================= -->

                    <section class="report-section">

                        <div class="section-heading">

                            <div>
                                <h2>System Analytics</h2>

                                <p>
                                    Visual representation of system
                                    activity and growth.
                                </p>
                            </div>

                        </div>

                        <div class="charts-grid">

                            <div class="chart-card">

                                <h3>Farmers by District</h3>

                                <p>
                                    Number of registered farmers
                                    in each district.
                                </p>

                                <div class="chart-container">
                                    <canvas id="farmersChart"></canvas>
                                </div>

                            </div>

                            <div class="chart-card">

                                <h3>Farm Distribution</h3>

                                <p>
                                    Distribution of registered farms
                                    by district.
                                </p>

                                <div class="chart-container">
                                    <canvas id="farmsChart"></canvas>
                                </div>

                            </div>

                            <div class="chart-card">

                                <h3>Monthly User Registrations</h3>

                                <p>
                                    Registration activity over
                                    the last 12 months.
                                </p>

                                <div class="chart-container">
                                    <canvas id="registrationChart"></canvas>
                                </div>

                            </div>

                            <div class="chart-card">

                                <h3>AI Feature Usage</h3>

                                <p>
                                    Comparison of recorded AI
                                    feature activities.
                                </p>

                                <div class="chart-container">
                                    <canvas id="aiUsageChart"></canvas>
                                </div>

                            </div>

                        </div>

                    </section>


                    <!-- ================================= -->
                    <!-- SECTION 4: DISTRICT REPORT -->
                    <!-- ================================= -->

                    <section class="report-section">

                        <div class="section-heading">

                            <div>
                                <h2>District-wise Agricultural Report</h2>

                                <p>
                                    Farmer, farm and field distribution
                                    across districts.
                                </p>
                            </div>

                            <asp:Button ID="btnExportDistrict"
                                runat="server"
                                Text="Export District CSV"
                                CssClass="export-btn no-print"
                                OnClick="btnExportDistrict_Click" />

                        </div>

                        <div class="table-wrapper">

                            <asp:GridView ID="gvDistrictReport"
                                runat="server"
                                AutoGenerateColumns="False"
                                CssClass="report-table"
                                GridLines="None"
                                EmptyDataText="No district records available.">

                                <Columns>

                                    <asp:BoundField
                                        DataField="District"
                                        HeaderText="District" />

                                    <asp:BoundField
                                        DataField="TotalFarmers"
                                        HeaderText="Total Farmers" />

                                    <asp:BoundField
                                        DataField="TotalFarms"
                                        HeaderText="Total Farms" />

                                    <asp:BoundField
                                        DataField="TotalFields"
                                        HeaderText="Total Fields" />

                                </Columns>

                            </asp:GridView>

                        </div>

                    </section>


                    <!-- ================================= -->
                    <!-- SECTION 5: EXPORT SYSTEM REPORT -->
                    <!-- ================================= -->

                    <section class="report-section export-section no-print">

                        <div>
                            <h2>Download System Report</h2>

                            <p>
                                Export the complete system statistics
                                for further analysis.
                            </p>
                        </div>

                        <asp:Button ID="btnExportSystem"
                            runat="server"
                            Text="Download System CSV"
                            CssClass="export-btn"
                            OnClick="btnExportSystem_Click" />

                    </section>


                    <!-- ================================= -->
                    <!-- FOOTER -->
                    <!-- ================================= -->

                    <footer class="report-footer">

                        <p>
                            SmartAgri Administration &amp; Analytics
                        </p>

                        <span>
                            Generated by SmartAgri System
                        </span>

                    </footer>

                </div>

            </main>

        </div>

    </form>

</body>
</html>
