
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="DiseaseDetection.aspx.cs"
    Inherits="SmartAgri1.DiseaseDetection" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Crop Disease Detection | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
        rel="stylesheet" />
    <link href="css/DiseaseDetection.css" rel="stylesheet" />

    <style>
        .disease-layout {
            display: grid;
            grid-template-columns: minmax(0, 1fr) minmax(0, 1fr);
            gap: 24px;
        }

        .disease-history-image {
            width: 55px;
            height: 55px;
            object-fit: cover;
            border-radius: 8px;
        }

        @media (max-width: 900px) {
            .disease-layout {
                grid-template-columns: 1fr;
            }
        }
    </style>
</head>
<body>
<form id="form1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"
        EnablePageMethods="false" />

    <main class="disease-page">

        <div class="disease-heading">
            <div class="mb-3">
    <a href="FarmerDashboard.aspx"
       class="btn btn-outline-success">
        <i class="bi bi-arrow-left"></i> Back to Dashboard
    </a>
</div>

            <h1 class="mt-3">
                <i class="bi bi-flower1"></i>
                Crop Disease Detection
            </h1>

            <p>
                Upload a crop leaf image to check for possible diseases
                and view suggested next steps.
            </p>
        </div>

        <asp:Label ID="lblMessage" runat="server"
            CssClass="disease-message" />

        <div class="disease-layout">

            <!-- LEFT: Upload and preview -->
            <section class="disease-card">

                <div class="disease-card-title">
                    <span class="disease-icon">
                        <i class="bi bi-camera"></i>
                    </span>
                    Upload Leaf Image
                </div>

                <p class="disease-card-subtitle">
                    Choose a clear image of the affected crop leaf.
                </p>

                <label for="<%= fuLeafImage.ClientID %>"
                       class="form-label fw-semibold">
                    Select crop field
                </label>

                <asp:DropDownList ID="ddlFieldCrop" runat="server"
                    CssClass="form-select mb-4">
                    <asp:ListItem Text="-- Select field and crop --"
                        Value="" />
                </asp:DropDownList>

                <div class="disease-upload-area">
                    <div class="upload-leaf-icon">
                        <i class="bi bi-cloud-arrow-up"></i>
                    </div>

                    <h3>Upload a leaf photo</h3>
                    <p>
                        Choose a JPG, JPEG or PNG image.
                        A clear, well-lit image works best.
                    </p>

                    <asp:FileUpload ID="fuLeafImage" runat="server"
                        CssClass="disease-file-input"
                        accept=".jpg,.jpeg,.png,image/jpeg,image/png" />
                </div>

                <div class="disease-preview">
                    <div class="disease-preview-label">
                        Image preview
                    </div>

                    <asp:Image ID="imgLeafPreview" runat="server"
                        CssClass="disease-image-preview"
                        AlternateText="Uploaded crop leaf preview"
                        Style="display:none;" />
                </div>

                <asp:Button ID="btnDetectDisease" runat="server"
                    Text="Detect Disease"
                    CssClass="btn-detect-disease"
                    OnClick="btnDetectDisease_Click" />

            </section>

            <!-- RIGHT: Prediction -->
            <section class="disease-card">

                <div class="disease-card-title">
                    <span class="disease-icon">
                        <i class="bi bi-activity"></i>
                    </span>
                    Detection Result
                </div>

                <p class="disease-card-subtitle">
                    Your model's result will appear here after detection.
                </p>

                <asp:Panel ID="pnlNoResult" runat="server"
                    CssClass="text-center py-5">
                    <div class="upload-leaf-icon mx-auto">
                        <i class="bi bi-shield-check"></i>
                    </div>
                    <h3 class="h5 fw-bold">Ready to analyze</h3>
                    <p class="text-secondary mb-0">
                        Upload an image and select Detect Disease.
                    </p>
                </asp:Panel>

                <asp:Panel ID="pnlResult" runat="server"
                    Visible="false">

                    <div class="disease-result-card">
                        <div class="disease-result-label">
                            Predicted disease
                        </div>

                        <asp:Label ID="lblDiseaseName" runat="server"
                            CssClass="disease-predicted-name" />

                        <div>
                            <span class="disease-status">
                                <i class="bi bi-check-circle"></i>
                                Model prediction
                            </span>
                        </div>

                        <div class="disease-confidence">
                            <div class="disease-confidence-top">
                                <span>Confidence score</span>
                                <asp:Label ID="lblConfidence" runat="server"
                                    CssClass="disease-confidence-value" />
                            </div>

                            <div class="disease-progress">
                                <asp:Panel ID="pnlConfidenceBar"
                                    runat="server"
                                    CssClass="disease-progress-bar" />
                            </div>
                        </div>
                    </div>

                    <div class="disease-advice-grid">

                        <div class="disease-advice-card">
                            <div class="disease-advice-title">
                                <i class="bi bi-bandaid"></i>
                                Treatment advice
                            </div>

                            <asp:Literal ID="litTreatment" runat="server" />
                        </div>

                        <div class="disease-advice-card">
                            <div class="disease-advice-title">
                                <i class="bi bi-shield-check"></i>
                                Prevention advice
                            </div>

                            <asp:Literal ID="litPrevention" runat="server" />
                        </div>

                    </div>

                    <div class="disease-notice">
                        <i class="bi bi-info-circle"></i>
                        <span>
                            This is an AI-assisted prediction, not a
                            confirmed laboratory diagnosis. Check the
                            result against local agricultural guidance.
                        </span>
                    </div>

                    <asp:Button ID="btnSaveRecord" runat="server"
                        Text="Save Disease Record"
                        CssClass="btn-save-disease w-100 mt-3"
                        OnClick="btnSaveRecord_Click" />

                </asp:Panel>
            </section>
        </div>

        <!-- Detection history -->
        <section class="disease-card disease-history mt-4">
            <div class="disease-card-title">
                <span class="disease-icon">
                    <i class="bi bi-clock-history"></i>
                </span>
                Disease Detection History
            </div>

            <p class="disease-card-subtitle">
                Previous saved results for the selected field crop.
            </p>

            <div class="table-responsive">
                <asp:GridView ID="gvDiseaseHistory" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-hover"
                    EmptyDataText="No saved disease records found.">

                    <Columns>
                        <asp:BoundField DataField="DiseaseName"
                            HeaderText="Predicted Disease" />

                        <asp:BoundField DataField="ConfidenceScore"
                            HeaderText="Confidence (%)"
                            DataFormatString="{0:0.##}" />

                        <asp:BoundField DataField="DetectedDate"
                            HeaderText="Detection Date"
                            DataFormatString="{0:yyyy-MM-dd HH:mm}" />

                        <asp:BoundField DataField="Recommendation"
                            HeaderText="Recommendation" />
                    </Columns>
                </asp:GridView>
            </div>
        </section>

    </main>

</form>

<script>
    // Preview the selected image before uploading.
    document.addEventListener("DOMContentLoaded", function () {
        const fileInput = document.getElementById(
            "<%= fuLeafImage.ClientID %>");

        const preview = document.getElementById(
            "<%= imgLeafPreview.ClientID %>");

        fileInput.addEventListener("change", function () {
            const file = this.files && this.files[0];

            if (!file) {
                preview.removeAttribute("src");
                preview.style.display = "none";
                return;
            }

            if (!["image/jpeg", "image/png"].includes(file.type)) {
                alert("Please select a JPG or PNG image.");
                this.value = "";
                preview.removeAttribute("src");
                preview.style.display = "none";
                return;
            }

            const reader = new FileReader();

            reader.onload = function (event) {
                preview.src = event.target.result;
                preview.style.display = "block";
            };

            reader.readAsDataURL(file);
        });
    });
</script>

</body>
</html>

