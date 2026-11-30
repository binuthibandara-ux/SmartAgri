
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="YieldPrediction.aspx.cs"
    Inherits="SmartAgri1.YieldPrediction" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Yield Prediction | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="css/YieldPrediction.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

<div class="yield-page">
  <!-- Back to Dashboard -->
    <div class="mb-3">
        <a href="FarmerDashboard.aspx"
           class="btn btn-outline-success">
            <i class="bi bi-arrow-left"></i> Back to Dashboard
        </a>
    </div>
    <div class="page-heading">
        <div>
            <span class="eyebrow">SMARTAGRI / AI TOOLS</span>
            <h1>Yield Prediction</h1>
            <p>Estimate your harvest and compare it with previous results.</p>
        </div>
        <div class="heading-icon">
            <i class="bi bi-graph-up-arrow"></i>
        </div>
    </div>

    <asp:Label ID="lblMessage" runat="server"
        CssClass="status-message" EnableViewState="false" />

    <div class="yield-card">
        <div class="section-heading">
            <span class="step-number">01</span>
            <div>
                <h2>Select your crop</h2>
                <p>Choose the field and planted crop you want to assess.</p>
            </div>
        </div>

        <div class="row g-3">
            <div class="col-md-6">
                <label class="form-label">Farm field</label>
                <asp:DropDownList ID="ddlField" runat="server"
                    CssClass="form-select"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlField_SelectedIndexChanged">
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label class="form-label">Planted crop</label>
                <asp:DropDownList ID="ddlFieldCrop" runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>
        </div>
    </div>

    <div class="yield-card">
        <div class="section-heading">
            <span class="step-number">02</span>
            <div>
                <h2>Growing conditions</h2>
                <p>Enter the values required by your trained ML model.</p>
            </div>
        </div>

        <div class="row g-3">
            <div class="col-md-4">
                <div class="feature-card">
                    <i class="bi bi-cloud-rain feature-icon"></i>
                    <label class="form-label" for="txtRainfall">
                        Rainfall (mm)
                    </label>
                    <asp:TextBox ID="txtRainfall" runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control"
                        TextMode="Number" step="any"
                        placeholder="e.g. 1200" />
                </div>
            </div>

            <div class="col-md-4">
                <div class="feature-card">
                    <i class="bi bi-thermometer-half feature-icon"></i>
                    <label class="form-label" for="txtTemperature">
                        Temperature (°C)
                    </label>
                    <asp:TextBox ID="txtTemperature" runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control"
                        TextMode="Number" step="any"
                        placeholder="e.g. 28" />
                </div>
            </div>

            <div class="col-md-4">
                <div class="feature-card">
                    <i class="bi bi-droplet-half feature-icon"></i>
                    <label class="form-label" for="txtHumidity">
                        Humidity (%)
                    </label>
                    <asp:TextBox ID="txtHumidity" runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control"
                        TextMode="Number" step="any"
                        placeholder="e.g. 75" />
                </div>
            </div>
        </div>

        <div class="feature-note">
            <i class="bi bi-info-circle"></i>
            Use the same units and feature definitions used during model training.
        </div>

        <asp:Button ID="btnPredict" runat="server"
            Text="Predict Harvest Yield"
            CssClass="btn-predict"
            OnClick="btnPredict_Click" />
    </div>

    <asp:Panel ID="pnlResult" runat="server"
        Visible="false" CssClass="yield-card result-card">

        <div class="section-heading">
            <span class="step-number">03</span>
            <div>
                <h2>Predicted harvest</h2>
                <p>Your model's estimated harvest for the selected crop.</p>
            </div>
        </div>

        <div class="prediction-result">
            <i class="bi bi-basket2 result-icon"></i>
            <span class="result-label">Estimated harvest</span>
            <div class="result-value">
                <asp:Label ID="lblPredictedYield" runat="server"
                    Text="0.00" />
                <span>kg</span>
            </div>
        </div>

        <div class="comparison-grid">
            <div class="comparison-item">
                <span>Predicted yield</span>
                <strong>
                    <asp:Label ID="lblComparePredicted" runat="server"
                        Text="—" /> kg
                </strong>
            </div>
            <div class="comparison-item">
    <span>Confidence score</span>
    <strong>
        <asp:Label ID="lblConfidenceScore"
            runat="server" Text="Not available" />
    </strong>
</div>
            <div class="comparison-item">
                <span>Previous actual harvest</span>
                <strong>
                    <asp:Label ID="lblActualYield" runat="server"
                        Text="No history" />
                </strong>
            </div>
        </div>

        <asp:Label ID="lblComparison" runat="server"
            CssClass="comparison-message" />

        <asp:Button ID="btnSavePrediction" runat="server"
            Text="Save Yield Prediction"
            CssClass="btn-save"
            OnClick="btnSavePrediction_Click" />
    </asp:Panel>

    <div class="yield-card history-card">
        <div class="section-heading">
            <span class="step-number">04</span>
            <div>
                <h2>Harvest history</h2>
                <p>Review the actual harvest records for your selected crop.</p>
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gvHarvestHistory" runat="server"
                AutoGenerateColumns="False"
                CssClass="table history-table"
                GridLines="None"
                EmptyDataText="No actual harvest records found.">
                <Columns>
                    <asp:BoundField DataField="HarvestDate"
                        HeaderText="Harvest Date"
                        DataFormatString="{0:dd MMM yyyy}" />
                    <asp:BoundField DataField="ActualYield"
                        HeaderText="Actual Harvest (kg)"
                        DataFormatString="{0:N2}" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
    
    <!-- Prediction History -->
    <div class="yield-card history-card">
        <div class="section-heading">
            <span class="step-number">05</span>
            <div>
                <h2>Prediction History</h2>
                <p>Review your saved AI yield predictions.</p>
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gvPredictionHistory" runat="server"
                AutoGenerateColumns="False"
                CssClass="table history-table"
                GridLines="None"
                EmptyDataText="No saved predictions found.">

                <Columns>
                    <asp:BoundField
                        DataField="PredictionDate"
                        HeaderText="Prediction Date"
                        DataFormatString="{0:dd MMM yyyy HH:mm}" />

                    <asp:BoundField
                        DataField="PredictedYield"
                        HeaderText="Predicted Yield (kg)"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="ConfidenceScore"
                        HeaderText="Confidence Score"
                        DataFormatString="{0:N2}%" />

                    <asp:BoundField
                        DataField="ModelVersion"
                        HeaderText="Model Version" />
                </Columns>
            </asp:GridView>
        </div>
    </div>


</div>
</form>
</body>
</html>

