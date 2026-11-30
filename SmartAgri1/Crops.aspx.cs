
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Managers;
using Microsoft.Data.SqlClient;

namespace SmartAgri1
{
    public partial class Crops : System.Web.UI.Page
    {
        private readonly CropManager cropManager = new CropManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Only administrators can access this page.
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadSummary();
                LoadCrops();
            }
        }

        // LOAD SUMMARY CARDS
        private void LoadSummary()
        {
            lblTotalCrops.Text =
                cropManager.GetTotalCrops().ToString();

            lblTotalCategories.Text =
                cropManager.GetTotalCategories().ToString();

            lblAverageGrowingDays.Text =
                cropManager.GetAverageGrowingDays().ToString();
        }

        // LOAD CROPS TABLE
        private void LoadCrops()
        {
            DataTable dt = cropManager.GetCrops(txtSearch.Text.Trim());

            gvCrops.DataSource = dt;
            gvCrops.DataBind();
        }

        // OPEN ADD FORM
        protected void btnAddCrop_Click(object sender, EventArgs e)
        {
            ClearForm();

            lblFormTitle.Text = "Add New Crop";
            btnSaveCrop.Text = "Save Crop";

            pnlCropForm.Visible = true;
        }

        // SEARCH
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCrops();
        }

        // CLEAR SEARCH
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadCrops();
        }

        // GRIDVIEW EDIT AND DELETE
        protected void gvCrops_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            int cropID;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out cropID))
                return;

            if (e.CommandName == "EditCrop")
            {
                LoadCropForEditing(cropID);
            }
            else if (e.CommandName == "DeleteCrop")
            {
                RemoveCrop(cropID);
            }
        }

        // LOAD SELECTED CROP INTO FORM
        private void LoadCropForEditing(int cropID)
        {
            DataTable dt = cropManager.GetCropByID(cropID);

            if (dt.Rows.Count == 0)
            {
                ShowMessage("Crop not found.", true);
                return;
            }

            DataRow row = dt.Rows[0];

            hfCropID.Value = cropID.ToString();
            txtCropName.Text = Convert.ToString(row["CropName"]);

            txtScientificName.Text =
                row["ScientificName"] == DBNull.Value
                    ? "" : Convert.ToString(row["ScientificName"]);

            txtCropCategory.Text = Convert.ToString(row["CropCategory"]);
            txtGrowingPeriod.Text = Convert.ToString(row["GrowingPeriodDays"]);

            txtDescription.Text =
                row["Description"] == DBNull.Value
                    ? "" : Convert.ToString(row["Description"]);

            lblFormTitle.Text = "Edit Crop";
            btnSaveCrop.Text = "Update Crop";

            lblMessage.Text = "";
            pnlCropForm.Visible = true;
        }

        // ADD OR UPDATE CROP
        protected void btnSaveCrop_Click(object sender, EventArgs e)
        {
            string cropName = txtCropName.Text.Trim();
            string scientificName = txtScientificName.Text.Trim();
            string category = txtCropCategory.Text.Trim();
            string description = txtDescription.Text.Trim();

            int growingPeriod;

            if (string.IsNullOrWhiteSpace(cropName))
            {
                ShowMessage("Please enter the crop name.", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                ShowMessage("Please enter the crop category.", true);
                return;
            }

            if (!int.TryParse(txtGrowingPeriod.Text.Trim(), out growingPeriod)
                || growingPeriod <= 0)
            {
                ShowMessage("Enter a valid growing period greater than zero.", true);
                return;
            }

            try
            {
                bool success;

                if (string.IsNullOrWhiteSpace(hfCropID.Value))
                {
                    success = cropManager.AddCrop(
                        cropName, scientificName, category,
                        growingPeriod, description);
                }
                else
                {
                    int cropID = Convert.ToInt32(hfCropID.Value);

                    success = cropManager.UpdateCrop(
                        cropID, cropName, scientificName,
                        category, growingPeriod, description);
                }

                if (success)
                {
                    pnlCropForm.Visible = false;
                    ClearForm();
                    LoadSummary();
                    LoadCrops();

                    // Display a message after the form closes.
                    lblMessage.Text = "";
                }
                else
                {
                    ShowMessage("No crop record was changed.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to save crop: " + ex.Message, true);
            }
        }

        // DELETE CROP
        private void RemoveCrop(int cropID)
        {
            try
            {
                bool deleted = cropManager.DeleteCrop(cropID);

                if (deleted)
                {
                    LoadSummary();
                    LoadCrops();
                }
                else
                {
                    ShowMessage("Crop was not found.", true);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ShowMessage(
                        "This crop is being used in other records. " +
                        "It cannot be deleted until those references are handled.",
                        true);
                }
                else
                {
                    ShowMessage("Database error: " + ex.Message, true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to delete crop: " + ex.Message, true);
            }
        }

        // CANCEL FORM
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            pnlCropForm.Visible = false;
        }

        // CLEAR FORM FIELDS
        private void ClearForm()
        {
            hfCropID.Value = "";
            txtCropName.Text = "";
            txtScientificName.Text = "";
            txtCropCategory.Text = "";
            txtGrowingPeriod.Text = "";
            txtDescription.Text = "";
            lblMessage.Text = "";
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = isError
                ? System.Drawing.Color.Firebrick
                : System.Drawing.Color.ForestGreen;
        }
    }
}
