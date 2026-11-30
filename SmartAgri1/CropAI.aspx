
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="CropAI.aspx.cs"
    Inherits="SmartAgri1.CropAI" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Crop AI - SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport"
          content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
      rel="stylesheet" />

    <style>
        body {
            background: #f4f7f2;
            font-family: Arial, sans-serif;
            color: #26352a;
        }


        .page-container {
            max-width: 1100px;
            margin: 32px auto;
            padding: 0 16px;
        }

        .page-heading {
            color: #174d35;
            font-weight: 700;
        }

        .content-card {
            background: white;
            border: 1px solid #e2e9df;
            border-radius: 16px;
            padding: 26px;
            box-shadow: 0 5px 18px rgba(25, 60, 35, 0.05);
            height: 100%;
        }

        .section-title {
            font-size: 18px;
            font-weight: 700;
            margin-bottom: 20px;
        }

        .form-label {
            font-weight: 600;
            font-size: 14px;
        }

        .form-control {
            padding: 11px;
            border-radius: 9px;
        }

        .form-control:focus {
            border-color: #33845a;
            box-shadow: 0 0 0 0.2rem rgba(51,132,90,.12);
        }

        .recommend-btn {
            background: #237548;
            color: white;
            border: none;
            border-radius: 10px;
            padding: 13px 20px;
            font-weight: 700;
        }

        .recommend-btn:hover {
            background: #185c37;
            color: white;
        }

        .result-card {
            background: #edf7ee;
            border: 1px solid #d2e9d5;
            border-radius: 14px;
            padding: 22px;
        }

        .crop-name {
            color: #176338;
            font-size: 28px;
            font-weight: 700;
        }

        .hint {
            color: #68786b;
            font-size: 13px;
        }

        .message {
            display: block;
            margin-top: 16px;
        }

    </style>
</head>

<body>
<form id="form1" runat="server">


    <main class="page-container">

            <!-- Back to Dashboard -->
        <div class="mb-3">
            <a href="FarmerDashboard.aspx"
               class="btn btn-outline-success">
                <i class="bi bi-arrow-left"></i> Back to Dashboard
            </a>
        </div>


        <div class="mb-4">
            <h2 class="page-heading">Crop AI Recommendation</h2>
            <p class="text-secondary mb-0">
                Enter your soil and weather conditions to discover
                a crop suggested by the machine learning model.
            </p>
        </div>

        <div class="row g-4">

            <!-- INPUT FORM -->
            <div class="col-lg-7">
                <div class="content-card">

                    <h5 class="section-title">
                        Soil & Weather Information
                    </h5>

                    <div class="mb-4">
    <label class="form-label" for="ddlField">
        Choose the field for crop recommendation
    </label>

    <asp:DropDownList
        ID="ddlField"
        runat="server"
        CssClass="form-select"
        AppendDataBoundItems="true">

        <asp:ListItem
            Text="-- Select a Field --"
            Value="" />

    </asp:DropDownList>

    <div class="hint mt-2">
        Select a field registered under your farm.
    </div>
</div>

<hr class="my-4" />

<h5 class="section-title">
    Soil & Weather Information
