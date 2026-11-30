
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="MyFarm.aspx.cs"
    Inherits="SmartAgri1.MyFarm" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>My Farms | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

     <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />

     <link href="css/MyFarm.css" rel="stylesheet" type="text/css" />

   
</head>

<body>
<form id="form1" runat="server">

    <div class="container-fluid myfarm-page">

    <div class="mb-3">
    <a href="FarmerDashboard.aspx"
       class="btn btn-outline-success">
        <i class="bi bi-arrow-left"></i> Back to Dashboard
    </a>
</div>

        <div class="page-header">
            <h2>My Farms</h2>
            <p class="mb-0">
                Manage your farms, fields, soil types and planted crops.
            </p>
        </div>

        <asp:Label ID="lblMessage" runat="server"
            CssClass="d-block mb-3" />

            <div class="farm-overview-grid">

        <!-- ADD FARM -->
        <div class="content-card">
            <h4 class="section-title">Add a New Farm</h4>

            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label">Farm Name</label>
                    <asp:TextBox ID="txtFarmName" runat="server"
                        CssClass="form-control"
                        MaxLength="100"
                        placeholder="e.g. Green Valley Farm" />
                </div>

                <div class="col-md-6">
                    <label class="form-label">Location</label>
                    <asp:TextBox ID="txtLocation" runat="server"
                        CssClass="form-control"
                        MaxLength="255"
                        placeholder="Village or farm address" />
                </div>

                <div class="col-md-6">
                    <label class="form-label">District</label>
                    <asp:TextBox ID="txtDistrict" runat="server"
                        CssClass="form-control"
                        MaxLength="50"
                        placeholder="e.g. Colombo" />
                </div>

                <div class="col-md-4">
                    <label class="form-label">Total Area</label>
                    <asp:TextBox ID="txtTotalArea" runat="server"
                        CssClass="form-control"
                        TextMode="Number" />
                </div>

                <div class="col-md-2">
                    <label class="form-label">Unit</label>
                    <asp:DropDownList ID="ddlAreaUnit" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="Acres" Value="Acres" />
                        <asp:ListItem Text="Hectares" Value="Hectares" />
                        <asp:ListItem Text="Square metres" Value="Square metres" />
                    </asp:DropDownList>
                </div>

                <div class="col-12">
                    <asp:Button ID="btnAddFarm" runat="server"
                        Text="Add Farm"
                        CssClass="btn btn-green"
                        OnClick="btnAddFarm_Click" />

                    <asp:Button ID="btnCancelEdit" runat="server"
                        Text="Cancel Edit"
                        CssClass="btn btn-secondary ms-2"
                        OnClick="btnCancelEdit_Click"
                        Visible="false"
                        CausesValidation="false" />
                </div>
            </div>
        </div>

        <!-- FARM LIST -->
        <div class="content-card">
            <h4 class="section-title">My Farm List</h4>

            <p class="text-muted">
                Select a farm to view its fields and planted crops.
                Use Edit to update a farm.
            </p>

            <div class="table-responsive">
                <asp:GridView ID="gvFarms" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="FarmID"
                    CssClass="table table-bordered table-hover align-middle"
                    OnSelectedIndexChanged="gvFarms_SelectedIndexChanged"
                    OnRowEditing="gvFarms_RowEditing"
                    OnRowCancelingEdit="gvFarms_RowCancelingEdit"
                    OnRowUpdating="gvFarms_RowUpdating"
                    OnRowDeleting="gvFarms_RowDeleting"
                    EmptyDataText="You have not added any farms yet.">

                    <Columns>
                        <asp:CommandField ShowSelectButton="true"
                            SelectText="View" />

                        <asp:BoundField DataField="FarmName"
                            HeaderText="Farm Name" />

                        <asp:BoundField DataField="Location"
                            HeaderText="Location" />

                        <asp:BoundField DataField="District"
                            HeaderText="District" />

                        <asp:BoundField DataField="TotalArea"
                            HeaderText="Total Area"
                            DataFormatString="{0:0.##}" />

                        <asp:BoundField DataField="AreaUnit"
                            HeaderText="Unit" />

                        <asp:CommandField ShowEditButton="true" />

                        <asp:CommandField ShowDeleteButton="true"
                            DeleteText="Delete"
                            CausesValidation="false" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        </div>

        <!-- ADD FIELD -->
        <div class="content-card">
            <h4 class="section-title">Fields in Selected Farm</h4>

            <asp:Label ID="lblSelectedFarm" runat="server"
                Text="Select a farm above to manage its fields."
                CssClass="text-muted d-block mb-3" />

            <div class="row g-3">
                <div class="col-md-4">
                    <label class="form-label">Field Name</label>
                    <asp:TextBox ID="txtFieldName" runat="server"
                        CssClass="form-control"
                        MaxLength="100"
                        placeholder="e.g. Field A" />
                </div>

                <div class="col-md-4">
                    <label class="form-label">Field Size</label>
                    <asp:TextBox ID="txtFieldArea" runat="server"
                        CssClass="form-control"
                        TextMode="Number" />
                </div>

                <div class="col-md-4">
                    <label class="form-label">Soil Type</label>
                    <asp:DropDownList ID="ddlSoilType" runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="Select soil type" Value="" />
                        <asp:ListItem Text="Clay" Value="Clay" />
                        <asp:ListItem Text="Sandy" Value="Sandy" />
                        <asp:ListItem Text="Loamy" Value="Loamy" />
                        <asp:ListItem Text="Silty" Value="Silty" />
                        <asp:ListItem Text="Clay Loam" Value="Clay Loam" />
                        <asp:ListItem Text="Other" Value="Other" />
                    </asp:DropDownList>
                </div>

               
