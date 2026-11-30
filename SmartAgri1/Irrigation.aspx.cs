using Business;
using SmartAgri1.localhost;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SmartAgri1
{
    public partial class Irrigation : System.Web.UI.Page
    {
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
                pnlAdvice.Visible = false;
            }

        }
        private void LoadFields()
        {
            try
            {
                int userID = Convert.ToInt32(Session["UserID"]);

                IrrigationManager manager = new IrrigationManager();

                DataTable dt = manager.GetFields(userID);

                ddlField.DataSource = dt;
                ddlField.DataTextField = "FieldName";
                ddlField.DataValueField = "FieldID";
                ddlField.DataBind();

                ddlField.Items.Insert(
                    0,
                    new System.Web.UI.WebControls.ListItem(
                        "-- Select Field --", ""));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ddlField.Items.Clear();
                ddlField.Items.Add(
                    new System.Web.UI.WebControls.ListItem(
                        "-- Unable to load fields --", ""));
            }
        }


        protected void ddlField_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCrops();

            pnlAdvice.Visible = false;
        }

        private void LoadCrops()
        {
            ddlCrop.Items.Clear();
            ddlCrop.Items.Add(new ListItem("-- Select Crop --", ""));

            lblMessage.Text = "";

            if (string.IsNullOrWhiteSpace(ddlField.SelectedValue))
                return;

            try
            {
                int fieldID = Convert.ToInt32(ddlField.SelectedValue);
                int userID = Convert.ToInt32(Session["UserID"]);

                IrrigationManager manager = new IrrigationManager();

                DataTable dt = manager.GetCropsForField(fieldID, userID);

                ddlCrop.DataSource = dt;
                ddlCrop.DataTextField = "CropName";
                ddlCrop.DataValueField = "CropName";
                ddlCrop.DataBind();

                ddlCrop.Items.Insert(
                    0, new ListItem("-- Select Crop --", "")
                );

                if (dt.Rows.Count == 0)
                {
                    lblMessage.Text =
                        "No growing crops are registered for this field.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblMessage.Text =
                    "Unable to load crops: " + ex.Message;
            }
        }


        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlField.SelectedValue))
                {
                    ClientScript.RegisterStartupScript(
                        GetType(), "fieldError",
                        "alert('Please select a field.');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlGrowthStage.SelectedValue))
                {
                    ClientScript.RegisterStartupScript(
                        GetType(), "stageError",
                        "alert('Please select the crop growth stage.');", true);
                    return;
                }

                int fieldID = Convert.ToInt32(ddlField.SelectedValue);
                if (string.IsNullOrWhiteSpace(ddlCrop.SelectedValue))
                {
                    ClientScript.RegisterStartupScript(
                        GetType(), "cropError",
                        "alert('Please select a crop.');", true);
                    return;
                }

                string crop = ddlCrop.SelectedValue;

                int userID = Convert.ToInt32(Session["UserID"]);

                double soilMoisture = double.Parse(
                    txtSoilMoisture.Text, CultureInfo.InvariantCulture);

                double temperature = double.Parse(
                    txtTemperature.Text, CultureInfo.InvariantCulture);

                double humidity = double.Parse(
                    txtHumidity.Text, CultureInfo.InvariantCulture);

                double rainfall = double.Parse(
                    txtRainfall.Text, CultureInfo.InvariantCulture);

                IrrigationManager manager = new IrrigationManager();

                // Validate that this field belongs to the logged-in farmer.
                if (!manager.OwnsField(fieldID, userID))
                {
                    throw new Exception("The selected field is not available.");
                }

                // Get prediction from the Python ML model.
                var prediction = GetIrrigationPrediction(
                    crop,
                    soilMoisture,
                    temperature,
                    humidity,
                    rainfall,
                    ddlGrowthStage.SelectedValue);

                string category =
                    Convert.ToString(prediction["irrigation_need"]);

                lblWaterDecision.Text = category;

                lblWaterAmount.Text = "Not calculated";

                lblAdviceExplanation.Text =
                    "The trained machine learning model classified irrigation " +
                    "need as " + category +
                    ". Check the actual soil and weather conditions before irrigating.";



                pnlAdvice.Visible = true;

                string decision =
    Convert.ToString(prediction["irrigation_need"]);

                lblWaterDecision.Text = decision;

                lblAdviceExplanation.Text =
                    GetIrrigationGuidance(
                        decision,
                        ddlGrowthStage.SelectedValue);

                lblPaddyAdvice.Text =
                  GetPaddyGuidance(
                     decision,
               ddlGrowthStage.SelectedValue);
            }
            catch (FormatException)
            {
                ClientScript.RegisterStartupScript(
                    GetType(), "inputError",
                    "alert('Please enter valid numeric values.');", true);
            }
            catch (WebException)
            {
                ClientScript.RegisterStartupScript(
                    GetType(), "pythonError",
                    "alert('Cannot connect to the Python API. Please ensure app.py is running.');",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ClientScript.RegisterStartupScript(
                    GetType(), "error",
                    "alert('Unable to calculate irrigation prediction. Check the application log.');",
                    true);
            }
        }

        protected void btnSaveAdvice_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserID"] == null ||
                    Convert.ToString(Session["Role"]) != "Farmer")
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlGrowthStage.SelectedValue))
                {
                    ClientScript.RegisterStartupScript(
                        GetType(), "stageError",
                        "alert('Please select the crop growth stage.');", true);
                    return;
                }
                if (string.IsNullOrWhiteSpace(ddlField.SelectedValue))
                {
                    ClientScript.RegisterStartupScript(
                        GetType(), "fieldError",
                        "alert('Please select a field first.');", true);
                    return;
                }

                int fieldID = Convert.ToInt32(ddlField.SelectedValue);
                if (string.IsNullOrWhiteSpace(ddlCrop.SelectedValue))
                {
                    ClientScript.RegisterStartupScript(
                        GetType(), "cropError",
                        "alert('Please select a crop.');", true);
                    return;
                }

                string crop = ddlCrop.SelectedValue;
                int userID = Convert.ToInt32(Session["UserID"]);

                double soilMoisture = double.Parse(
                    txtSoilMoisture.Text, CultureInfo.InvariantCulture);

                double temperature = double.Parse(
                    txtTemperature.Text, CultureInfo.InvariantCulture);

                double humidity = double.Parse(
                    txtHumidity.Text, CultureInfo.InvariantCulture);

                double rainfall = double.Parse(
                    txtRainfall.Text, CultureInfo.InvariantCulture);

                IrrigationManager manager = new IrrigationManager();

                if (!manager.OwnsField(fieldID, userID))
                {
                    throw new Exception("The selected field is not available.");
                }

                var prediction = GetIrrigationPrediction(
                    crop,
                    soilMoisture,
                    temperature,
                    humidity,
                    rainfall,
                    ddlGrowthStage.SelectedValue);

                string decision =
                    Convert.ToString(prediction["irrigation_need"]);

                string explanation =
                    "ML-predicted irrigation need: " + decision +
                    ". Growth stage: " + ddlGrowthStage.SelectedValue +
                    ". Verify actual field conditions before irrigating.";

                double? suggestedAmount = null;

                bool saved = manager.SaveAdvice(
                    fieldID,
                    userID,
                    soilMoisture,
                    temperature,
                    humidity,
                    rainfall,
                    decision,
                    suggestedAmount,
                    explanation);

                if (saved)
                {
                    ClientScript.RegisterStartupScript(
                        GetType(), "saved",
                        "alert('Irrigation advice saved successfully.');", true);

                    LoadIrrigationHistory(fieldID);
                }
                else
                {
                    ClientScript.RegisterStartupScript(
                        GetType(), "saveFailed",
                        "alert('Unable to save irrigation advice.');", true);
                }
            }
            catch (FormatException)
            {
                ClientScript.RegisterStartupScript(
                    GetType(), "invalidInput",
                    "alert('Please enter valid numbers in all input fields.');", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                ClientScript.RegisterStartupScript(
                    GetType(), "saveError",
                    "alert('An error occurred while saving irrigation advice.');", true);
            }
        }


        private void LoadIrrigationHistory(int fieldID)
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            IrrigationManager manager = new IrrigationManager();

            gvIrrigationHistory.DataSource =
                manager.GetIrrigationHistory(fieldID, userID);

            gvIrrigationHistory.DataBind();
        }

        private Dictionary<string, object> GetIrrigationPrediction(
    string crop,
    double soilMoisture,
    double temperature,
    double humidity,
    double rainfall,
    string growthStage)
        {
            string url = "http://127.0.0.1:5003/predict";

            var input = new Dictionary<string, object>
    {
         { "crop", crop },
        { "Soil_Moisture", soilMoisture },
        { "Temperature_C", temperature },
        { "Humidity", humidity },
        { "Rainfall_mm", rainfall },
        { "Crop_Growth_Stage", growthStage }
    };

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(input);
            byte[] bytes = Encoding.UTF8.GetBytes(json);

            HttpWebRequest request =
                (HttpWebRequest)WebRequest.Create(url);

            request.Method = "POST";
            request.ContentType = "application/json";
            request.Timeout = 10000;
            request.ContentLength = bytes.Length;

            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(bytes, 0, bytes.Length);
            }

            using (HttpWebResponse response =
                (HttpWebResponse)request.GetResponse())
            using (StreamReader reader =
                new StreamReader(response.GetResponseStream()))
            {
                string result = reader.ReadToEnd();

                var prediction =
                    serializer.Deserialize<Dictionary<string, object>>(result);

                if (prediction == null ||
                    !prediction.ContainsKey("irrigation_need"))
                {
                    throw new Exception(
                        "Python API did not return an irrigation prediction.");
                }

                return prediction;
            }
        }
        private string GetIrrigationGuidance(string decision, string growthStage)
        {
            switch (decision.Trim().ToLowerInvariant())
            {
                case "high":
                    return "The model indicates high irrigation need. " +
                           "Check soil moisture and rainfall before irrigating. " +
                           "Avoid excessive watering.";

                case "medium":
                    return "The model indicates moderate irrigation need. " +
                           "Monitor soil moisture and recent rainfall. " +
                           "Determine whether irrigation is necessary.";

                case "low":
                    return "The model indicates low irrigation need. " +
                           "Check current field conditions before adding water.";

                default:
                    return "No guidance is available for this prediction.";
            }

        }

            private string GetPaddyGuidance(string decision, string growthStage)
        {
            string stage = growthStage.Trim().ToLowerInvariant();
            string need = decision.Trim().ToLowerInvariant();

            string stageAdvice;

            switch (stage)
            {
                case "sowing":
                    stageAdvice =
                        "During sowing, monitor soil moisture and follow " +
                        "the water-management requirements for the planting method.";
                    break;

                case "vegetative":
                    stageAdvice =
                        "During vegetative growth, monitor soil moisture " +
                        "and field water conditions regularly.";
                    break;

                case "flowering":
                    stageAdvice =
                        "During flowering, monitor water availability carefully " +
                        "and follow locally recommended paddy water-management practices.";
                    break;

                case "harvest":
                    stageAdvice =
                        "As harvest approaches, follow locally recommended " +
                        "field drainage and harvesting practices.";
                    break;

                default:
                    stageAdvice =
                        "Monitor field conditions and follow local paddy " +
                        "water-management recommendations.";
                    break;
            }

            string needAdvice;

            switch (need)
            {
                case "high":
                    needAdvice =
                        "The model predicts high irrigation need. " +
                        "Check the field and soil moisture before deciding to irrigate.";
                    break;

                case "medium":
                    needAdvice =
                        "The model predicts moderate irrigation need. " +
                        "Check recent rainfall and soil moisture before deciding.";
                    break;

                case "low":
                    needAdvice =
                        "The model predicts low irrigation need. " +
                        "Check actual field conditions before adding water.";
                    break;

                default:
                    needAdvice =
                        "Verify the prediction and assess actual field conditions.";
                    break;
            }

            return stageAdvice + " " + needAdvice;
        }
    }


    }


