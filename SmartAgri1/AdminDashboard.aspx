<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AdminDashboard.aspx.cs"
    Inherits="SmartAgri1.AdminDashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>Admin Dashboard - SmartAgri</title>

    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
        rel="stylesheet" />

    <!-- Reuse the farmer dashboard styles, then add admin extras -->
    <link href="css/FarmerDashboard.css" rel="stylesheet" type="text/css" />
    <link href="css/AdminDashboard.css" rel="stylesheet" type="text/css" />

</head>

<body>

<form id="form1" runat="server">

    <div class="dashboard-wrapper">

        <!-- SIDEBAR -->
        <aside class="sidebar" id="sidebar">

            <div class="sidebar-brand">
                <img src="Images/agrilogo.png" alt="SmartAgri Logo" />
                <span>SmartAgri</span>
            </div>

            <ul class="sidebar-menu">

                <li><a href="AdminDashboard.aspx" class="active">
                    <i class="bi bi-speedometer2"></i> Dashboard</a></li>

                <li><a href="Users.aspx">
                    <i class="bi bi-people"></i> Users</a></li>

                <li><a href="Farmers.aspx">
                    <i class="bi bi-person-badge"></i> Farmers</a></li>

                <li><a href="Crops.aspx">
                    <i class="bi bi-flower1"></i> Crops</a></li>

                <li><a href="AIActivity.aspx">
                    <i class="bi bi-cpu"></i> AI Activity</a></li>

                <li><a href="AdminReports.aspx">
                    <i class="bi bi-file-earmark-bar-graph"></i> Reports</a></li>

                <li><a href="Notifications.aspx">
                    <i class="bi bi-bell"></i> Notifications</a></li>

            </ul>

            <div class="sidebar-footer">
                <asp:LinkButton ID="btnLogout" runat="server"
                    CssClass="logout-btn"
                    OnClick="btnLogout_Click">
                    <i class="bi bi-box-arrow-left"></i> Logout
                </asp:LinkButton>
            </div>

        </aside>


        <!-- MAIN CONTENT -->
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
                        <small class="admin-tag">Admin</small>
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
                        Monitor farmers, farms and AI activity across the SmartAgri system.
                    </p>
                </div>

                <i class="bi bi-shield-lock welcome-icon"></i>

            </div>


            <!-- Statistic Cards -->
            <div class="row g-4 mb-4">

                <div class="col-md-6 col-xl-3">
                    <div class="stat-card">
                        <div class="stat-icon"><i class="bi bi-person-badge"></i></div>
                        <div>
                            <h3><asp:Label ID="lblTotalFarmers" runat="server" Text="0"></asp:Label></h3>
                            <p>Total Farmers</p>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-3">
                    <div class="stat-card">
                        <div class="stat-icon"><i class="bi bi-house-door"></i></div>
                        <div>
                            <h3><asp:Label ID="lblTotalFarms" runat="server" Text="0"></asp:Label></h3>
                            <p>Total Farms</p>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-3">
                    <div class="stat-card">
                        <div class="stat-icon"><i class="bi bi-cpu"></i></div>
                        <div>
                            <h3><asp:Label ID="lblAIPredictions" runat="server" Text="0"></asp:Label></h3>
                            <p>AI Predictions</p>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-xl-3">
                    <div class="stat-card">
                        <div class="stat-icon"><i class="bi bi-people"></i></div>
                        <div>
                            <h3><asp:Label ID="lblActiveUsers" runat="server" Text="0"></asp:Label></h3>
                            <p>Active Users</p>
                        </div>
                    </div>
                </div>

            </div>


            <!-- Recent Users -->
            <h4 class="section-title">Recently Registered Users</h4>

            <div class="data-card">

                <div class="table-responsive">
                    <table class="data-table">
                        <thead>
                            <tr>
                                <th>Username</th>
                                <th>Email</th>
                                <th>Role</th>
                                <th>Status</th>
                                <th>Registered</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptRecentUsers" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# HttpUtility.HtmlEncode(Eval("Username")) %></td>
                                        <td><%# HttpUtility.HtmlEncode(Eval("Email")) %></td>
                                        <td><span class="role-badge"><%# HttpUtility.HtmlEncode(Eval("Role")) %></span></td>
                                        <td>
                                            <span class='status-badge <%# (bool)Eval("IsActive") ? "status-active" : "status-inactive" %>'>
                                                <%# (bool)Eval("IsActive") ? "Active" : "Inactive" %>
                                            </span>
                                        </td>
                                        <td><%# Eval("CreatedAt", "{0:dd MMM yyyy}") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>

                <asp:Label ID="lblNoUsers" runat="server"
                    CssClass="empty-text" Visible="false"
                    Text="No users found."></asp:Label>

            </div>

        </main>

    </div>

</form>

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

<script>
function toggleSidebar() {
    document.getElementById("sidebar").classList.toggle("show");
    }
</script>

</body>
</html>
