
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AgricultureOfficerDashboard.aspx.cs"
    Inherits="SmartAgri1.AgricultureOfficerDashboard" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>Agricultural Officer Dashboard | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />

    <link href="css/OfficerDashboard.css" rel="stylesheet" />
</head>

<body>
<form id="form1" runat="server">

    <div class="dashboard-wrapper">

        <!-- SIDEBAR -->
        <aside class="sidebar">

            <div class="brand">
                <img src="Images/agrilogo.png" alt="SmartAgri Logo" />
                <div>
                    <h5>SmartAgri</h5>
                    <small>Officer Portal</small>
                </div>
            </div>

            <!-- OFFICER PROFILE -->
            <div class="officer-profile">
                <div class="profile-icon">
                    <asp:Label ID="lblInitial" runat="server" Text="O" />
                </div>

                <div class="profile-details">
                    <strong>
                        <asp:Label ID="lblOfficerName"
                            runat="server" Text="Officer Name" />
                    </strong>
                    <span>Agricultural Officer</span>
                </div>
            </div>

            <!-- NAVIGATION -->
            <div class="menu-heading">MAIN MENU</div>

            <nav class="sidebar-menu">

                <a href="AgricultureOfficerDashboard.aspx" class="menu-link active">
                    <i class="bi bi-house-door-fill"></i>
                    <span>Dashboard</span>
                </a>

                <a href="OfficerFarmers.aspx" class="menu-link">
                    <i class="bi bi-people-fill"></i>
                    <span>Farmer Monitoring</span>
                </a>

                <a href="OfficerCropHealth.aspx" class="menu-link">
                    <i class="bi bi-heart-pulse-fill"></i>
                    <span>Crop Health</span>
                </a>

                <a href="OfficerRecommendations.aspx" class="menu-link">
                    <i class="bi bi-journal-check"></i>
                    <span>Recommendations</span>
                </a>

                <a href="OfficerNotifications.aspx" class="menu-link">
                    <i class="bi bi-bell-fill"></i>
                    <span>Alerts</span>
                </a>

                                    <a href="OfficerProfile.aspx" class="menu-link">
    <i class="bi bi-person-circle"></i>
    <span>My Profile</span>
