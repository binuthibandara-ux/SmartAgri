
using Business;
using Managers;
using System.Configuration;
using System.Data.SqlClient;
using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SmartAgri1
{
    public partial class MyFarm : System.Web.UI.Page
    {
        private readonly FarmManager farmManager = new FarmManager();
        private readonly FieldManager fieldManager = new FieldManager();

        private int CurrentUserID
        {
            get { return Convert.ToInt32(Session["UserID"]); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "Farmer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindFarms();
                BindEmptyFields();
                BindEmptyCrops();
                BindEmptyAIRecommendations();
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = success
                ? "text-success d-block mb-3"
                : "text-danger d-block mb-3";
        }

        private void BindFarms()
        {
            gvFarms.DataSource = farmManager.GetFarms(CurrentUserID);
            gvFarms.DataBind();
        }

        private void BindFields(int farmID)
        {
            if (!farmManager.OwnsFarm(CurrentUserID, farmID))
            {
                gvFields.DataSource = null;
                gvFields.DataBind();
                return;
            }

            gvFields.DataSource =
                fieldManager.GetFields(CurrentUserID, farmID);
            gvFields.DataBind();
        }

        private void BindCrops(int farmID)
        {
            if (!farmManager.OwnsFarm(CurrentUserID, farmID))
            {
                BindEmptyCrops();
                return;
            }

            gvCrops.DataSource =
                fieldManager.GetPlantedCrops(CurrentUserID, farmID);
            gvCrops.DataBind();
        }

        private void BindEmptyFields()
        {
            gvFields.DataSource = new DataTable();
            gvFields.DataBind();
        }

        private void BindEmptyCrops()
        {
            gvCrops.DataSource = new DataTable();
            gvCrops.DataBind();
        }

        private int SelectedFarmID
        {
            get
            {
                if (ViewState["SelectedFarmID"] == null)
                    return 0;

                return Convert.ToInt32(ViewState["SelectedFarmID"]);
            }
            set { ViewState["SelectedFarmID"] = value; }
        }

        private void LoadSelectedFarm(int farmID)
        {
            if (!farmManager.OwnsFarm(CurrentUserID, farmID))
            {
                SelectedFarmID = 0;
                lblSelectedFarm.Text = "Select one of your farms.";
                BindEmptyFields();
                BindEmptyCrops();
                return;
            }

            SelectedFarmID = farmID;

            DataTable farms = farmManager.GetFarms(CurrentUserID);
            DataRow[] rows = farms.Select("FarmID = " + farmID);

            if (rows.Length > 0)
            {
                lblSelectedFarm.Text =
                    "Selected farm: " +
                    Server.HtmlEncode(Convert.ToString(rows[0]["FarmName"]));
            }

            BindFields(farmID);
            BindCrops(farmID);
            BindAIRecommendations(farmID);
        }

        // ADD FARM
        protected void btnAddFarm_Click(object sender, EventArgs e)
        {
            string farmName = txtFarmName.Text.Trim();
            string location = txtLocation.Text.Trim();
            string district = txtDistrict.Text.Trim();
            string unit = ddlAreaUnit.SelectedValue;

            decimal area;

            if (farmName == "" || location == "" || district == "")
            {
                ShowMessage("Please fill in all farm details.", false);
                return;
            }

            if (!decimal.TryParse(txtTotalArea.Text,
                NumberStyles.Number, CultureInfo.InvariantCulture,
                out area) || area <= 0)
            {
                ShowMessage("Enter a valid farm area greater than zero.", false);
                return;
            }

            try
            {
                int result = farmManager.AddFarm(
                    CurrentUserID, farmName, location,
                    district, area, unit);

                if (result > 0)
                {
                    ClearFarmForm();
                    BindFarms();
                    ShowMessage("Farm added successfully.", true);
                }
                else
                {
                    ShowMessage(
                        "Farm was not added. Check that your farmer profile exists.",
                        false);
                }
            }
            catch (Exception)
            {
                ShowMessage(
                    "Unable to add the farm. Check your database schema and connection.",
                    false);
            }
        }

        // CANCEL FARM EDIT
        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            gvFarms.EditIndex = -1;
            ClearFarmForm();
            BindFarms();
            ShowMessage("Editing cancelled.", true);
        }

        private void ClearFarmForm()
        {
            txtFarmName.Text = "";
            txtLocation.Text = "";
            txtDistrict.Text = "";
            txtTotalArea.Text = "";
            ddlAreaUnit.SelectedIndex = 0;
            btnAddFarm.Text = "Add Farm";
            btnCancelEdit.Visible = false;
            ViewState.Remove("EditingFarmID");
        }

        // SELECT FARM
        protected void gvFarms_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int farmID = Convert.ToInt32(
                gvFarms.SelectedDataKey.Value);

            LoadSelectedFarm(farmID);
        }

        // START FARM EDIT
        protected void gvFarms_RowEditing(
            object sender, GridViewEditEventArgs e)
        {
            e.Cancel = true;

            int farmID = Convert.ToInt32(
                gvFarms.DataKeys[e.NewEditIndex].Value);

            DataTable farms = farmManager.GetFarms(CurrentUserID);
            DataRow[] rows = farms.Select("FarmID = " + farmID);

            if (rows.Length == 0)
            {
                ShowMessage("Farm not found.", false);
                return;
            }

            DataRow row = rows[0];

            txtFarmName.Text = Convert.ToString(row["FarmName"]);
            txtLocation.Text = Convert.ToString(row["Location"]);
            txtDistrict.Text = Convert.ToString(row["District"]);
            txtTotalArea.Text = Convert.ToString(
                row["TotalArea"], CultureInfo.InvariantCulture);

            string unit = Convert.ToString(row["AreaUnit"]);
            if (ddlAreaUnit.Items.FindByValue(unit) != null)
                ddlAreaUnit.SelectedValue = unit;

            ViewState["EditingFarmID"] = farmID;
            btnAddFarm.Text = "Update Farm";
            btnCancelEdit.Visible = true;

            ShowMessage("Edit the farm details and click Update Farm.", true);
        }

        // CANCEL GRID EDIT
        protected void gvFarms_RowCancelingEdit(
            object sender, GridViewCancelEditEventArgs e)
        {
            e.Cancel = true;
            gvFarms.EditIndex = -1;
            BindFarms();
        }

        // SAVE FARM EDIT
        protected void gvFarms_RowUpdating(
            object sender, GridViewUpdateEventArgs e)
        {
            e.Cancel = true;

            // Farm details are edited using the form above.
            // Clicking Update Farm updates the selected farm.
            if (ViewState["EditingFarmID"] != null)
            {
                int farmID = Convert.ToInt32(
                    ViewState["EditingFarmID"]);

                btnAddFarm_Click(sender, EventArgs.Empty);
            }
        }

        // DELETE FARM
        protected void gvFarms_RowDeleting(
            object sender, GridViewDeleteEventArgs e)
        {
            int farmID = Convert.ToInt32(
                gvFarms.DataKeys[e.RowIndex].Value);

            try
            {
                int result = farmManager.DeleteFarm(CurrentUserID, farmID);

                if (result > 0)
                {
                    if (SelectedFarmID == farmID)
                    {
                        SelectedFarmID = 0;
                        lblSelectedFarm.Text =
                            "Select a farm above to manage its fields.";
                        BindEmptyFields();
                        BindEmptyCrops();
                    }

                    BindFarms();
                    ShowMessage("Farm deleted successfully.", true);
                }
                else
                {
                    ShowMessage("Farm not found or you do not own it.", false);
                }
            }
            catch (Exception)
            {
                ShowMessage(
                    "This farm could not be deleted. It may contain fields or crop records.",
                    false);
            }
        }



        // ADD FIELD
        protected void btnAddField_Click(object sender, EventArgs e)
        {
            if (SelectedFarmID <= 0 ||
                !farmManager.OwnsFarm(CurrentUserID, SelectedFarmID))
            {
                ShowMessage(
                    "Select one of your farms before adding a field.", false);
                return;
            }

            string fieldName = txtFieldName.Text.Trim();
            string soilType = ddlSoilType.SelectedValue;

            decimal area;
            decimal latitude;
            decimal longitude;

            // Validate field name and soil type
            if (string.IsNullOrWhiteSpace(fieldName) ||
                string.IsNullOrWhiteSpace(soilType))
            {
                ShowMessage(
                    "Enter a field name and select a soil type.", false);
                return;
            }

            // Validate field size
            if (!decimal.TryParse(
                txtFieldArea.Text,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out area) || area <= 0)
            {
                ShowMessage(
                    "Enter a valid field size greater than zero.", false);
                return;
            }

            // Validate latitude
            if (!decimal.TryParse(
                txtLatitude.Text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out latitude) ||
                latitude < -90 || latitude > 90)
            {
                ShowMessage(
                    "Enter a valid latitude between -90 and 90.", false);
                return;
            }

            // Validate longitude
            if (!decimal.TryParse(
                txtLongitude.Text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out longitude) ||
                longitude < -180 || longitude > 180)
            {
                ShowMessage(
                    "Enter a valid longitude between -180 and 180.", false);
                return;
            }

            try
            {
                // Save the field and its coordinates
                int result = fieldManager.AddField(
                    CurrentUserID,
                    SelectedFarmID,
                    fieldName,
                    area,
                    soilType,
                    latitude,
                    longitude);

                if (result > 0)
                {
                    txtFieldName.Text = "";
                    txtFieldArea.Text = "";
                    txtLatitude.Text = "";
                    txtLongitude.Text = "";
                    ddlSoilType.SelectedIndex = 0;

                    BindFields(SelectedFarmID);

                    ShowMessage(
                        "Field added successfully with coordinates.", true);
                }
                else
                {
                    ShowMessage("The field was not added.", false);
                }
            }
            catch (Exception)
            {
                ShowMessage(
                    "Unable to add the field. Check your database columns and FieldManager implementation.",
                    false);
            }
        }

        // START FIELD EDIT
        protected void gvFields_RowEditing(
            object sender, GridViewEditEventArgs e)
        {
            gvFields.EditIndex = e.NewEditIndex;
            BindFields(SelectedFarmID);
        }

        // CANCEL FIELD EDIT
        protected void gvFields_RowCancelingEdit(
            object sender, GridViewCancelEditEventArgs e)
        {
            gvFields.EditIndex = -1;
            BindFields(SelectedFarmID);
        }

        // SAVE FIELD EDIT
        protected void gvFields_RowUpdating(
            object sender, GridViewUpdateEventArgs e)
        {
            if (SelectedFarmID <= 0 ||
                !farmManager.OwnsFarm(CurrentUserID, SelectedFarmID))
            {
                e.Cancel = true;
                ShowMessage("Select a valid farm first.", false);
                return;
            }

            int fieldID = Convert.ToInt32(
                gvFields.DataKeys[e.RowIndex].Value);

            string fieldName = Convert.ToString(
                e.NewValues["FieldName"]).Trim();

            string areaText = Convert.ToString(e.NewValues["Area"]);
            string soilType = Convert.ToString(e.NewValues["SoilType"]);

            decimal area;
            if (fieldName == "" ||
                !decimal.TryParse(areaText, NumberStyles.Number,
                    CultureInfo.InvariantCulture, out area) ||
                area <= 0 || string.IsNullOrWhiteSpace(soilType))
            {
                e.Cancel = true;
                ShowMessage("Enter valid field details.", false);
                return;
            }

            try
            {
                int result = fieldManager.UpdateField(
                    CurrentUserID, fieldID, fieldName, area, soilType);

                gvFields.EditIndex = -1;
                BindFields(SelectedFarmID);

                ShowMessage(result > 0
                    ? "Field updated successfully."
                    : "Field was not updated.", result > 0);
            }
            catch (Exception)
            {
                e.Cancel = true;
                ShowMessage("Unable to update the field.", false);
            }
        }

        // DELETE FIELD
        protected void gvFields_RowDeleting(
            object sender, GridViewDeleteEventArgs e)
        {
            int fieldID = Convert.ToInt32(
                gvFields.DataKeys[e.RowIndex].Value);

            try
            {
                int result = fieldManager.DeleteField(CurrentUserID, fieldID);
                BindFields(SelectedFarmID);
                BindCrops(SelectedFarmID);

                ShowMessage(result > 0
                    ? "Field deleted successfully."
                    : "Field was not deleted.", result > 0);
            }
            catch (Exception)
            {
                ShowMessage(
                    "This field could not be deleted. It may have crop or soil records.",
                    false);
            }
        }
        private string ConnectionString
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["SmartAgriDB"]
                    .ConnectionString;
            }
        }


        private void BindAIRecommendations(int farmID)
        {
            const string sql = @"
        SELECT
            fld.FieldName,
            h.RecommendedCrop,
            h.Confidence,
            h.RecommendationDate
        FROM  dbo.CropRecommendationHistory h
        INNER JOIN Fields fld ON h.FieldID = fld.FieldID
        INNER JOIN Farms f ON fld.FarmID = f.FarmID
        INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
        WHERE f.FarmID = @FarmID
          AND fr.UserID = @UserID
        ORDER BY h.RecommendationDate DESC;";

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@FarmID", farmID);
                cmd.Parameters.AddWithValue("@UserID", CurrentUserID);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvAIRecommendations.DataSource = dt;
                    gvAIRecommendations.DataBind();
                }

            }
        }

        private void BindEmptyAIRecommendations()
        {
            gvAIRecommendations.DataSource = new DataTable();
            gvAIRecommendations.DataBind();
        }


    }
}

