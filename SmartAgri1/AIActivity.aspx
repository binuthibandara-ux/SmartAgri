
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AIActivity.aspx.cs" Inherits="SmartAgri1.AIActivity" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>AI Activity | SmartAgri Admin</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />

    <link href="css/AIActivity.css" rel="stylesheet" />

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</head>
<body>
<form id="form1" runat="server">

    <div class="admin-layout">

        <!-- SIDEBAR -->
        <aside class="sidebar">
            <div class="brand">
                <i class="bi bi-flower1"></i>
                <span>SmartAgri</span>
            </div>

            <div class="sidebar-label">ADMIN MENU</div>

            <a href="AdminDashboard.aspx" class="nav-link">
                <i class="bi bi-grid"></i> Dashboard
            </a>

            <a href="Users.aspx" class="nav-link">
                <i class="bi bi-people"></i> Users
            </a>

            <a href="Farmers.aspx" class="nav-link">
                <i class="bi bi-person-badge"></i> Farmers
            </a>

            <a href="Crops.aspx" class="nav-link">
                <i class="bi bi-flower2"></i> Crops
            </a>

            <a href="AIActivity.aspx" class="nav-link active">
                <i class="bi bi-cpu"></i> AI Activity
            </a>

            <a href="Reports.aspx" class="nav-link">
                <i class="bi bi-file-earmark-bar-graph"></i> Reports
            </a>

            <a href="Notifications.aspx" class="nav-link">
                <i class="bi bi-bell"></i> Notifications
            </a>

            <div class="sidebar-bottom">
                <a href="Login.aspx" class="nav-link">
                    <i class="bi bi-box-arrow-right"></i> Logout
                </a>
            </div>
        </aside>

        <!-- MAIN CONTENT -->
        <main class="main-content">

            <div class="topbar">
                <div>
                    <h5>AI Activity Management</h5>
                    <small>Monitor SmartAgri AI predictions and detection records</small>
                </div>

                <div class="admin-profile">
                    <i class="bi bi-person-circle"></i>
                    <span>Administrator</span>
                </div>
            </div>

            <div class="page-content">

                <div class="page-heading">
                    <div>
                        <h2>AI Activity</h2>
                        <p>View and monitor all AI-generated activities.</p>
                    </div>
                </div>

                <!-- SUMMARY CARDS -->
                <div class="summary-grid">

                    <div class="summary-card">
                        <div class="summary-icon green">
                            <i class="bi bi-cpu"></i>
                        </div>
                        <div>
                            <span>Total AI Activities</span>
                            <h3><asp:Label ID="lblTotalActivities" runat="server" Text="0" /></h3>
                        </div>
                    </div>

                    <div class="summary-card">
                        <div class="summary-icon blue">
                            <i class="bi bi-flower2"></i>
                        </div>
                        <div>
                            <span>Crop Recommendations</span>
                            <h3><asp:Label ID="lblCropCount" runat="server" Text="0" /></h3>
                        </div>
                    </div>

                    <div class="summary-card">
                        <div class="summary-icon orange">
                            <i class="bi bi-graph-up-arrow"></i>
                        </div>
                        <div>
                            <span>Yield Predictions</span>
                            <h3><asp:Label ID="lblYieldCount" runat="server" Text="0" /></h3>
                        </div>
                    </div>

                    <div class="summary-card">
                        <div class="summary-icon red">
                            <i class="bi bi-shield-check"></i>
                        </div>
                        <div>
                            <span>Disease Detections</span>
                            <h3><asp:Label ID="lblDiseaseCount" runat="server" Text="0" /></h3>
                        </div>
                    </div>

                </div>

                <!-- MESSAGE -->
                <asp:Label ID="lblMessage" runat="server" CssClass="alert-message" />

                <!-- FILTERS -->
                <div class="filter-card">
                    <div class="filter-heading">
                        <h5><i class="bi bi-funnel"></i> Filter AI Activities</h5>
                    </div>

                    <div class="filter-grid">

                        <div>
                            <label>Search farmer or result</label>
                            <asp:TextBox ID="txtSearch" runat="server"
                                CssClass="form-control"
                                placeholder="Enter farmer name or result" />
                        </div>

                        <div>
                            <label>From date</label>
                            <asp:TextBox ID="txtFromDate" runat="server"
                                TextMode="Date" CssClass="form-control" />
                        </div>

                        <div>
                            <label>To date</label>
                            <asp:TextBox ID="txtToDate" runat="server"
                                TextMode="Date" CssClass="form-control" />
                        </div>

                        <div class="filter-buttons">
                            <asp:Button ID="btnSearch" runat="server"
                                Text="Search"
                                CssClass="btn btn-success"
                                OnClick="btnSearch_Click" />

                            <asp:Button ID="btnClear" runat="server"
                                Text="Clear"
                                CssClass="btn btn-outline-secondary"
                                OnClick="btnClear_Click"
                                CausesValidation="false" />
                        </div>

                    </div>
                </div>

                <!-- TABS -->
                <div class="activity-card">

                    <ul class="nav nav-tabs activity-tabs" role="tablist">

                        <li class="nav-item">
                            <button class="nav-link active" data-bs-toggle="tab"
                                data-bs-target="#cropTab" type="button" role="tab">
                                <i class="bi bi-flower2"></i> Crop Recommendations
                            </button>
                        </li>

                        <li class="nav-item">
                            <button class="nav-link" data-bs-toggle="tab"
                                data-bs-target="#yieldTab" type="button" role="tab">
                                <i class="bi bi-graph-up"></i> Yield Predictions
                            </button>
                        </li>

                        <li class="nav-item">
                            <button class="nav-link" data-bs-toggle="tab"
                                data-bs-target="#diseaseTab" type="button" role="tab">
                                <i class="bi bi-shield-check"></i> Disease Detection
                            </button>
                        </li>

                    </ul>

                    <div class="tab-content">

                        <!-- CROP RECOMMENDATIONS -->
                        <div class="tab-pane fade show active" id="cropTab" role="tabpanel">

                            <div class="table-heading">
                                <h5>Crop Recommendation History</h5>
                                <span>AI-generated crop suggestions</span>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvCropRecommendations" runat="server"
                                    AutoGenerateColumns="False"
                                    CssClass="table activity-table"
                                    GridLines="None"
                                    EmptyDataText="No crop recommendations found."
                                    ShowHeaderWhenEmpty="true">
                                    <Columns>
                                        <asp:BoundField DataField="ActivityID" HeaderText="ID" />
                                        <asp:BoundField DataField="FarmerName" HeaderText="Farmer" />
                                        <asp:BoundField DataField="FarmName" HeaderText="Farm" />
                                        <asp:BoundField DataField="FieldName" HeaderText="Field" />
                                        <asp:BoundField DataField="PredictionResult" HeaderText="Recommended Crop" />
                                        <asp:BoundField DataField="Confidence" HeaderText="Confidence" DataFormatString="{0:N2}%" />
                                        <asp:BoundField DataField="ActivityDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy HH:mm}" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <!-- YIELD PREDICTIONS -->
                        <div class="tab-pane fade" id="yieldTab" role="tabpanel">

                            <div class="table-heading">
                                <h5>Yield Prediction History</h5>
                                <span>AI-generated yield estimates</span>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvYieldPredictions" runat="server"
                                    AutoGenerateColumns="False"
                                    CssClass="table activity-table"
                                    GridLines="None"
                                    EmptyDataText="No yield predictions found."
                                    ShowHeaderWhenEmpty="true">
                                    <Columns>
                                        <asp:BoundField DataField="ActivityID" HeaderText="ID" />
                                        <asp:BoundField DataField="FarmerName" HeaderText="Farmer" />
                                        <asp:BoundField DataField="FarmName" HeaderText="Farm" />
                                        <asp:BoundField DataField="FieldName" HeaderText="Field" />
                                        <asp:BoundField DataField="CropName" HeaderText="Crop" />
                                        <asp:BoundField DataField="PredictedYield" HeaderText="Predicted Yield" DataFormatString="{0:N2}" />
                                        <asp:BoundField DataField="YieldUnit" HeaderText="Unit" />
                                        <asp:BoundField DataField="Confidence" HeaderText="Confidence" DataFormatString="{0:N2}%" />
                                        <asp:BoundField DataField="ActivityDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy HH:mm}" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <!-- DISEASE DETECTION -->
                        <div class="tab-pane fade" id="diseaseTab" role="tabpanel">

                            <div class="table-heading">
                                <h5>Disease Detection History</h5>
                                <span>AI-generated plant disease results</span>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvDiseaseRecords" runat="server"
                                    AutoGenerateColumns="False"
                                    CssClass="table activity-table"
                                    GridLines="None"
                                    EmptyDataText="No disease detection records found."
                                    ShowHeaderWhenEmpty="true">
                                    <Columns>
                                        <asp:BoundField DataField="ActivityID" HeaderText="ID" />
                                        <asp:BoundField DataField="FarmerName" HeaderText="Farmer" />
                                        <asp:BoundField DataField="FarmName" HeaderText="Farm" />
                                        <asp:BoundField DataField="FieldName" HeaderText="Field" />
                                        <asp:BoundField DataField="CropName" HeaderText="Crop" />
                                        <asp:BoundField DataField="PredictionResult" HeaderText="Detected Disease" />
                                        <asp:BoundField DataField="Confidence" HeaderText="Confidence" DataFormatString="{0:N2}%" />
                                        <asp:BoundField DataField="CaseStatus" HeaderText="Case Status" />
                                        <asp:BoundField DataField="ActivityDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy HH:mm}" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                    </div>
                </div>

                <div class="footer-text">
                    SmartAgri Admin Panel © 2026
                </div>

            </div>
        </main>
    </div>

</form>
</body>
</html>

