
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="OfficerCropHealth.aspx.cs"
    Inherits="SmartAgri1.OfficerCropHealth" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Crop Health | SmartAgri</title>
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
            overflow-x: hidden;
        }

        /* Sidebar */
        .sidebar {
    width: 250px;
    height: 100vh;
    position: fixed;
    top: 0;
    left: 0;
    background: #194d2b;
    color: white;
    padding: 25px 15px;
    overflow: hidden;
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

        /* Main content */
        .main-content {
            margin-left: 250px;
            padding: 35px;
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

        .summary-icon {
            font-size: 27px;
            color: #267342;
        }

        .summary-number {
            font-size: 30px;
            font-weight: 700;
            color: #267342;
        }

        .section-title {
            font-size: 19px;
            font-weight: 700;
            margin-bottom: 18px;
            color: #245c35;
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
            border: none;
            padding: 7px 13px;
            border-radius: 7px;
        }

        .btn-view:hover {
            background: #19562e;
            color: white;
        }

        .btn-save {
            background: #267342;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 7px;
        }

        .btn-save:hover {
            background: #19562e;
            color: white;
        }

        .disease-image {
            width: 100%;
            max-width: 350px;
            height: 250px;
            object-fit: contain;
            border-radius: 10px;
            background: #f4f7f3;
            border: 1px solid #e5eae5;
        }

        .detail-box {
            background: #edf7ef;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 15px;
        }

        .status-label {
            font-weight: 600;
            color: #315a3c;
        }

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

        <a href="OfficerFarmers.aspx">
            <i class="bi bi-people-fill"></i>
            Farmer Monitoring
        </a>

        <a href="OfficerCropHealth.aspx" class="active">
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

        <div class="page-heading mb-4">
            <h2>
                <i class="bi bi-heart-pulse-fill"></i>
                Crop Health Monitoring
            </h2>

            <p class="text-muted">
                Review farmer disease reports and monitor potential crop health problems.
            </p>
        </div>

        <!-- MESSAGE -->
        <asp:Label ID="lblMessage" runat="server"
            CssClass="d-block mb-3" EnableViewState="false" />

        <!-- SUMMARY CARDS -->
        <div class="row g-3 mb-4">

            <div class="col-md-3 col-sm-6">
                <div class="summary-card">
                    <i class="bi bi-file-earmark-medical summary-icon"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblTotalReports" runat="server" Text="0" />
                    </div>
                    <div class="text-muted">Total Reports</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="summary-card">
                    <i class="bi bi-hourglass-split summary-icon"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblPending" runat="server" Text="0" />
                    </div>
                    <div class="text-muted">Pending Reviews</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="summary-card">
                    <i class="bi bi-check-circle summary-icon"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblReviewed" runat="server" Text="0" />
                    </div>
                    <div class="text-muted">Reviewed Cases</div>
                </div>
            </div>

            <div class="col-md-3 col-sm-6">
                <div class="summary-card">
                    <i class="bi bi-exclamation-triangle summary-icon"></i>
                    <div class="summary-number">
                        <asp:Label ID="lblFollowUp" runat="server" Text="0" />
                    </div>
                    <div class="text-muted">Follow-up Cases</div>
                </div>
            </div>

        </div>

        <!-- DISEASE REPORTS -->
        <div class="content-card mb-4">

            <h4 class="section-title">
                <i class="bi bi-clipboard2-pulse"></i>
                Farmer Disease Reports
            </h4>

            <div class="table-responsive">

                <asp:GridView ID="gvDiseaseReports" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover"
                    GridLines="None"
                    DataKeyNames="DiseaseRecordID"
                    OnSelectedIndexChanged="gvDiseaseReports_SelectedIndexChanged"
                    EmptyDataText="No disease reports found for your assigned farmers.">

                    <Columns>

                        <asp:BoundField DataField="DiseaseRecordID"
                            HeaderText="Report ID" />

                        <asp:BoundField DataField="FarmerName"
                            HeaderText="Farmer" />

                        <asp:BoundField DataField="FarmName"
                            HeaderText="Farm" />

                        <asp:BoundField DataField="CropName"
                            HeaderText="Crop" />

                        <asp:BoundField DataField="DiseaseName"
                            HeaderText="Predicted Disease" />

                        <asp:BoundField DataField="ConfidenceScore"
                            HeaderText="Confidence (%)"
                            DataFormatString="{0:N2}%" />

                        <asp:BoundField DataField="DetectedDate"
                            HeaderText="Reported Date"
                            DataFormatString="{0:dd MMM yyyy}" />

                        <asp:BoundField DataField="CaseStatus"
                            HeaderText="Status" />

                        <asp:CommandField ShowSelectButton="True"
                            SelectText="Review"
                            ButtonType="Button"
                            ControlStyle-CssClass="btn-view" />

                    </Columns>

                </asp:GridView>

            </div>
        </div>

        <!-- REPORT DETAILS -->
        <asp:Panel ID="pnlReview" runat="server"
            Visible="false" CssClass="content-card mb-4">

            <h4 class="section-title">
                <i class="bi bi-search"></i>
                Disease Report Details
            </h4>

            <div class="row g-4">

                <div class="col-lg-5 text-center">

                    <h6 class="mb-3">Uploaded Crop Image</h6>

                    <asp:Image ID="imgDisease" runat="server"
                        CssClass="disease-image"
                        AlternateText="Uploaded crop disease image" />

                </div>

                <div class="col-lg-7">

                    <div class="detail-box">
                        <div class="status-label">Farmer</div>
                        <asp:Label ID="lblFarmer" runat="server" />
                    </div>

                    <div class="detail-box">
                        <div class="status-label">Farm / Crop</div>
                        <asp:Label ID="lblFarmCrop" runat="server" />
                    </div>

                    <div class="detail-box">
                        <div class="status-label">AI Predicted Disease</div>
                        <asp:Label ID="lblDiseaseName" runat="server" />
                    </div>

                    <div class="detail-box">
                        <div class="status-label">AI Confidence Score</div>
                        <asp:Label ID="lblConfidence" runat="server" />
                    </div>

                    <div class="detail-box">
                        <div class="status-label">Initial Recommendation</div>
                        <asp:Label ID="lblRecommendation" runat="server" />
                    </div>

                    <asp:HiddenField ID="hfDiseaseRecordID" runat="server" />

                    <div class="mb-3">
                        <label class="form-label fw-bold">
                            Officer Review Notes
                        </label>

                        <asp:TextBox ID="txtOfficerNotes" runat="server"
                            TextMode="MultiLine"
                            Rows="4"
                            CssClass="form-control"
                            placeholder="Enter your observations and recommendations..." />
                    </div>

                    <div class="mb-3">
                        <label class="form-label fw-bold">
                            Update Case Status
                        </label>

                        <asp:DropDownList ID="ddlCaseStatus" runat="server"
                            CssClass="form-select">

                            <asp:ListItem Text="Pending" Value="Pending" />
                            <asp:ListItem Text="Reviewed" Value="Reviewed" />
                            <asp:ListItem Text="Follow-up Required"
                                Value="Follow-up Required" />

                        </asp:DropDownList>
                    </div>

                    <asp:Button ID="btnSaveReview" runat="server"
                        Text="Save Review"
                        CssClass="btn-save"
                        OnClick="btnSaveReview_Click" />

                </div>

            </div>

        </asp:Panel>

        <div class="mt-4 text-muted small">
            SmartAgri Agricultural Officer Portal
        </div>

    </main>

</form>
</body>
</html>
