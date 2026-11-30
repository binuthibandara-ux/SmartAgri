
using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Business;

namespace SmartAgri1
{
    public partial class YieldPrediction : System.Web.UI.Page
    {
        private readonly YieldManager yieldManager = new YieldManager();

        private int CurrentUserID
        {
            get
            {
                if (Session["UserID"] == null ||
                    Convert.ToString(Session["Role"]) != "Farmer")
                {
                    throw new UnauthorizedAccessException(
                        "Please log in as a farmer.");
                }

                return Convert.ToInt32(Session["UserID"]);
            }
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
                LoadFields();
                pnlResult.Visible = false;

                LoadHarvestHistory();
                LoadPredictionHistory();

            }
        }

        private void LoadFields()
        {
            try
            {
                DataTable fields = yieldManager.GetFields(CurrentUserID);

                ddlField.DataSource = fields;
                ddlField.DataTextField = "FieldName";
                ddlField.DataValueField = "FieldID";
                ddlField.DataBind();

                ddlField.Items.Insert(
                    0, new ListItem("-- Select field --", ""));

                ddlFieldCrop.Items.Clear();
                ddlFieldCrop.Items.Insert(
                    0, new ListItem("-- Select crop --", ""));
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load fields: " + ex.Message);
            }
        }

        protected void ddlField_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ddlFieldCrop.Items.Clear();

            if (string.IsNullOrWhiteSpace(ddlField.SelectedValue))
            {
                ddlFieldCrop.Items.Insert(
                    0, new ListItem("-- Select crop --", ""));
                return;
            }

            try
            {
                int fieldID = Convert.ToInt32(ddlField.SelectedValue);

                DataTable crops = yieldManager.GetPlantedCrops(
                    fieldID, CurrentUserID);

                ddlFieldCrop.DataSource = crops;
                ddlFieldCrop.DataTextField = "CropName";
                ddlFieldCrop.DataValueField = "FieldCropID";
                ddlFieldCrop.DataBind();

                ddlFieldCrop.Items.Insert(
                    0, new ListItem("-- Select crop --", ""));
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load crops: " + ex.Message);
            }
        }

        protected void btnPredict_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlField.SelectedValue) ||
                    string.IsNullOrWhiteSpace(ddlFieldCrop.SelectedValue))
                {
                    ShowMessage("Please select a field and crop.");
                    return;
                }

                double rainfall, temperature, humidity;

                if (!double.TryParse(txtRainfall.Text,
                        NumberStyles.Float, CultureInfo.InvariantCulture,
                        out rainfall) ||
                    !double.TryParse(txtTemperature.Text,
                        NumberStyles.Float, CultureInfo.InvariantCulture,
                        out temperature) ||
                    !double.TryParse(txtHumidity.Text,
                        NumberStyles.Float, CultureInfo.InvariantCulture,
                        out humidity))
                {
                    ShowMessage("Enter valid rainfall, temperature and humidity values.");
                    return;
                }

                if (rainfall < 0 || humidity < 0 || humidity > 100)
                {
                    ShowMessage("Rainfall must be non-negative and humidity must be between 0 and 100.");
                    return;
                }

                int fieldCropID =
                    Convert.ToInt32(ddlFieldCrop.SelectedValue);

                // Use the same business method as the PredictYield WebMethod.
                var result = yieldManager.PredictYield(
                    fieldCropID,
                    CurrentUserID,
                    rainfall,
                    temperature,
                    humidity);

                if (result == null ||
                    !result.ContainsKey("predicted_yield"))
                {
                    ShowMessage("The prediction response did not contain predicted_yield. Check YieldManager.");
                    return;
                }

                double predictedYield = Convert.ToDouble(
      result["predicted_yield"],
      CultureInfo.InvariantCulture);

                double? confidenceScore = null;

                if (result.ContainsKey("confidence_score") &&
                    result["confidence_score"] != null)
                {
                    confidenceScore = Convert.ToDouble(
                        result["confidence_score"],
                        CultureInfo.InvariantCulture);
                }

                lblPredictedYield.Text = predictedYield.ToString("N2");
                lblComparePredicted.Text = predictedYield.ToString("N2");

                lblConfidenceScore.Text = confidenceScore.HasValue
                    ? confidenceScore.Value.ToString("N2") + "%"
                    : "Not available";

                ViewState["FieldCropID"] = fieldCropID;
                ViewState["PredictedYield"] = predictedYield;
                ViewState["ConfidenceScore"] = confidenceScore;
                ViewState["PredictionSaved"] = false;

                pnlResult.Visible = true;
                ShowMessage("Yield prediction completed successfully.");
            }
            catch (Exception ex)
            {
                ShowMessage("Yield prediction failed: " + ex.Message);
            }
        }


        protected void btnSavePrediction_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["FieldCropID"] == null ||
                    ViewState["PredictedYield"] == null)
                {
                    ShowMessage("Please predict the yield before saving.");
                    return;
                }

                if (ViewState["PredictionSaved"] != null &&
                    Convert.ToBoolean(ViewState["PredictionSaved"]))
                {
                    ShowMessage("This prediction has already been saved.");
                    return;
                }

                int fieldCropID = Convert.ToInt32(
                    ViewState["FieldCropID"]);

                double predictedYield = Convert.ToDouble(
                    ViewState["PredictedYield"],
                    CultureInfo.InvariantCulture);

                double? confidenceScore = null;

                if (ViewState["ConfidenceScore"] != null)
                {
                    confidenceScore = Convert.ToDouble(
                        ViewState["ConfidenceScore"],
                        CultureInfo.InvariantCulture);
                }

                bool saved = yieldManager.SaveYieldPrediction(
                    fieldCropID,
                    CurrentUserID,
                    predictedYield,
                    confidenceScore);

                if (saved)
                {
                    ViewState["PredictionSaved"] = true;
                    LoadPredictionHistory();
                    ShowMessage("Yield prediction saved successfully!");
                    
                }
                else
                {
                    ShowMessage("The prediction could not be saved.");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving prediction: " + ex.Message);
            }
        }

        private void LoadHarvestHistory()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlFieldCrop.SelectedValue))
                {
                    gvHarvestHistory.DataSource = null;
                    gvHarvestHistory.DataBind();
                    return;
                }

                int fieldCropID = Convert.ToInt32(
                    ddlFieldCrop.SelectedValue);

                DataTable history = yieldManager.GetHarvestHistory(
                    fieldCropID,
                    CurrentUserID);

                gvHarvestHistory.DataSource = history;
                gvHarvestHistory.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to load harvest history: " + ex.Message);
            }
        }

        private void LoadPredictionHistory()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlFieldCrop.SelectedValue))
                {
                    gvPredictionHistory.DataSource = null;
                    gvPredictionHistory.DataBind();
                    return;
                }

                int fieldCropID =
                    Convert.ToInt32(ddlFieldCrop.SelectedValue);

                DataTable history = yieldManager.GetPredictionHistory(
                    fieldCropID,
                    CurrentUserID);

                gvPredictionHistory.DataSource = history;
                gvPredictionHistory.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load prediction history: " + ex.Message);
            }
        }


        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
        }
    }
}