</h5>

                    <div class="row g-3">

                        <div class="col-md-4">
                            <label class="form-label">Nitrogen (N)</label>
                            <asp:TextBox ID="txtNitrogen" runat="server"
                                CssClass="form-control"
                                TextMode="Number" step="any"
                                placeholder="e.g. 90" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label">Phosphorus (P)</label>
                            <asp:TextBox ID="txtPhosphorus" runat="server"
                                CssClass="form-control"
                                TextMode="Number" step="any"
                                placeholder="e.g. 42" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label">Potassium (K)</label>
                            <asp:TextBox ID="txtPotassium" runat="server"
                                CssClass="form-control"
                                TextMode="Number" step="any"
                                placeholder="e.g. 43" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Soil pH</label>
                            <asp:TextBox ID="txtPH" runat="server"
                                CssClass="form-control"
                                TextMode="Number" step="any"
                                placeholder="e.g. 6.5" />
                            <div class="hint mt-1">Usually measured on a 0–14 scale.</div>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Temperature (°C)</label>
                            <asp:TextBox ID="txtTemperature" runat="server"
                                CssClass="form-control"
                                TextMode="Number" step="any"
                                placeholder="e.g. 27.5" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Humidity (%)</label>
                            <asp:TextBox ID="txtHumidity" runat="server"
                                CssClass="form-control"
                                TextMode="Number" step="any"
                                placeholder="e.g. 75" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Rainfall (mm)</label>
                            <asp:TextBox ID="txtRainfall" runat="server"
                                CssClass="form-control"
                                TextMode="Number" step="any"
                                placeholder="e.g. 200" />
                            <div class="hint mt-1">
                                Use the same rainfall period as your training data.
                            </div>
                        </div>

                    </div>

                    <hr class="my-4" />

                    <asp:Button ID="btnRecommend" runat="server"
                        Text="🌱 Get Crop Recommendation"
                        CssClass="btn recommend-btn w-100"
                        OnClick="btnRecommend_Click" />

                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="message"
                        EnableViewState="false" />

                </div>
            </div>

            <!-- RESULTS PANEL -->
            <div class="col-lg-5">
                <div class="content-card">

                    <h5 class="section-title">
                        Your AI Recommendation
                    </h5>

                    <asp:Panel ID="pnlEmpty" runat="server">
                        <div class="text-center py-5">
                            <div style="font-size:48px">🌾</div>
                            <h5 class="mt-3">Ready to find a crop?</h5>
                            <p class="text-secondary">
                                Enter all seven values and click
                                Get Crop Recommendation.
                            </p>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlResult" runat="server"
                        Visible="false">

                        <div class="result-card">
                            <div class="text-secondary small">
                                RECOMMENDED CROP
                            </div>

                            <asp:Label ID="lblCropName" runat="server"
                                CssClass="crop-name d-block mt-2" />

                            <hr />

                            <div class="d-flex justify-content-between
                                        align-items-center">
                                <span class="fw-semibold">
                                    Model confidence
                                </span>

                                <asp:Label ID="lblConfidence"
                                    runat="server"
                                    CssClass="fw-bold" />
                            </div>

                            <div class="progress mt-2"
                                style="height:10px">
                                <asp:Panel ID="pnlConfidenceBar"
                                    runat="server"
                                    CssClass="progress-bar"
                                    BackColor="#237548"
                                    Style="width:0%">
                                </asp:Panel>
                            </div>

                            <p class="hint mt-3 mb-0">
                                Confidence reflects the model's prediction,
                                not a guarantee of crop yield or success.
                            </p>
                        </div>

                        <div class="mt-3">
                            <small class="text-secondary">
                                Your recommendation should be saved
                                to your crop recommendation history.
                            </small>
                        </div>
<h4>Plant This Crop</h4>

<asp:Label ID="lblPlantMessage" runat="server" />

<div class="mb-3">
    <label class="form-label">
        Field selected for planting
    </label>

    <asp:Label ID="lblPlantField" runat="server"
        CssClass="form-control bg-light" />
</div>

<div class="mb-3">
    <label>Planting Date</label>
    <asp:TextBox ID="txtPlantingDate" runat="server"
        TextMode="Date" CssClass="form-control" />
</div>

<div class="mb-3">
    <label>Expected Harvest Date</label>
    <asp:TextBox ID="txtExpectedHarvestDate" runat="server"
        TextMode="Date" CssClass="form-control" />
</div>

<asp:Button ID="btnPlantThisCrop" runat="server"
    Text="Plant This Crop"
    CssClass="btn btn-success"
    OnClick="btnPlantThisCrop_Click" />
<asp:Button ID="btnSaveRecommendation"
    runat="server"
    Text="Save Recommendation"
    CssClass="btn recommend-btn w-100 mt-3"
    OnClick="btnSaveRecommendation_Click" />

                    </asp:Panel>

                </div>
            </div>

        </div>
    </main>

</form>
</body>
</html>

