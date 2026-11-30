<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="FarmerDashboard.aspx.cs"
    Inherits="SmartAgri1.FarmerDashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>Farmer Dashboard - SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />

    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />

    <!-- Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
        rel="stylesheet" />

    <!-- Dashboard CSS -->
    <link href="css/FarmerDashboard.css" rel="stylesheet" type="text/css" />

</head>

<body>

<form id="form1" runat="server">

    <div class="dashboard-wrapper">

        <!-- ================================================= -->
        <!-- SIDEBAR MENU -->
        <!-- ================================================= -->

        <aside class="sidebar" id="sidebar">

            <div class="sidebar-brand">
                <img src="Images/agrilogo.png" alt="SmartAgri Logo" />
                <span>SmartAgri</span>
            </div>

            <ul class="sidebar-menu">

                <li>
                    <a href="FarmerDashboard.aspx" class="active">
                        <i class="bi bi-speedometer2"></i> Dashboard
                    </a>
                </li>

                <li>
                    <a href="MyFarm.aspx">
                        <i class="bi bi-house-door"></i> My Farm
                    </a>
                </li>

                <li>
                    <a href="CropAI.aspx">
                        <i class="bi bi-flower1"></i> Crop AI
                    </a>
                </li>

                <li>
                    <a href="DiseaseDetection.aspx">
                        <i class="bi bi-shield-check"></i> Disease
                    </a>
                </li>

                <li>
                    <a href="Irrigation.aspx">
                        <i class="bi bi-droplet"></i> Irrigation
                    </a>
                </li>

                <li>
                    <a href="YieldPrediction.aspx">
                        <i class="bi bi-graph-up"></i> Yield
                    </a>
                </li>

                <li>
                    <a href="Reports.aspx">
                        <i class="bi bi-file-earmark-bar-graph"></i> Reports
                    </a>
                </li>

                                <li>
    <a href="FarmerNotifications.aspx">
        <i class="bi bi-bell"></i> Notifications
    </a>
</li>

                <li>
                    <a href="Profile.aspx">
                        <i class="bi bi-person-circle"></i> Profile
                    </a>
                </li>

   

            </ul>

            <div class="sidebar-footer">
                <asp:LinkButton ID="btnLogout" runat="server"
                    CssClass="logout-btn"
                    OnClick="btnLogout_Click">
                    <i class="bi bi-box-arrow-left"></i> Logout
                </asp:LinkButton>
            </div>

        </aside>


        <!-- ================================================= -->
        <!-- MAIN CONTENT -->
        <!-- ================================================= -->

        <main class="main-content">

            <!-- Top Bar -->
            <div class="topbar">

                <button type="button" class="menu-toggle" onclick="toggleSidebar()">
                    <i class="bi bi-list"></i>
                </button>

                <div class="topbar-date">
                    <i class="bi bi-calendar3"></i>
                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                </div>

                <div class="topbar-user">
                    <div class="user-avatar">
                        <asp:Label ID="lblInitial" runat="server"></asp:Label>
                    </div>
                    <span>
                        <asp:Label ID="lblTopName" runat="server"></asp:Label>
                    </span>
                </div>

            </div>


            <!-- Welcome Banner -->
            <div class="welcome-banner">

                <div>
                    <p class="welcome-small">
                        <asp:Label ID="lblGreeting" runat="server"></asp:Label>
                    </p>

                    <h1>
                        Welcome, <asp:Label ID="lblWelcomeName" runat="server"></asp:Label>!
                    </h1>

                    <p class="welcome-text">
                        Here is an overview of your farm. Use SmartAgri's AI tools
                        to make smarter decisions today.
                    </p>
                </div>

                <i class="bi bi-flower2 welcome-icon"></i>

            </div>


            <!-- Statistic Cards -->
            <div class="row g-4 mb-4">

                <div class="col-md-6 col-xl-3">
                    <div class="stat-card">
                        <div class="stat-icon"><i class="bi bi-house-door"></i></div>
                        <div>
                            <h3><asp:Label ID="lblFarms" runat="server" Text="0"></asp:Label></h3>
                            <p>My Farms</p>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-3">
                    <div class="stat-card">
                        <div class="stat-icon"><i class="bi bi-flower1"></i></div>
                        <div>
                            <h3><asp:Label ID="lblCrops" runat="server" Text="0"></asp:Label></h3>
                            <p>Active Crops</p>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-3">
                    <div class="stat-card">
                        <div class="stat-icon"><i class="bi bi-shield-check"></i></div>
                        <div>
                            <h3><asp:Label ID="lblScans" runat="server" Text="0"></asp:Label></h3>
                            <p>Disease Scans</p>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-3">
                    <div class="stat-card">
                        <div class="stat-icon"><i class="bi bi-graph-up"></i></div>
                        <div>
                            <h3><asp:Label ID="lblYield" runat="server" Text="0"></asp:Label></h3>
                            <p>Predicted Yield (kg)</p>
                        </div>
                    </div>
                </div>

            </div>


            <!-- Quick Actions -->
            <h4 class="section-title">Quick Actions</h4>

            <div class="row g-4 mb-4">

                <div class="col-md-6 col-xl-3">
                    <a href="CropAI.aspx" class="action-card">
                        <div class="feature-icon"><i class="bi bi-flower1"></i></div>
                        <h5>Crop Recommendation</h5>
                        <p>Find the best crop for your soil and weather.</p>
                    </a>
                </div>

                <div class="col-md-6 col-xl-3">
                    <a href="DiseaseDetection.aspx" class="action-card">
                        <div class="feature-icon"><i class="bi bi-shield-check"></i></div>
                        <h5>Detect Disease</h5>
                        <p>Upload a leaf photo and check for plant disease.</p>
                    </a>
                </div>

                <div class="col-md-6 col-xl-3">
                    <a href="Irrigation.aspx" class="action-card">
                        <div class="feature-icon"><i class="bi bi-droplet"></i></div>
                        <h5>Smart Irrigation</h5>
                        <p>Get watering advice for your crops.</p>
                    </a>
                </div>

                <div class="col-md-6 col-xl-3">
                    <a href="YieldPrediction.aspx" class="action-card">
                        <div class="feature-icon"><i class="bi bi-graph-up"></i></div>
                        <h5>Predict Yield</h5>
                        <p>Estimate your expected harvest.</p>
                    </a>
                </div>

            </div>


            <!-- Recent Activity -->
            <h4 class="section-title">Recent Activity</h4>

            <div class="activity-card">

                <div class="activity-item">
                    <i class="bi bi-check-circle-fill"></i>
                    <span>Your account was created successfully.</span>
                </div>

                <div class="activity-item">
                    <i class="bi bi-info-circle-fill"></i>
                    <span>Add your farm details in <b>My Farm</b> to get better recommendations.</span>
                </div>

            </div>

        </main>

    </div>

</form>

<!-- Bootstrap JavaScript -->
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

<script>
    function toggleSidebar() {
        document.getElementById("sidebar").classList.toggle("show");
    }
</script>

</body>
</html>
