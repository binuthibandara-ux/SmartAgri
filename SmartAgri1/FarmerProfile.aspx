
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="FarmerProfile.aspx.cs"
    Inherits="SmartAgri1.FarmerProfile" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>Farmer Profile | SmartAgri Admin</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />

    <link href="css/FarmerProfile.css" rel="stylesheet" />
</head>

<body>
<form id="form1" runat="server">

<div class="admin-layout">

    <!-- SIDEBAR -->
    <aside class="sidebar">

        <div class="brand">
            <img src="Images/agrilogo.png" alt="SmartAgri Logo" />
            <span>SmartAgri</span>
        </div>

        <div class="sidebar-label">MAIN MENU</div>

        <a href="AdminDashboard.aspx" class="nav-link">
            <i class="bi bi-grid"></i>
            <span>Dashboard</span>
        </a>

        <a href="Users.aspx" class="nav-link">
            <i class="bi bi-people"></i>
            <span>Users</span>
        </a>

        <a href="Farmers.aspx" class="nav-link active">
            <i class="bi bi-person-vcard"></i>
            <span>Farmers</span>
        </a>

        <a href="Crops.aspx" class="nav-link">
            <i class="bi bi-flower1"></i>
            <span>Crops</span>
        </a>

        <a href="AIActivity.aspx" class="nav-link">
            <i class="bi bi-robot"></i>
            <span>AI Activity</span>
        </a>

        <a href="AdminReports.aspx" class="nav-link">
            <i class="bi bi-file-earmark-bar-graph"></i>
            <span>Reports</span>
        </a>

        <a href="Notifications.aspx" class="nav-link">
            <i class="bi bi-bell"></i>
            <span>Notifications</span>
        </a>

        <div class="sidebar-bottom">
            <a href="Login.aspx" class="nav-link logout">
                <i class="bi bi-box-arrow-right"></i>
                <span>Logout</span>
            </a>
        </div>

    </aside>

    <!-- MAIN CONTENT -->
    <main class="main-content">

        <header class="topbar">
            <div>
                <h5>Farmer Management</h5>
                <p>View registered farmer information</p>
            </div>

            <div class="admin-profile">
                <div class="admin-icon">
                    <i class="bi bi-person-fill"></i>
                </div>
                <div>
                    <strong>Administrator</strong>
                    <small>Admin</small>
                </div>
            </div>
        </header>

        <section class="page-content">

            <!-- PAGE HEADING -->
            <div class="page-heading">
                <div>
                    <h2>Farmer Profile</h2>
                    <p>View personal information, farms and registered fields.</p>
                </div>

                <asp:HyperLink ID="lnkBack"
                    runat="server"
                    NavigateUrl="Farmers.aspx"
                    CssClass="back-btn">
                    <i class="bi bi-arrow-left"></i>
                    Back to Farmers
                </asp:HyperLink>
            </div>

            <asp:Label ID="lblError"
                runat="server"
                CssClass="error-message"
                Visible="false" />

            <asp:Panel ID="pnlProfile" runat="server">

                <!-- FARMER PROFILE HEADER -->
                <div class="profile-card">

                    <div class="profile-avatar">
                        <i class="bi bi-person-fill"></i>
                    </div>

                    <div class="profile-heading">
                        <h3>
                            <asp:Label ID="lblFarmerName"
                                runat="server" />
                        </h3>

                        <p>
                            Farmer ID:
                            <asp:Label ID="lblFarmerID"
                                runat="server" />
                        </p>

                        <span class="profile-status">
                            <i class="bi bi-check-circle-fill"></i>
                            Registered Farmer
                        </span>
                    </div>

                </div>

                <!-- FARMER STATISTICS -->
                <div class="summary-grid">

                    <div class="summary-card">
                        <div class="summary-icon green">
                            <i class="bi bi-house-fill"></i>
                        </div>
                        <div>
                            <p>Total Farms</p>
                            <h3>
                                <asp:Label ID="lblTotalFarms"
                                    runat="server" Text="0" />
                            </h3>
                        </div>
                    </div>

                    <div class="summary-card">
                        <div class="summary-icon blue">
                            <i class="bi bi-grid-fill"></i>
                        </div>
                        <div>
                            <p>Total Fields</p>
                            <h3>
                                <asp:Label ID="lblTotalFields"
                                    runat="server" Text="0" />
                            </h3>
                        </div>
                    </div>

                </div>

                <!-- PERSONAL INFORMATION -->
                <div class="content-card">

                    <div class="section-heading">
                        <i class="bi bi-person-lines-fill"></i>
                        <h4>Personal Information</h4>
                    </div>

                    <div class="details-grid">

                        <div class="detail-item">
                            <span>First Name</span>
                            <strong>
                                <asp:Label ID="lblFirstName"
                                    runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span>Last Name</span>
                            <strong>
                                <asp:Label ID="lblLastName"
                                    runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span>Email Address</span>
                            <strong>
                                <asp:Label ID="lblEmail"
                                    runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span>Phone Number</span>
                            <strong>
                                <asp:Label ID="lblPhone"
                                    runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span>District</span>
                            <strong>
                                <asp:Label ID="lblDistrict"
                                    runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span>Username</span>
                            <strong>
                                <asp:Label ID="lblUsername"
                                    runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span>Farmer Registration Date</span>
                            <strong>
                                <asp:Label ID="lblCreatedAt"
                                    runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span>Account Registration Date</span>
                            <strong>
                                <asp:Label ID="lblAccountCreatedAt"
                                    runat="server" />
                            </strong>
                        </div>

                    </div>
                </div>

                <!-- REGISTERED FARMS -->
                <div class="content-card">

                    <div class="section-heading">
                        <i class="bi bi-houses-fill"></i>
                        <h4>Registered Farms</h4>
                    </div>

                    <div class="table-responsive">

                        <asp:GridView ID="gvFarms"
                            runat="server"
                            AutoGenerateColumns="False"
                            CssClass="table profile-table"
                            GridLines="None"
                            EmptyDataText="This farmer has not registered any farms.">

                            <Columns>

                                <asp:BoundField DataField="FarmID"
                                    HeaderText="Farm ID" />

                                <asp:BoundField DataField="FarmName"
                                    HeaderText="Farm Name" />

                                <asp:BoundField DataField="Location"
                                    HeaderText="Location" />

                                <asp:BoundField DataField="District"
                                    HeaderText="District" />

                                <asp:BoundField DataField="TotalArea"
                                    HeaderText="Area"
                                    DataFormatString="{0:N2}" />

                                <asp:BoundField DataField="AreaUnit"
                                    HeaderText="Unit" />

                                <asp:BoundField DataField="FieldCount"
                                    HeaderText="Fields" />

                            </Columns>

                        </asp:GridView>

                    </div>
                </div>

                <!-- REGISTERED FIELDS -->
                <div class="content-card">

                    <div class="section-heading">
                        <i class="bi bi-grid-3x3-gap-fill"></i>
                        <h4>Registered Fields</h4>
                    </div>

                    <div class="table-responsive">

                        <asp:GridView ID="gvFields"
                            runat="server"
                            AutoGenerateColumns="False"
                            CssClass="table profile-table"
                            GridLines="None"
                            EmptyDataText="No fields have been registered for this farmer.">

                            <Columns>

                                <asp:BoundField DataField="FieldID"
                                    HeaderText="Field ID" />

                                <asp:BoundField DataField="FieldName"
                                    HeaderText="Field Name" />

                                <asp:BoundField DataField="FarmName"
                                    HeaderText="Farm Name" />

                                <asp:BoundField DataField="Area"
                                    HeaderText="Area"
                                    DataFormatString="{0:N2}" />

                                <asp:BoundField DataField="SoilType"
                                    HeaderText="Soil Type" />

                                <asp:BoundField DataField="Latitude"
                                    HeaderText="Latitude" />

                                <asp:BoundField DataField="Longitude"
                                    HeaderText="Longitude" />

                            </Columns>

                        </asp:GridView>

                    </div>
                </div>

            </asp:Panel>

        </section>

    </main>

</div>

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

</form>
</body>
</html>