<!-- Latitude -->
<div class="col-md-6">
    <label class="form-label">Latitude</label>
    <asp:TextBox ID="txtLatitude" runat="server"
        CssClass="form-control"
        TextMode="Number"
        step="any"
        placeholder="e.g. 6.8015" />
    <small class="text-muted">
        Range: -90 to 90
    </small>
</div>

<!-- Longitude -->
<div class="col-md-6">
    <label class="form-label">Longitude</label>
    <asp:TextBox ID="txtLongitude" runat="server"
        CssClass="form-control"
        TextMode="Number"
        step="any"
        placeholder="e.g. 79.9220" />
    <small class="text-muted">
        Range: -180 to 180
    </small>
</div>


                <div class="col-12">
                    <asp:Button ID="btnAddField" runat="server"
                        Text="Add Field"
                        CssClass="btn btn-green"
                        OnClick="btnAddField_Click" />
                </div>
            </div>

            <hr class="my-4" />

            <div class="table-responsive">
                <asp:GridView ID="gvFields" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="FieldID"
                    CssClass="table table-bordered table-hover align-middle"
                    OnRowEditing="gvFields_RowEditing"
                    OnRowCancelingEdit="gvFields_RowCancelingEdit"
                    OnRowUpdating="gvFields_RowUpdating"
                    OnRowDeleting="gvFields_RowDeleting"
                    EmptyDataText="No fields have been added to this farm.">

                    <Columns>
                        <asp:BoundField DataField="FieldName"
                            HeaderText="Field Name" />

                        <asp:BoundField DataField="Area"
                            HeaderText="Field Size"
                            DataFormatString="{0:0.##}" />

                        <asp:BoundField DataField="SoilType"
                            HeaderText="Soil Type" />

                        <asp:BoundField DataField="Latitude"
                              HeaderText="Latitude" />

                        <asp:BoundField DataField="Longitude"
                              HeaderText="Longitude" />



                        <asp:CommandField ShowEditButton="true" />

                        <asp:CommandField ShowDeleteButton="true"
                            CausesValidation="false" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- PLANTED CROPS -->
        <div class="content-card">
            <h4 class="section-title">Crops Planted in This Farm</h4>

                <asp:GridView ID="gvCrops" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover align-middle"
                    EmptyDataText="No crops have been recorded for this farm yet.">

                    <Columns>
                        <asp:BoundField DataField="FieldName"
                            HeaderText="Field" />

                        <asp:BoundField DataField="CropName"
                            HeaderText="Crop" />

                        <asp:BoundField DataField="PlantingDate"
                            HeaderText="Planting Date"
                            DataFormatString="{0:dd MMM yyyy}" />

                        <asp:BoundField DataField="ExpectedHarvestDate"
                            HeaderText="Expected Harvest"
                            DataFormatString="{0:dd MMM yyyy}" />

                        <asp:BoundField DataField="Status"
                            HeaderText="Status" />
                    </Columns>
                </asp:GridView>
                
<hr class="my-4" />

<h5 class="section-title">AI Recommendation History</h5>

<p class="text-muted">
    Previously saved crop predictions for the selected farm.
    These records do not mean the crops have been planted.
</p>

<div class="table-responsive">
    <asp:GridView ID="gvAIRecommendations"
        runat="server"
        AutoGenerateColumns="False"
        CssClass="table table-bordered table-hover align-middle"
        EmptyDataText="No AI recommendations have been saved for this farm.">

        <Columns>
            <asp:BoundField DataField="FieldName"
                HeaderText="Field" />

            <asp:BoundField DataField="RecommendedCrop"
                HeaderText="Recommended Crop" />

            <asp:BoundField DataField="Confidence"
                HeaderText="Confidence"
                DataFormatString="{0:0.##}%" />

            <asp:BoundField DataField="RecommendationDate"
                HeaderText="Prediction Date"
                DataFormatString="{0:dd MMM yyyy HH:mm}" />
        </Columns>
    </asp:GridView>
</div>

            </div>
        </div>

        

    

</form>
</body>
</html>

