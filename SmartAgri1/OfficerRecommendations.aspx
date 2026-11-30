
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="OfficerRecommendations.aspx.cs"
    Inherits="SmartAgri1.OfficerRecommendations" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Crop Recommendations | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
        rel="stylesheet" />

    <link href="css/OfficerRecommendations.css" rel="stylesheet" />
</head>

<body>

<form id="form1" runat="server">

    <!-- Sidebar -->
    <div class="sidebar">

        <div class="brand">
            <i class="bi bi-flower1"></i>
            <span>SmartAgri</span>
        </div>

        <div class="sidebar-menu">

            <a href="AgricultureOfficerDashboard.aspx">
                <i class="bi bi-speedometer2"></i>
                Dashboard
            </a>

            <a href="OfficerFarmers.aspx">
                <i class="bi bi-people"></i>
                Farmer Monitoring
            </a>

            <a href="OfficerCropHealth.aspx">
                <i class="bi bi-heart-pulse"></i>
                Crop Health
            </a>

            <a href="OfficerRecommendations.aspx" class="active">
                <i class="bi bi-lightbulb"></i>
                Recommendations
            </a>

            <a href="OfficerNotifications.aspx">
                <i class="bi bi-bell"></i>
                Notifications
            </a>

            <a href="OfficerReports.aspx">
                <i class="bi bi-file-earmark-bar-graph"></i>
                Reports
            </a>

        </div>

        <div class="sidebar-bottom">
            <a href="Logout.aspx">
                <i class="bi bi-box-arrow-right"></i>
                Logout
            </a>
        </div>

    </div>


    <!-- Main Content -->
    <div class="main-content">

        <!-- Header -->
        <div class="page-header">

            <div>
                <h2>Crop Recommendations</h2>
                <p>
                    Review AI-generated recommendations and provide
                    additional agricultural guidance.
                </p>
            </div>

            <div class="officer-info">
                <i class="bi bi-person-circle"></i>

                <asp:Label ID="lblOfficerName" runat="server"
                    Text="Agricultural Officer">
                </asp:Label>
            </div>

        </div>


        <!-- Summary Cards -->
        <div class="row g-3 summary-row">

            <div class="col-lg-3 col-md-6">
                <div class="summary-card">

                    <div class="summary-icon green">
                        <i class="bi bi-lightbulb"></i>
                    </div>

                    <div>
                        <p>Total Recommendations</p>
                        <h3>
                            <asp:Label ID="lblTotalRecommendations"
                                runat="server" Text="0">
                            </asp:Label>
                        </h3>
                    </div>

                </div>
            </div>


            <div class="col-lg-3 col-md-6">
                <div class="summary-card">

                    <div class="summary-icon orange">
                        <i class="bi bi-clock-history"></i>
                    </div>

                    <div>
                        <p>Pending Reviews</p>
                        <h3>
                            <asp:Label ID="lblPendingReviews"
                                runat="server" Text="0">
                            </asp:Label>
                        </h3>
                    </div>

                </div>
            </div>


            <div class="col-lg-3 col-md-6">
                <div class="summary-card">

                    <div class="summary-icon blue">
                        <i class="bi bi-check-circle"></i>
                    </div>

                    <div>
                        <p>Reviewed</p>
                        <h3>
                            <asp:Label ID="lblReviewed"
                                runat="server" Text="0">
                            </asp:Label>
                        </h3>
                    </div>

                </div>
            </div>


            <div class="col-lg-3 col-md-6">
                <div class="summary-card">

                    <div class="summary-icon purple">
                        <i class="bi bi-chat-left-text"></i>
                    </div>

                    <div>
                        <p>Guidance Provided</p>
                        <h3>
                            <asp:Label ID="lblGuidanceProvided"
                                runat="server" Text="0">
                            </asp:Label>
                        </h3>
                    </div>

                </div>
            </div>

        </div>


        <!-- Recommendations Table -->
        <div class="content-card">

            <div class="section-heading">
                <div>
                    <h4>AI Crop Recommendations</h4>
                    <p>
                        Recommendations generated for your assigned farmers.
                    </p>
                </div>
            </div>

            <div class="table-responsive">

                <asp:GridView ID="gvRecommendations" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table recommendation-table"
                    GridLines="None"
                    DataKeyNames="RecommendationID"
                    EmptyDataText="No crop recommendations found."
                    OnSelectedIndexChanged="gvRecommendations_SelectedIndexChanged">

                    <Columns>

                        <asp:BoundField
                            DataField="RecommendationID"
                            HeaderText="ID" />

                        <asp:TemplateField HeaderText="Farmer">
                            <ItemTemplate>
                                <%# Eval("FirstName") %>
                                <%# Eval("LastName") %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField
                            DataField="FarmName"
                            HeaderText="Farm" />

                        <asp:BoundField
                            DataField="FieldName"
                            HeaderText="Field" />

                        <asp:BoundField
                            DataField="CropName"
                            HeaderText="Recommended Crop" />

                        <asp:BoundField
                            DataField="ConfidenceScore"
                            HeaderText="Confidence"
                            DataFormatString="{0:N2}%" />

                        <asp:BoundField
                            DataField="CreatedAt"
                            HeaderText="Date"
                            DataFormatString="{0:dd MMM yyyy}" />

                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <span class="status-badge">
                                    <%# Eval("ReviewStatus") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:CommandField
                            ShowSelectButton="True"
                            SelectText="Review"
                            ButtonType="Button"
                            ControlStyle-CssClass="btn btn-review" />

                    </Columns>

                </asp:GridView>

            </div>

        </div>


        <!-- Review Panel -->
        <asp:Panel ID="pnlReview" runat="server"
            Visible="False"
            CssClass="content-card review-panel">

            <div class="section-heading">
                <div>
                    <h4>Review Crop Recommendation</h4>
                    <p>
                        Review the AI result and provide additional
                        agricultural guidance.
                    </p>
                </div>
            </div>

            <asp:HiddenField ID="hfRecommendationID" runat="server" />


            <!-- Farmer Details -->
            <h5 class="sub-heading">
                Farmer and Field Information
            </h5>

            <div class="row g-3">

                <div class="col-md-4">
                    <label>Farmer Name</label>
                    <asp:Label ID="lblFarmerName" runat="server"
                        CssClass="detail-value">
                    </asp:Label>
                </div>

                <div class="col-md-4">
                    <label>Farm Name</label>
                    <asp:Label ID="lblFarmName" runat="server"
                        CssClass="detail-value">
                    </asp:Label>
                </div>

                <div class="col-md-4">
                    <label>Field Name</label>
                    <asp:Label ID="lblFieldName" runat="server"
                        CssClass="detail-value">
                    </asp:Label>
                </div>

                <div class="col-md-4">
                    <label>District</label>
                    <asp:Label ID="lblDistrict" runat="server"
                        CssClass="detail-value">
                    </asp:Label>
                </div>

                <div class="col-md-4">
                    <label>Soil Type</label>
                    <asp:Label ID="lblSoilType" runat="server"
                        CssClass="detail-value">
                    </asp:Label>
                </div>

                <div class="col-md-4">
                    <label>Field Area</label>
                    <asp:Label ID="lblFieldArea" runat="server"
                        CssClass="detail-value">
                    </asp:Label>
                </div>

            </div>


            <hr />


            <!-- AI Recommendation -->
            <h5 class="sub-heading">
                AI Recommendation Details
            </h5>

            <div class="ai-result-card">

                <div class="row g-3">

                    <div class="col-md-6">
                        <label>Recommended Crop</label>
                        <h3>
                            <asp:Label ID="lblRecommendedCrop"
                                runat="server">
                            </asp:Label>
                        </h3>
                    </div>

                    <div class="col-md-6">
                        <label>Confidence Score</label>
                        <h3>
                            <asp:Label ID="lblConfidence"
                                runat="server">
                            </asp:Label>
                        </h3>
                    </div>

                    <div class="col-12">
                        <label>AI Input Conditions</label>
                        <p>
                            <asp:Label ID="lblRecommendationReason"
                                runat="server">
                            </asp:Label>
                        </p>
                    </div>

                    <div class="col-md-6">
                        <label>Scientific Name</label>
                        <asp:Label ID="lblScientificName"
                            runat="server">
                        </asp:Label>
                    </div>

                    <div class="col-md-6">
                        <label>Growing Period</label>
                        <asp:Label ID="lblGrowingPeriod"
                            runat="server">
                        </asp:Label>
                    </div>

                </div>

            </div>


            <hr />


            <!-- Officer Assessment -->
            <h5 class="sub-heading">
                Officer Assessment
            </h5>

            <p class="guidance-description">
                Evaluate the AI recommendation and provide professional
                agricultural advice to the farmer.
            </p>


            <!-- Assessment Dropdown -->
            <div class="mb-3">

                <label class="form-label">
                    Recommendation Assessment
                </label>

                <asp:DropDownList ID="ddlAssessment"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem
                        Text="-- Select Assessment --"
                        Value="" />

                    <asp:ListItem
                        Text="Suitable"
                        Value="Suitable" />

                    <asp:ListItem
                        Text="Suitable with Changes"
                        Value="Suitable with Changes" />

                    <asp:ListItem
                        Text="Not Suitable"
                        Value="Not Suitable" />

                </asp:DropDownList>

            </div>


            <!-- Officer Comments -->
            <div class="mb-3">

                <label class="form-label">
                    Officer Comments
                </label>

                <asp:TextBox ID="txtOfficerComments"
                    runat="server"
                    TextMode="MultiLine"
                    Rows="3"
                    CssClass="form-control"
                    placeholder="Explain your assessment of the AI recommendation...">
                </asp:TextBox>

            </div>


            <!-- Additional Guidance -->
            <div class="mb-3">

                <label class="form-label">
                    Additional Agricultural Guidance
                </label>

                <asp:TextBox ID="txtGuidance"
                    runat="server"
                    TextMode="MultiLine"
                    Rows="5"
                    CssClass="form-control"
                    placeholder="Provide advice about soil preparation, fertilizer, irrigation, planting methods, etc.">
                </asp:TextBox>

            </div>


            <!-- Follow-up Visit -->
            <div class="mb-4">

                <div class="form-check">

                    <asp:CheckBox ID="chkFollowUpRequired"
                        runat="server"
                        CssClass="form-check-input"
                        Text=" Follow-up visit required" />

                </div>

                <small class="text-muted">
                    Select this option if the farmer needs another visit
                    from the Agricultural Officer.
                </small>

            </div>


            <!-- Review Actions -->
            <div class="review-actions">

                <asp:Button ID="btnSaveReview"
                    runat="server"
                    Text="Submit Review"
                    CssClass="btn btn-save"
                    OnClick="btnSaveReview_Click" />

                <asp:Button ID="btnCancelReview"
                    runat="server"
                    Text="Cancel"
                    CssClass="btn btn-cancel"
                    CausesValidation="False"
                    OnClick="btnCancelReview_Click" />

            </div>

            <asp:Label ID="lblMessage"
                runat="server">
            </asp:Label>

        </asp:Panel>

    </div>

</form>

</body>
</html>
