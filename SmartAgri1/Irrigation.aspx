
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Irrigation.aspx.cs"
    Inherits="SmartAgri1.Irrigation" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Irrigation Advice | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="css/Irrigation.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

<div class="irrigation-page">
  <!-- Back to Dashboard -->
    <div class="mb-3">
        <a href="FarmerDashboard.aspx"
           class="btn btn-outline-success">
            <i class="bi bi-arrow-left"></i> Back to Dashboard
        </a>
    </div>
    <div class="page-heading">
        <div>
            <span class="eyebrow">SMARTAGRI / FARM MANAGEMENT</span>
            <h1>Irrigation Advice</h1>
            <p>Make informed irrigation decisions using your field conditions.</p>
        </div>
        <div class="heading-icon">
            <i class="bi bi-droplet-half"></i>
        </div>
    </div>

    <asp:Label ID="lblMessage" runat="server"
        CssClass="status-message" EnableViewState="false" />

    <!-- Section 1: Field selection -->
    <div class="irrigation-card">
        <div class="section-heading">
            <span class="step-number">01</span>
            <div>
                <h2>Select your field</h2>
                <p>Choose the field you want irrigation advice for.</p>
            </div>
        </div>

        <label class="form-label" for="ddlField">Farm field</label>
        <asp:DropDownList ID="ddlField" runat="server"
            CssClass="form-select"
              AutoPostBack="true"
    OnSelectedIndexChanged="ddlField_SelectedIndexChanged">
        </asp:DropDownList>
        <div class="mt-3">
    <label class="form-label" for="ddlCrop">Select crop</label>

    <asp:DropDownList ID="ddlCrop" runat="server"
        CssClass="form-select">
        <asp:ListItem Text="-- Select Crop --" Value="" />
    </asp:DropDownList>

    <small class="text-muted">
        Select the crop currently growing in this field.
    </small>
</div>
    </div>

    <!-- Section 2: Environmental conditions -->
    <div class="irrigation-card">
        <div class="section-heading">
            <span class="step-number">02</span>
            <div>
                <h2>Field conditions</h2>
                <p>Enter the latest measurements for your selected field.</p>
            </div>
        </div>

        <div class="row g-3">

            <div class="col-md-6">
                <div class="input-card">
                    <i class="bi bi-moisture input-icon"></i>
                    <label class="form-label" for="txtSoilMoisture">
                        Soil moisture (%)
                    </label>
                    <asp:TextBox ID="txtSoilMoisture" runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control"
                        TextMode="Number" step="any"
                        placeholder="e.g. 35" />
                    <small>Enter the measured soil moisture percentage.</small>
                </div>
            </div>

            <div class="col-md-6">
                <div class="input-card">
                    <i class="bi bi-thermometer-half input-icon"></i>
                    <label class="form-label" for="txtTemperature">
                        Temperature (°C)
                    </label>
                    <asp:TextBox ID="txtTemperature" runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control"
                        TextMode="Number" step="any"
                        placeholder="e.g. 29" />
                    <small>Enter the recorded air temperature.</small>
                </div>
            </div>

            <div class="col-md-6">
                <div class="input-card">
                    <i class="bi bi-cloud input-icon"></i>
                    <label class="form-label" for="txtHumidity">
                        Humidity (%)
                    </label>
                    <asp:TextBox ID="txtHumidity" runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control"
                        TextMode="Number" step="any"
                        placeholder="e.g. 75" />
                    <small>Enter the relative air humidity.</small>
                </div>
            </div>

            <div class="col-md-6">
                <div class="input-card">
                    <i class="bi bi-cloud-rain input-icon"></i>
                    <label class="form-label" for="txtRainfall">
                        Recent rainfall (mm)
                    </label>
                    <asp:TextBox ID="txtRainfall" runat="server"
                        ClientIDMode="Static"
                        CssClass="form-control"
                        TextMode="Number" step="any"
                        placeholder="e.g. 10" />
                    <small>Enter rainfall over a defined recent period.</small>
                </div>
            </div>
            
