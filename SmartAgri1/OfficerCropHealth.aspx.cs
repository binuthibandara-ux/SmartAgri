
using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using Managers;

namespace SmartAgri1
{
    public partial class OfficerCropHealth : Page
    {
        private OfficerCropHealthManager manager =
            new OfficerCropHealthManager();

        private int CurrentOfficerID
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
                LoadDiseaseReports();
            }
        }

        // Load reports and summary cards
        private void LoadDiseaseReports()
        {
            DataTable dt = manager.GetDiseaseReports(CurrentOfficerID);

            gvDiseaseReports.DataSource = dt;
            gvDiseaseReports.DataBind();

            lblTotalReports.Text = dt.Rows.Count.ToString();

            int pending = 0;
            int reviewed = 0;
            int followUp = 0;

            foreach (DataRow row in dt.Rows)
            {
                string status = Convert.ToString(row["CaseStatus"]);

                if (status.Equals("Pending",
                    StringComparison.OrdinalIgnoreCase))
                {
                    pending++;
                }
                else if (status.Equals("Reviewed",
                    StringComparison.OrdinalIgnoreCase))
                {
                    reviewed++;
                }
                else if (status.Equals("Follow-up Required",
                    StringComparison.OrdinalIgnoreCase))
                {
                    followUp++;
                }
            }

            lblPending.Text = pending.ToString();
            lblReviewed.Text = reviewed.ToString();
            lblFollowUp.Text = followUp.ToString();
        }

        // View selected report
        protected void gvDiseaseReports_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int recordID = Convert.ToInt32(
                gvDiseaseReports.SelectedDataKey.Value);

            DataTable dt = manager.GetDiseaseReportDetails(
                recordID, CurrentOfficerID);

            if (dt.Rows.Count == 0)
            {
                ShowMessage("Disease report not found.", false);
                pnlReview.Visible = false;
                return;
            }

            DataRow row = dt.Rows[0];

            hfDiseaseRecordID.Value =
                row["DiseaseRecordID"].ToString();

            lblFarmer.Text =
                row["FarmerName"].ToString();

            lblFarmCrop.Text =
                row["FarmName"].ToString() + " / " +
                row["CropName"].ToString();

            lblDiseaseName.Text =
                row["DiseaseName"].ToString();

            lblConfidence.Text =
                row["ConfidenceScore"].ToString() + "%";

            lblRecommendation.Text =
                row["Recommendation"] == DBNull.Value
                    ? "No initial recommendation available."
                    : row["Recommendation"].ToString();

            txtOfficerNotes.Text =
                row["OfficerNotes"] == DBNull.Value
                    ? ""
                    : row["OfficerNotes"].ToString();

            string status = row["CaseStatus"].ToString();

            if (ddlCaseStatus.Items.FindByValue(status) != null)
            {
                ddlCaseStatus.SelectedValue = status;
            }
            else
            {
                ddlCaseStatus.SelectedValue = "Pending";
            }

            // ImagePath must point to an image accessible by the website.
            string imagePath = Convert.ToString(row["ImagePath"]);

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                imgDisease.ImageUrl = ResolveImageUrl(imagePath);
            }
            else
            {
                imgDisease.ImageUrl = "";
            }

            pnlReview.Visible = true;
            lblMessage.Text = "";
        }

        // Convert saved image path into a web-accessible URL
        private string ResolveImageUrl(string imagePath)
        {
            if (Uri.IsWellFormedUriString(
                imagePath, UriKind.Absolute))
            {
                Uri uri = new Uri(imagePath);

                if (uri.Scheme == Uri.UriSchemeHttp ||
                    uri.Scheme == Uri.UriSchemeHttps)
                {
                    return imagePath;
                }

                return "";
            }

            if (imagePath.StartsWith("~/"))
            {
                return ResolveUrl(imagePath);
            }

            if (imagePath.StartsWith("/"))
            {
                return imagePath;
            }

            return ResolveUrl("~/" + imagePath.TrimStart('~', '/'));
        }

        // Save officer review
        protected void btnSaveReview_Click(
            object sender, EventArgs e)
        {
            int recordID;

            if (!int.TryParse(
                hfDiseaseRecordID.Value, out recordID))
            {
                ShowMessage("Please select a disease report.", false);
                return;
            }

            string status = ddlCaseStatus.SelectedValue;
            string notes = txtOfficerNotes.Text.Trim();

            bool result = manager.SaveDiseaseReview(
                recordID,
                CurrentOfficerID,
                status,
                notes);

            if (result)
            {
                ShowMessage("Disease report review saved successfully.", true);

                pnlReview.Visible = false;

                LoadDiseaseReports();
            }
            else
            {
                ShowMessage(
                    "Unable to save review. Check the report assignment.",
                    false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "alert alert-success d-block mb-3"
                : "alert alert-danger d-block mb-3";
        }
    }
}
