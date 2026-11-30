
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Farmers.aspx.cs"
    Inherits="SmartAgri1.Farmers" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Farmers | SmartAgri Admin</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />

    <link href="css/Farmers.css" rel="stylesheet" />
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

        <a href="Reports.aspx" class="nav-link">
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
                <p>Manage and view registered farmer profiles</p>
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

            <!-- PAGE TITLE -->
            <div class="page-heading">
                <div>
                    <h2>Farmers</h2>
                    <p>View farmer information and their registered farms.</p>
                </div>
            </div>

            <!-- SUMMARY CARDS -->
            <div class="summary-grid">

                <div class="summary-card">
                    <div class="summary-icon green">
                        <i class="bi bi-people-fill"></i>
                    </div>
                    <div>
                        <p>Total Farmers</p>
                        <h3><asp:Label ID="lblTotalFarmers" runat="server" Text="0" /></h3>
                    </div>
                </div>

                <div class="summary-card">
                    <div class="summary-icon blue">
                        <i class="bi bi-house-fill"></i>
                    </div>
                    <div>
                        <p>Registered Farms</p>
                        <h3><asp:Label ID="lblTotalFarms" runat="server" Text="0" /></h3>
                    </div>
                </div>

                <div class="summary-card">
        <div class="summary-icon orange">
            <i class="bi bi-grid-fill"></i>
        </div>
        <div>
            <p>Registered Fields</p>
            <h3><asp:Label ID="lblTotalFields" runat="server" Text="0" /></h3>
        </div>
    </div>

     <div class="summary-card">
        <div class="summary-icon red">
            <i class="bi bi-geo-alt-fill"></i>
        </div>
        <div>
            <p>Farmer Districts</p>
            <h3><asp:Label ID="lblTotalDistricts" runat="server" Text="0" /></h3>
        </div>
    </div>

                <div class="summary-card">
                    <div class="summary-icon orange">
                        <i class="bi bi-person-check-fill"></i>
                    </div>
                    <div>
                        <p>Active Farmers</p>
                        <h3><asp:Label ID="lblActiveFarmers" runat="server" Text="0" /></h3>
                    </div>
                </div>

                <div class="summary-card">
                    <div class="summary-icon red">
                        <i class="bi bi-person-x-fill"></i>
                    </div>
                    <div>
                        <p>Inactive Farmers</p>
                        <h3><asp:Label ID="lblInactiveFarmers" runat="server" Text="0" /></h3>
                    </div>
                </div>

            </div>

            <!-- FARMERS TABLE -->
            <div class="content-card">

                <div class="table-heading">
                    <div>
                        <h4>Registered Farmers</h4>
                        <p>Farmer accounts and registered farm details</p>
                    </div>
                </div>

                <!-- SEARCH AND FILTER -->
               <div class="filter-section">

    <div class="search-box">
        <i class="bi bi-search"></i>

        <asp:TextBox ID="txtSearch"
            runat="server"
            CssClass="form-control"
            placeholder="Search name, email or phone..." />
    </div>

    <asp:Button ID="btnSearch"
        runat="server"
        Text="Search"
        CssClass="btn btn-search"
        OnClick="btnSearch_Click" />

    <asp:Button ID="btnClear"
        runat="server"
        Text="Clear"
        CssClass="btn btn-clear"
        OnClick="btnClear_Click" />

</div>

                <!-- GRID VIEW -->
                <div class="table-responsive">

                    <asp:GridView ID="gvFarmers"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table farmers-table"
                        GridLines="None"
                        DataKeyNames="FarmerID"
                        EmptyDataText="No registered farmers found."
                        OnRowCommand="gvFarmers_RowCommand">

                        <Columns>

                            <asp:BoundField DataField="FarmerID"
                                HeaderText="ID" />

                            <asp:BoundField DataField="FullName"
                                HeaderText="Farmer Name" />

                            <asp:BoundField DataField="Email"
                                HeaderText="Email Address" />

                            <asp:BoundField DataField="Phone"
                                HeaderText="Phone" />

                            <asp:BoundField DataField="District"
                                HeaderText="District" />

                            <asp:BoundField DataField="FarmCount"
                                HeaderText="Registered Farms" />

             

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnViewProfile"
                                        runat="server"
                                        CssClass="view-btn"
                                        CommandName="ViewProfile"
                                        CommandArgument='<%# Eval("FarmerID") %>'>
                                        <i class="bi bi-eye"></i> View Profile
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

            

        </section>

    </main>

</div>

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

</form>
</body>
</html>