<div class="col-md-6">
    <div class="input-card">
        <i class="bi bi-flower1 input-icon"></i>
        <label class="form-label" for="ddlGrowthStage">
            Paddy growth stage
        </label>
        <asp:DropDownList ID="ddlGrowthStage" runat="server"
            CssClass="form-select">
            <asp:ListItem Text="-- Select Growth Stage --" Value="" />
            <asp:ListItem Text="Sowing" Value="Sowing" />
            <asp:ListItem Text="Vegetative" Value="Vegetative" />
            <asp:ListItem Text="Flowering" Value="Flowering" />
            <asp:ListItem Text="Harvest" Value="Harvest" />
        </asp:DropDownList>
        <small>Select the current stage of your paddy crop.</small>
    </div>
</div>

<div class="col-md-6">
    <div class="input-card">
        <i class="bi bi-rulers input-icon"></i>
        <label class="form-label" for="txtFieldArea">
            Field area (acres)
        </label>
        <asp:TextBox ID="txtFieldArea" runat="server"
            CssClass="form-control"
            TextMode="Number" step="any"
            placeholder="e.g. 1.5" />
        <small>Enter the area of the selected field in acres.</small>
    </div>
</div>


        </div>

        <div class="info-note">
            <i class="bi bi-info-circle"></i>
            Use consistent units and the measurement period expected by
            your irrigation recommendation method.
        </div>

        <asp:Button ID="btnCalculate" runat="server"
            Text="Calculate Irrigation Advice"
            CssClass="btn-calculate"
            OnClick="btnCalculate_Click" />
    </div>

    <!-- Section 3: Recommendation -->
    <asp:Panel ID="pnlAdvice" runat="server"
        Visible="false" CssClass="irrigation-card advice-card">

        <div class="section-heading">
            <span class="step-number">03</span>
            <div>
                <h2>Your irrigation advice</h2>
                <p>Recommendation based on the submitted field conditions.</p>
            </div>
        </div>

        <div class="advice-status">
            <i class="bi bi-droplet"></i>
            <div>
                <span class="result-label">Irrigation decision</span>
                <h3>
                    <asp:Label ID="lblWaterDecision" runat="server"
                        Text="Awaiting assessment" />
                </h3>
            </div>
        </div>

        <div class="result-detail">
            <span>Suggested water amount</span>
            <strong>
                <asp:Label ID="lblWaterAmount" runat="server"
                    Text="Not available" />
            </strong>
        </div>

        <div class="result-detail">
            <span>Explanation</span>
            <asp:Label ID="lblAdviceExplanation" runat="server"
                Text="No recommendation calculated yet." />
        </div>

        
<div class="result-detail">
    <span>Paddy irrigation guidance</span>
    <asp:Label ID="lblPaddyAdvice" runat="server"
        Text="No paddy advice generated yet." />
</div>
<div class="result-detail">
    <span>Important note</span>
    <asp:Label ID="lblWaterNote" runat="server"
        Text="Check field conditions before irrigating." />
</div>


        <asp:Button ID="btnSaveAdvice" runat="server"
            Text="Save Irrigation Advice"
            CssClass="btn-save"
            OnClick="btnSaveAdvice_Click" />

    </asp:Panel>

    <!-- Section 4: History -->
    <div class="irrigation-card history-card">
        <div class="section-heading">
            <span class="step-number">04</span>
            <div>
                <h2>Irrigation history</h2>
                <p>Review previously saved irrigation advice.</p>
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gvIrrigationHistory" runat="server"
                AutoGenerateColumns="False"
                CssClass="table history-table"
                GridLines="None"
                EmptyDataText="No irrigation records found.">

                <Columns>
                    <asp:BoundField DataField="AdviceDate"
                        HeaderText="Date"
                        DataFormatString="{0:dd MMM yyyy HH:mm}" />

                    <asp:BoundField DataField="WaterDecision"
                        HeaderText="Irrigation Decision" />

                    <asp:BoundField DataField="SuggestedWaterAmount"
                        HeaderText="Suggested Water" />

                    <asp:BoundField DataField="Explanation"
                        HeaderText="Advice" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

</div>
</form>
</body>
</html>

