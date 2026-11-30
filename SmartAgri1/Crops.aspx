
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Crops.aspx.cs"
    Inherits="SmartAgri1.Crops" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Crops | SmartAgri Admin</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />
    <link href="css/Crops.css" rel="stylesheet" />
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
            <i class="bi bi-grid"></i><span>Dashboard</span>
        </a>
        <a href="Users.aspx" class="nav-link">
            <i class="bi bi-people"></i><span>Users</span>
        </a>
        <a href="Farmers.aspx" class="nav-link">
            <i class="bi bi-person-vcard"></i><span>Farmers</span>
        </a>
        <a href="Crops.aspx" class="nav-link active">
            <i class="bi bi-flower1"></i><span>Crops</span>
        </a>
        <a href="AIActivity.aspx" class="nav-link">
            <i class="bi bi-robot"></i><span>AI Activity</span>
        </a>
        <a href="Reports.aspx" class="nav-link">
            <i class="bi bi-file-earmark-bar-graph"></i><span>Reports</span>
        </a>
        <a href="Notifications.aspx" class="nav-link">
            <i class="bi bi-bell"></i><span>Notifications</span>
        </a>

        <div class="sidebar-bottom">
            <a href="Login.aspx" class="nav-link logout">
                <i class="bi bi-box-arrow-right"></i><span>Logout</span>
            </a>
        </div>
    </aside>

    <!-- MAIN CONTENT -->
    <main class="main-content">

        <header class="topbar">
            <div>
                <h5>Crop Management</h5>
                <p>Manage crop information in SmartAgri</p>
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
                    <h2>Crop Management</h2>
                    <p>Add, update, view and remove crop information.</p>
                </div>

                <asp:Button ID="btnAddCrop" runat="server"
                    Text="+ Add New Crop"
                    CssClass="btn-add"
                    OnClick="btnAddCrop_Click" />
            </div>

            <!-- SUMMARY -->
            <div class="summary-grid">

                <div class="summary-card">
                    <div class="summary-icon">
                        <i class="bi bi-flower1"></i>
                    </div>
                    <div>
                        <p>Total Crops</p>
                        <h3>
                            <asp:Label ID="lblTotalCrops" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="summary-card">
                    <div class="summary-icon">
                        <i class="bi bi-tags"></i>
                    </div>
                    <div>
                        <p>Crop Categories</p>
                        <h3>
                            <asp:Label ID="lblTotalCategories" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="summary-card">
                    <div class="summary-icon">
                        <i class="bi bi-calendar-check"></i>
                    </div>
                    <div>
                        <p>Average Growing Period</p>
                        <h3>
                            <asp:Label ID="lblAverageGrowingDays" runat="server" Text="0" />
                            <small>days</small>
                        </h3>
                    </div>
                </div>

            </div>

            <!-- CROPS TABLE -->
            <div class="content-card">

                <div class="table-heading">
                    <div>
                        <h4>Registered Crops</h4>
                        <p>Crop details stored in the SmartAgri database.</p>
                    </div>
                </div>

                <!-- SEARCH -->
                <div class="filter-section">
                    <div class="search-box">
                        <i class="bi bi-search"></i>
                        <asp:TextBox ID="txtSearch" runat="server"
                            CssClass="form-control"
                            placeholder="Search crop name or category..." />
                    </div>

                    <asp:Button ID="btnSearch" runat="server"
                        Text="Search"
                        CssClass="btn-search"
                        OnClick="btnSearch_Click" />

                    <asp:Button ID="btnClear" runat="server"
                        Text="Clear"
                        CssClass="btn-clear"
                        OnClick="btnClear_Click" />
                </div>

                <!-- GRIDVIEW -->
                <div class="table-responsive">

                    <asp:GridView ID="gvCrops" runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table crops-table"
                        GridLines="None"
                        DataKeyNames="CropID"
                        EmptyDataText="No crops found."
                        OnRowCommand="gvCrops_RowCommand">

                        <Columns>

                            <asp:BoundField DataField="CropID"
                                HeaderText="ID" />

                            <asp:BoundField DataField="CropName"
                                HeaderText="Crop Name" />

                            <asp:BoundField DataField="ScientificName"
                                HeaderText="Scientific Name" />

                            <asp:BoundField DataField="CropCategory"
                                HeaderText="Category" />

                            <asp:BoundField DataField="GrowingPeriodDays"
                                HeaderText="Growing Period (Days)" />

                            <asp:TemplateField HeaderText="Description">
                                <ItemTemplate>
                                    <span class="description-text">
                                        <%# Eval("Description") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>

                                    <asp:LinkButton ID="btnEdit" runat="server"
                                        CssClass="action-btn edit-btn"
                                        CommandName="EditCrop"
                                        CommandArgument='<%# Eval("CropID") %>'
                                        CausesValidation="false"
                                        ToolTip="Edit Crop">
                                        <i class="bi bi-pencil-square"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CssClass="action-btn delete-btn"
                                        CommandName="DeleteCrop"
                                        CommandArgument='<%# Eval("CropID") %>'
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Are you sure you want to remove this crop?');"
                                        ToolTip="Remove Crop">
                                        <i class="bi bi-trash"></i>
                                    </asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>

                </div>
            </div>

            <!-- ADD / EDIT CROP FORM -->
            <asp:Panel ID="pnlCropForm" runat="server"
                CssClass="content-card crop-form-card"
                Visible="false">

                <div class="table-heading">
                    <h4>
                        <asp:Label ID="lblFormTitle" runat="server"
                            Text="Add New Crop" />
                    </h4>
                    <p>Enter the crop information below.</p>
                </div>

                <asp:HiddenField ID="hfCropID" runat="server" />

                <div class="form-grid">

                    <div class="form-group">
                        <label>Crop Name *</label>
                        <asp:TextBox ID="txtCropName" runat="server"
                            CssClass="form-control"
                            placeholder="e.g. Rice" />
                    </div>

                    <div class="form-group">
                        <label>Scientific Name</label>
                        <asp:TextBox ID="txtScientificName" runat="server"
                            CssClass="form-control"
                            placeholder="e.g. Oryza sativa" />
                    </div>

                    <div class="form-group">
                        <label>Crop Category *</label>
                        <asp:TextBox ID="txtCropCategory" runat="server"
                            CssClass="form-control"
                            placeholder="e.g. Cereal" />
                    </div>

                    <div class="form-group">
                        <label>Growing Period (Days) *</label>
                        <asp:TextBox ID="txtGrowingPeriod" runat="server"
                            CssClass="form-control"
                            TextMode="Number"
                            placeholder="e.g. 120" />
                    </div>

                    <div class="form-group full-width">
                        <label>Description</label>
                        <asp:TextBox ID="txtDescription" runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="4"
                            placeholder="Enter crop description..." />
                    </div>

                </div>

                <div class="form-actions">
                    <asp:Button ID="btnSaveCrop" runat="server"
                        Text="Save Crop"
                        CssClass="btn-add"
                        OnClick="btnSaveCrop_Click" />

                    <asp:Button ID="btnCancel" runat="server"
                        Text="Cancel"
                        CssClass="btn-cancel"
                        CausesValidation="false"
                        OnClick="btnCancel_Click" />
                </div>

                <asp:Label ID="lblMessage" runat="server"
                    CssClass="form-message" />

            </asp:Panel>

        </section>
    </main>
</div>

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</form>
</body>
</html>

