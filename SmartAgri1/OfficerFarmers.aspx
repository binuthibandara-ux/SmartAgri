
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="OfficerFarmers.aspx.cs"
    Inherits="SmartAgri1.OfficerFarmers" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Farmer Monitoring | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />

    <style>
        body {
            background: #f4f7f3;
            font-family: Arial, sans-serif;
            color: #26352b;
            margin: 0;
        }

        /* SIDEBAR */
        .sidebar {
            width: 250px;
            height: 100vh;
            position: fixed;
            top: 0;
            left: 0;
            background: #194d2b;
            color: white;
            padding: 25px 15px;
            overflow-y: auto;
            z-index: 1000;
        }

        .brand {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 5px 12px 30px;
            border-bottom: 1px solid rgba(255,255,255,.15);
            margin-bottom: 25px;
        }

        .brand i {
            font-size: 30px;
            color: #a9d18e;
        }

        .brand h4 {
            margin: 0;
            font-weight: 700;
        }

        .sidebar-label {
            font-size: 11px;
            color: #b9d1bd;
            text-transform: uppercase;
            letter-spacing: 1px;
            padding: 0 12px;
            margin-bottom: 12px;
        }

        .sidebar a {
            display: flex;
            align-items: center;
            gap: 13px;
            color: #e2eee4;
            text-decoration: none;
            padding: 13px 14px;
            border-radius: 8px;
            margin-bottom: 7px;
            font-size: 14px;
            transition: .2s;
        }

        .sidebar a:hover {
            background: #28643b;
            color: white;
        }

        .sidebar a.active {
            background: #347c49;
            color: white;
            font-weight: 600;
        }

        .sidebar a i {
            font-size: 18px;
        }

        .sidebar-bottom {
            border-top: 1px solid rgba(255,255,255,.15);
            margin-top: 30px;
            padding-top: 15px;
        }

        /* MAIN CONTENT */
        .main-content {
            margin-left: 250px;
            padding: 35px;
        }

        .page-heading {
            margin-bottom: 25px;
        }

        .page-heading h2 {
            font-weight: 700;
            color: #245c35;
        }

        .summary-card, .content-card {
            background: white;
            border-radius: 14px;
            padding: 23px;
            box-shadow: 0 3px 15px rgba(0,0,0,.05);
            border: 1px solid #e8eee8;
            height: 100%;
        }

        .summary-number {
            font-size: 30px;
            font-weight: 700;
            color: #267342;
        }

        .summary-icon {
            font-size: 27px;
            color: #267342;
        }

        .section-title {
            font-size: 19px;
            font-weight: 700;
            margin-bottom: 18px;
        }

        .table th {
            background: #edf5ee;
            color: #315a3c;
            white-space: nowrap;
        }

        .table td, .table th {
            padding: 13px;
            vertical-align: middle;
        }

        .btn-view {
            background: #267342;
            color: white;
            border-radius: 7px;
            padding: 7px 14px;
            border: none;
        }

        .btn-view:hover {
            background: #19562e;
            color: white;
        }

        .selected-farmer {
            background: #edf7ef;
            border-left: 4px solid #267342;
            padding: 15px;
            border-radius: 7px;
            margin-bottom: 18px;
        }

        /* MOBILE */
        @media(max-width: 768px) {
            .sidebar {
                width: 100%;
                height: auto;
                position: relative;
            }

            .main-content {
                margin-left: 0;
                padding: 18px;
            }

            .brand {
                padding-bottom: 15px;
                margin-bottom: 15px;
            }
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <!-- SIDEBAR -->
    <aside class="sidebar">

        <div class="brand">
            <i class="bi bi-flower1"></i>
            <h4>SmartAgri</h4>
        </div>

        <div class="sidebar-label">Officer Menu</div>

        <a href="AgricultureOfficerDashboard.aspx">
            <i class="bi bi-grid-1x2-fill"></i>
            Dashboard
        </a>

        <a href="OfficerFarmers.aspx" class="active">
            <i class="bi bi-people-fill"></i>
            Farmer Monitoring
        </a>

        <a href="OfficerCropHealth.aspx">
            <i class="bi bi-heart-pulse-fill"></i>
            Crop Health
        </a>

        <a href="OfficerRecommendations.aspx">
            <i class="bi bi-lightbulb-fill"></i>
            Recommendations
        </a>

        <a href="OfficerNotifications.aspx">
            <i class="bi bi-bell-fill"></i>
            Notifications
        </a>

        <a href="OfficerReports.aspx">
            <i class="bi bi-file-earmark-bar-graph-fill"></i>
            Reports
        </a>

        <div class="sidebar-bottom">
            <a href="Login.aspx">
                <i class="bi bi-box-arrow-right"></i>
                Logout
            </a>
        </div>

    </aside>

    <!-- MAIN CONTENT -->
    <main class="main-content">

        <div class="page-heading">
            <h2>
                <i class="bi bi-people-fill"></i>
                Farmer Monitoring
            </h2>
            <p class="text-muted">
                View your assigned farmers and their registered farms.
            </p>
        </div>

        <!-- SUMMARY CARDS -->
        <div class="row g-3 mb-4">

            <div class="col-md-6">
                <div class="summary-card">
                    <i class="bi bi-people-fill summary-icon"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblTotalFarmers"
                            runat="server" Text="0" />
                    </div>
                    <div class="text-muted">Assigned Farmers</div>
                </div>
            </div>

            <div class="col-md-6">
                <div class="summary-card">
                    <i class="bi bi-house-fill summary-icon"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblTotalFarms"
                            runat="server" Text="0" />
                    </div>
                    <div class="text-muted">Total Farms</div>
                </div>
            </div>

        </div>

        <!-- FARMERS TABLE -->
        <div class="content-card mb-4">

            <h4 class="section-title">
                <i class="bi bi-person-lines-fill"></i>
                My Assigned Farmers
            </h4>

            <div class="table-responsive">

                <asp:GridView ID="gvFarmers" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover"
                    GridLines="None"
                    DataKeyNames="FarmerID"
                    OnSelectedIndexChanged="gvFarmers_SelectedIndexChanged"
                    EmptyDataText="No farmers are currently assigned to you.">

                    <Columns>

                        <asp:BoundField DataField="FarmerID"
                            HeaderText="Farmer ID" />

                        <asp:BoundField DataField="FarmerName"
                            HeaderText="Farmer Name" />

                        <asp:BoundField DataField="Phone"
                            HeaderText="Phone" />

                        <asp:BoundField DataField="District"
                            HeaderText="District" />

                        <asp:BoundField DataField="FarmCount"
                            HeaderText="Number of Farms" />

                        <asp:CommandField ShowSelectButton="True"
                            SelectText="View Farms"
                            ButtonType="Button"
                            ControlStyle-CssClass="btn-view" />

                    </Columns>

                </asp:GridView>

            </div>
        </div>

        <!-- FARM DETAILS -->
        <div class="content-card">

            <h4 class="section-title">
                <i class="bi bi-houses-fill"></i>
                Farmer's Farm Details
            </h4>

            <asp:Label ID="lblSelectedFarmer"
                runat="server"
                CssClass="selected-farmer d-block"
                Text="Select a farmer above to view their farms." />

            <div class="table-responsive">

                <asp:GridView ID="gvFarms" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover"
                    GridLines="None"
                    EmptyDataText="No farms registered for this farmer.">

                    <Columns>

                        <asp:BoundField DataField="FarmName"
                            HeaderText="Farm Name" />

                        <asp:BoundField DataField="Location"
                            HeaderText="Location" />

                        <asp:BoundField DataField="District"
                            HeaderText="District" />

                        <asp:BoundField DataField="TotalArea"
                            HeaderText="Total Area"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField DataField="AreaUnit"
                            HeaderText="Area Unit" />

                    </Columns>

                </asp:GridView>

            </div>
        </div>

        <!-- RECORD FARMER MONITORING -->
<asp:Panel ID="pnlMonitoring" runat="server"
    Visible="false"
    CssClass="content-card mt-4">

    <h4 class="section-title">
        <i class="bi bi-clipboard-check"></i>
        Record Farmer Monitoring
    </h4>

    <div class="mb-3">
        <label class="form-label">Monitoring Date</label>

        <asp:TextBox ID="txtMonitoringDate"
            runat="server"
            TextMode="Date"
            CssClass="form-control" />
    </div>

    <div class="mb-3">
        <label class="form-label">Crop Health Status</label>

        <asp:DropDownList ID="ddlCropHealthStatus"
            runat="server"
            CssClass="form-select">

            <asp:ListItem Text="Select Status" Value="" />
            <asp:ListItem Text="Healthy" Value="Healthy" />
            <asp:ListItem Text="Needs Attention" Value="Needs Attention" />
            <asp:ListItem Text="Critical" Value="Critical" />

        </asp:DropDownList>
    </div>

    <div class="mb-3">
        <label class="form-label">Monitoring Notes</label>

        <asp:TextBox ID="txtMonitoringNotes"
            runat="server"
            TextMode="MultiLine"
            Rows="4"
            CssClass="form-control"
            placeholder="Enter observations about the farmer or crops..." />
    </div>

    <div class="form-check mb-3">
        <asp:CheckBox ID="chkFollowUp"
            runat="server"
            CssClass="form-check-input"
            Text=" Follow-up required" />
    </div>

    <asp:Button ID="btnSaveMonitoring"
        runat="server"
        Text="Save Monitoring Record"
        CssClass="btn btn-success"
        OnClick="btnSaveMonitoring_Click" />

    <asp:Label ID="lblMonitoringMessage"
        runat="server"
        CssClass="d-block mt-3" />

</asp:Panel>

        <div class="mt-4 text-muted small">
            SmartAgri Agricultural Officer Portal
        </div>

    </main>

</form>
</body>
</html>
