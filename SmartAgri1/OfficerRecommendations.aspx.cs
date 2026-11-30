
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Managers;

namespace SmartAgri1
{
    public partial class OfficerRecommendations : Page
    {
        private readonly OfficerRecommendationManager manager =
            new OfficerRecommendationManager();

        private int CurrentUserID
        {
            get
            {
                return Convert.ToInt32(Session["UserID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "AgriculturalOfficer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblOfficerName.Text =
                    Convert.ToString(Session["FirstName"]);

                LoadRecommendations();
            }
        }


        // 1. Load recommendations and summary cards
        private void LoadRecommendations()
        {
            DataTable dt =
                manager.GetRecommendations(CurrentUserID);

            gvRecommendations.DataSource = dt;
            gvRecommendations.DataBind();

            int total = dt.Rows.Count;
            int pending = 0;
            int reviewed = 0;
            int guidance = 0;

            foreach (DataRow row in dt.Rows)
            {
                string status =
                    Convert.ToString(row["ReviewStatus"]);

                if (status == "Pending")
                {
                    pending++;
                }
                else
                {
                    reviewed++;
                }

                if (status == "Guidance Provided")
                {
                    guidance++;
                }
            }

            lblTotalRecommendations.Text = total.ToString();
            lblPendingReviews.Text = pending.ToString();
            lblReviewed.Text = reviewed.ToString();
            lblGuidanceProvided.Text = guidance.ToString();
        }


        // 2. Select a recommendation
        protected void gvRecommendations_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (gvRecommendations.SelectedDataKey == null)
            {
                ShowMessage("Please select a recommendation.", false);
                return;
            }

            int recommendationID = Convert.ToInt32(
                gvRecommendations.SelectedDataKey.Value);

            DataTable dt =
                manager.GetRecommendationDetails(
                    recommendationID, CurrentUserID);

            if (dt.Rows.Count == 0)
            {
                ShowMessage(
                    "Recommendation not found or access denied.",
                    false);

                pnlReview.Visible = false;
                return;
            }

            DataRow row = dt.Rows[0];

            hfRecommendationID.Value =
                recommendationID.ToString();

            // Farmer and field information
            lblFarmerName.Text =
                Convert.ToString(row["FirstName"]) + " " +
                Convert.ToString(row["LastName"]);

            lblFarmName.Text =
                Convert.ToString(row["FarmName"]);

            lblFieldName.Text =
                Convert.ToString(row["FieldName"]);

            lblDistrict.Text =
                Convert.ToString(row["District"]);

            lblSoilType.Text =
                Convert.ToString(row["SoilType"]);

            lblFieldArea.Text =
                Convert.ToString(row["Area"]);

            // AI recommendation details
            lblRecommendedCrop.Text =
                Convert.ToString(row["CropName"]);

            lblConfidence.Text =
                row["ConfidenceScore"] == DBNull.Value
                ? "Not available"
                : Convert.ToDecimal(row["ConfidenceScore"])
                    .ToString("N2") + "%";

            // AI input conditions
            lblRecommendationReason.Text =
                "Nitrogen: " + Convert.ToString(row["Nitrogen"]) +
                " | Phosphorus: " + Convert.ToString(row["Phosphorus"]) +
                " | Potassium: " + Convert.ToString(row["Potassium"]) +
                " | Soil pH: " + Convert.ToString(row["SoilPH"]) +
                " | Temperature: " + Convert.ToString(row["Temperature"]) +
                " °C | Humidity: " + Convert.ToString(row["Humidity"]) +
                "% | Rainfall: " + Convert.ToString(row["Rainfall"]) +
                " mm";

            lblScientificName.Text =
                row["ScientificName"] == DBNull.Value
                ? "Not available"
                : Convert.ToString(row["ScientificName"]);

            lblGrowingPeriod.Text =
                row["GrowingPeriodDays"] == DBNull.Value
                ? "Not available"
                : Convert.ToString(row["GrowingPeriodDays"]) + " days";

            // Load previously saved assessment safely
            string assessment =
                row["Assessment"] == DBNull.Value
                ? ""
                : Convert.ToString(row["Assessment"]);

            ddlAssessment.ClearSelection();

            ListItem assessmentItem =
                ddlAssessment.Items.FindByValue(assessment);

            if (assessmentItem != null)
            {
                assessmentItem.Selected = true;
            }
            else
            {
                ddlAssessment.SelectedIndex = 0;
            }

            txtOfficerComments.Text =
                row["OfficerComments"] == DBNull.Value
                ? ""
                : Convert.ToString(row["OfficerComments"]);

            txtGuidance.Text =
                row["AdditionalGuidance"] == DBNull.Value
                ? ""
                : Convert.ToString(row["AdditionalGuidance"]);

            chkFollowUpRequired.Checked =
                row["FollowUpRequired"] != DBNull.Value &&
                Convert.ToBoolean(row["FollowUpRequired"]);

            pnlReview.Visible = true;

            lblMessage.Text = "";
        }


        // 3. Save officer review
        protected void btnSaveReview_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(hfRecommendationID.Value))
            {
                ShowMessage(
                    "Please select a recommendation first.",
                    false);

                return;
            }