</a>

                <a href="OfficerReports.aspx" class="menu-link">
                    <i class="bi bi-file-earmark-text-fill"></i>
                    <span>Reports</span>
                </a>

            </nav>

            <!-- SIDEBAR BOTTOM -->
            <div class="sidebar-bottom">

                <div class="district-info">
                    <i class="bi bi-geo-alt-fill"></i>

                    <div>
                        <small>Assigned District</small>
                        <strong>
                            <asp:Label ID="lblDistrict"
                                runat="server" Text="Not assigned" />
                        </strong>
                    </div>
                </div>

                <asp:LinkButton ID="btnLogout" runat="server"
                    CssClass="logout-link"
                    OnClick="btnLogout_Click">
                    <i class="bi bi-box-arrow-left"></i>
                    Logout
                </asp:LinkButton>

            </div>

        </aside>

        <!-- MAIN CONTENT -->
        <main class="main-content">

            <!-- TOP BAR -->
            <header class="topbar">

                <div>
                    <div class="breadcrumb-text">
                        SmartAgri / Officer Portal
                    </div>

                    <h2>Dashboard</h2>
                </div>

                <div class="topbar-right">

                    <div class="date-display">
                        <i class="bi bi-calendar3"></i>

                        <asp:Label ID="lblDate" runat="server" />
                    </div>

                    <span class="admin-tag">OFFICER</span>

                </div>

            </header>

            <!-- WELCOME BANNER -->
            <section class="welcome-banner">

                <div>
                    <span class="welcome-label">
                        AGRICULTURAL MONITORING
                    </span>

                    <h3>
                        Welcome back,
                        <asp:Label ID="lblWelcomeName"
                            runat="server" Text="Officer" />!
                    </h3>

                    <p>
                        Monitor farmers, review crop health, and help
                        identify agricultural issues in your assigned area.
                    </p>
                </div>

                <div class="welcome-icon">
                    <i class="bi bi-flower1"></i>
                </div>

            </section>

            <!-- DASHBOARD STATISTICS -->
            <section class="section-block">

                <div class="section-heading">
                    <div>
                        <h4>Monitoring Overview</h4>
                        <p>Summary of your assigned agricultural activities</p>
                    </div>
                </div>

                <div class="stats-grid">

                    <!-- ASSIGNED FARMERS -->
                    <div class="stat-card">

                        <div class="stat-top">
                            <div class="stat-icon">
                                <i class="bi bi-people-fill"></i>
                            </div>

                            <span class="stat-caption">FARMERS</span>
                        </div>

                        <h3>
                            <asp:Label ID="lblAssignedFarmers"
                                runat="server" Text="0" />
                        </h3>

                        <p>Assigned Farmers</p>

                        <div class="stat-footer">
                            <i class="bi bi-person-check-fill"></i>
                            Farmers in your assigned area
                        </div>

                    </div>

                    <!-- FARMERS MONITORED -->
                    <div class="stat-card">

                        <div class="stat-top">
                            <div class="stat-icon">
                                <i class="bi bi-clipboard-check-fill"></i>
                            </div>

                            <span class="stat-caption">MONITORING</span>
                        </div>

                        <h3>
                            <asp:Label ID="lblFarmersMonitored"
                                runat="server" Text="0" />
                        </h3>

                        <p>Farmers Monitored</p>

                        <div class="stat-footer">
                            <i class="bi bi-check-circle-fill"></i>
                            Farmers monitored in the selected period
                        </div>

                    </div>

                    <!-- DISEASE REPORTS -->
                    <div class="stat-card">

                        <div class="stat-top">
                            <div class="stat-icon">
                                <i class="bi bi-bug-fill"></i>
                            </div>

                            <span class="stat-caption">CROP HEALTH</span>
                        </div>

                        <h3>
                            <asp:Label ID="lblDiseaseReports"
                                runat="server" Text="0" />
                        </h3>

                        <p>Disease Reports</p>

                        <div class="stat-footer">
                            <i class="bi bi-clipboard2-pulse-fill"></i>
                            Recorded crop disease reports
                        </div>

                    </div>

                    <!-- PENDING CASES -->
                    <div class="stat-card">

                        <div class="stat-top">
                            <div class="stat-icon">
                                <i class="bi bi-clock-history"></i>
                            </div>

                            <span class="stat-caption">FOLLOW-UP</span>
                        </div>

                        <h3>
                            <asp:Label ID="lblPendingCases"
                                runat="server" Text="0" />
                        </h3>

                        <p>Pending Cases</p>

                        <div class="stat-footer">
                            <i class="bi bi-hourglass-split"></i>
                            Cases awaiting officer action
                        </div>

                    </div>

                </div>

            </section>

            <!-- RECENT DISEASE REPORTS -->
            <section class="data-card section-block">

                <div class="table-heading">

                    <div>
                        <h4>Recent Disease Reports</h4>
                        <p>Latest recorded crop health issues</p>
                    </div>

                    <a href="OfficerCropHealth.aspx" class="view-link">
                        View All
                        <i class="bi bi-arrow-right"></i>
                    </a>

                </div>

                <div class="table-responsive">

                    <table class="data-table">

                        <thead>
                            <tr>
                                <th>Farmer</th>
                                <th>Crop</th>
                                <th>Disease</th>
                                <th>Reported Date</th>
                                <th>Status</th>
                            </tr>
                        </thead>

                        <tbody>
                            <tr>
                                <td colspan="5" class="empty-text">
                                    Disease reports will appear here when
                                    records are loaded from the database.
                                </td>
                            </tr>
                        </tbody>

                    </table>

                </div>

            </section>

            <!-- PENDING CASES -->
            <section class="data-card section-block">

                <div class="table-heading">

                    <div>
                        <h4>Pending Cases</h4>
                        <p>Agricultural issues requiring follow-up</p>
                    </div>

                    <a href="OfficerNotifications.aspx" class="view-link">
                        View All
                        <i class="bi bi-arrow-right"></i>
                    </a>
 

                </div>

                <div class="table-responsive">

                    <table class="data-table">

                        <thead>
                            <tr>
                                <th>Case Reference</th>
                                <th>Farmer</th>
                                <th>Issue</th>
                                <th>Priority</th>
                                <th>Status</th>
                            </tr>
                        </thead>

                        <tbody>
                            <tr>
                                <td colspan="5" class="empty-text">
                                    Pending cases will appear here when
                                    the case management module is connected.
                                </td>
                            </tr>
                        </tbody>

                    </table>

                </div>

            </section>

            <!-- FOOTER -->
            <footer class="dashboard-footer">
                <span>SmartAgri Agricultural Officer Portal</span>
                <span>Supporting smarter agriculture</span>
            </footer>

        </main>

    </div>

</form>
</body>
</html>