            if (string.IsNullOrWhiteSpace(ddlAssessment.SelectedValue))
            {
                ShowMessage(
                    "Please select a recommendation assessment.",
                    false);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtOfficerComments.Text))
            {
                ShowMessage(
                    "Please enter your officer comments.",
                    false);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtGuidance.Text))
            {
                ShowMessage(
                    "Please enter additional agricultural guidance.",
                    false);

                return;
            }

            int recommendationID =
                Convert.ToInt32(hfRecommendationID.Value);

            string assessment =
                ddlAssessment.SelectedValue;

            string comments =
                txtOfficerComments.Text.Trim();

            string guidance =
                txtGuidance.Text.Trim();

            bool followUpRequired =
                chkFollowUpRequired.Checked;

            try
            {
                bool success = manager.SaveRecommendationReview(
                    recommendationID,
                    CurrentUserID,
                    assessment,
                    comments,
                    guidance,
                    followUpRequired);

                if (success)
                {
                    ShowMessage(
                        "Review saved successfully. The farmer has been notified.",
                        true);

                    // Refresh the GridView and summary cards
                    LoadRecommendations();

                    // Keep the selected review panel visible
                    DataTable dt =
                        manager.GetRecommendationDetails(
                            recommendationID, CurrentUserID);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];

                        string savedAssessment =
                            row["Assessment"] == DBNull.Value
                            ? ""
                            : Convert.ToString(row["Assessment"]);

                        ddlAssessment.ClearSelection();

                        ListItem item =
                            ddlAssessment.Items.FindByValue(savedAssessment);

                        if (item != null)
                        {
                            item.Selected = true;
                        }

                        txtOfficerComments.Text =
                            row["OfficerComments"] == DBNull.Value
                            ? ""
                            : Convert.ToString(row["OfficerComments"]);

                        txtGuidance.Text =
                            row["AdditionalGuidance"] == DBNull.Value
                            ? ""
                            : Convert.ToString(row["AdditionalGuidance"]);

                        chkFollowUpRequired.Checked =
                            row["FollowUpRequired"] != DBNull.Value &&
                            Convert.ToBoolean(row["FollowUpRequired"]);

                        pnlReview.Visible = true;
                    }
                }
                else
                {
                    ShowMessage(
                        "Unable to save the review. Please check the database and farmer assignment.",
                        false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error saving review: " + ex.Message,
                    false);
            }
        }


        // 4. Cancel review
        protected void btnCancelReview_Click(object sender, EventArgs e)
        {
            pnlReview.Visible = false;

            hfRecommendationID.Value = "";

            ddlAssessment.SelectedIndex = 0;

            txtOfficerComments.Text = "";
            txtGuidance.Text = "";

            chkFollowUpRequired.Checked = false;

            lblMessage.Text = "";
        }


        // 5. Display messages
        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.ForeColor = success
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;
        }
    }
}
