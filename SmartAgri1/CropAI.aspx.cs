using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;
using Business;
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
    public partial class CropAI : System.Web.UI.Page
    {
        SmartAgri service = new SmartAgri();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserID"] == null ||
                    Convert.ToString(Session["Role"]) != "Farmer")
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                pnlEmpty.Visible = true;
                pnlResult.Visible = false;

                LoadFarmerFields();


            }
        }
        

protected void btnRecommend_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(ddlField.SelectedValue))
            {
                lblMessage.Text = "Please select a field first.";
                lblMessage.CssClass = "message text-danger";
                return;
            }
            try
            {
                // 1. Collect the values entered by the farmer
                var input = new Dictionary<string, double>
        {
            { "N", double.Parse(txtNitrogen.Text, CultureInfo.InvariantCulture) },
            { "P", double.Parse(txtPhosphorus.Text, CultureInfo.InvariantCulture) },
            { "K", double.Parse(txtPotassium.Text, CultureInfo.InvariantCulture) },
            { "ph", double.Parse(txtPH.Text, CultureInfo.InvariantCulture) },
            { "temperature", double.Parse(txtTemperature.Text, CultureInfo.InvariantCulture) },
            { "humidity", double.Parse(txtHumidity.Text, CultureInfo.InvariantCulture) },
            { "rainfall", double.Parse(txtRainfall.Text, CultureInfo.InvariantCulture) }
        };

                // 2. Convert the values into JSON
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(input);
                byte[] body = Encoding.UTF8.GetBytes(json);

                // 3. Send the data to the Python API
                HttpWebRequest request = (HttpWebRequest)
                    WebRequest.Create("http://127.0.0.1:5000/predict");

                request.Method = "POST";
                request.ContentType = "application/json";
                request.Timeout = 30000;
                request.ContentLength = body.Length;

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(body, 0, body.Length);
                }

                // 4. Receive the Python response
                string responseText;

                using (HttpWebResponse response =
                       (HttpWebResponse)request.GetResponse())
                using (StreamReader reader =
                       new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }

                // 5. Read the returned JSON
                Dictionary<string, object> result =
                    serializer.Deserialize<Dictionary<string, object>>(
                        responseText);

                string crop = Convert.ToString(result["recommended_crop"]);
                ViewState["RecommendedCrop"] = crop;
                ViewState["PredictionFieldID"] = ddlField.SelectedValue;

                ViewState["PredictionN"] = input["N"];
                ViewState["PredictionP"] = input["P"];
                ViewState["PredictionK"] = input["K"];
                ViewState["PredictionPH"] = input["ph"];
                ViewState["PredictionTemperature"] = input["temperature"];
                ViewState["PredictionHumidity"] = input["humidity"];
                ViewState["PredictionRainfall"] = input["rainfall"];

                // 6. Display the recommended crop
                lblCropName.Text = Server.HtmlEncode(crop);

                // 7. Display model confidence, if available
                object confidenceValue = result["confidence"];

                if (confidenceValue != null)
                {
                    double confidence = Convert.ToDouble(
                        confidenceValue, CultureInfo.InvariantCulture);

                    confidence = Math.Max(0, Math.Min(100, confidence));
                    ViewState["PredictionConfidence"] = confidence;
                    lblConfidence.Text = confidence.ToString(
                        "0.##", CultureInfo.InvariantCulture) + "%";

                    pnlConfidenceBar.Style["width"] =
                        confidence.ToString(
                            "0.##", CultureInfo.InvariantCulture) + "%";
                }
                else
                {
                    lblConfidence.Text = "Not available";
                    pnlConfidenceBar.Style["width"] = "0%";
                    ViewState["PredictionConfidence"] = null;
                }

                // 8. Show the result panel
                pnlEmpty.Visible = false;
                pnlResult.Visible = true;

                lblMessage.Text = "Crop prediction completed successfully.";
                lblMessage.CssClass = "message text-success";

                lblPlantField.Text = Server.HtmlEncode(
    ddlField.SelectedItem.Text);
            }
            catch (FormatException)
            {
                lblMessage.Text =
                    "Please enter valid numbers in all seven fields.";
                lblMessage.CssClass = "message text-danger";
            }
            catch (WebException)
            {
                lblMessage.Text =
                    "Could not connect to Python. Make sure app.py is running.";
                lblMessage.CssClass = "message text-danger";
            }
            catch (Exception)
            {
                lblMessage.Text =
                    "An error occurred while generating the prediction.";
                lblMessage.CssClass = "message text-danger";
            }
        }


        private void LoadFarmerFields()
        {
            int userID;

            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "Farmer" ||
                !int.TryParse(
                    Convert.ToString(Session["UserID"]), out userID) ||
                userID <= 0)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            try
            {
                DataTable dt = service.GetFarmerFields(userID);

                ddlField.Items.Clear();
                ddlField.Items.Add(
                    new ListItem("-- Select a Field --", ""));

                foreach (DataRow row in dt.Rows)
                {
                    string fieldID = row["FieldID"].ToString();
                    string fieldName = Convert.ToString(row["FieldName"]);
                    string farmName = Convert.ToString(row["FarmName"]);

                    ddlField.Items.Add(
                        new ListItem(
                            farmName + " - " + fieldName,
                            fieldID));
                }

                if (dt.Rows.Count == 0)
                {
                    lblMessage.Text =
                        "No fields found. Please register a farm and field first.";

                    lblMessage.CssClass = "message text-warning";
                }
            }
            catch (Exception)
            {
                lblMessage.Text =
                    "Unable to load your fields. Please try again.";

                lblMessage.CssClass = "message text-danger";
            }
        }

        protected void btnSaveRecommendation_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "Farmer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (ViewState["RecommendedCrop"] == null ||
                ViewState["PredictionFieldID"] == null)
            {
                lblMessage.Text =
                    "Please get a crop recommendation before saving.";
                lblMessage.CssClass = "message text-danger";
                return;
            }

            int userID;
            int fieldID;

            if (!int.TryParse(Convert.ToString(Session["UserID"]), out userID) ||
                !int.TryParse(
                    Convert.ToString(ViewState["PredictionFieldID"]),
                    out fieldID))
            {
                lblMessage.Text = "Invalid user or field.";
                lblMessage.CssClass = "message text-danger";
                return;
            }

            const string sql = @"
        INSERT INTO  dbo.CropRecommendationHistory
        (
            UserID, FieldID, RecommendedCrop,
            Nitrogen, Phosphorus, Potassium, SoilPH,
            Temperature, Humidity, Rainfall, Confidence
        )
        SELECT
            @UserID, fld.FieldID, @Crop,
            @N, @P, @K, @PH,
            @Temperature, @Humidity, @Rainfall, @Confidence
        FROM Fields fld
        INNER JOIN Farms f ON fld.FarmID = f.FarmID
        INNER JOIN Farmers fr ON f.FarmerID = fr.FarmerID
        WHERE fld.FieldID = @FieldID
          AND fr.UserID = @UserID;";

            string connectionString =
                ConfigurationManager.ConnectionStrings["SmartAgriDB"]
                .ConnectionString;

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@FieldID", fieldID);
                    cmd.Parameters.AddWithValue(
                        "@Crop", Convert.ToString(
                            ViewState["RecommendedCrop"]));

                    cmd.Parameters.AddWithValue(
                        "@N", Convert.ToDouble(ViewState["PredictionN"]));
                    cmd.Parameters.AddWithValue(
                        "@P", Convert.ToDouble(ViewState["PredictionP"]));
                    cmd.Parameters.AddWithValue(
                        "@K", Convert.ToDouble(ViewState["PredictionK"]));
                    cmd.Parameters.AddWithValue(
                        "@PH", Convert.ToDouble(ViewState["PredictionPH"]));
                    cmd.Parameters.AddWithValue(
                        "@Temperature", Convert.ToDouble(
                            ViewState["PredictionTemperature"]));
                    cmd.Parameters.AddWithValue(
                        "@Humidity", Convert.ToDouble(
                            ViewState["PredictionHumidity"]));
                    cmd.Parameters.AddWithValue(
                        "@Rainfall", Convert.ToDouble(
                            ViewState["PredictionRainfall"]));

                    object confidence =
                        ViewState["PredictionConfidence"] ?? DBNull.Value;

                    cmd.Parameters.AddWithValue("@Confidence", confidence);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text =
                            "AI recommendation saved successfully.";
                        lblMessage.CssClass = "message text-success";
                    }
                    else
                    {
                        lblMessage.Text =
                            "Recommendation was not saved. Check that the selected field belongs to your account.";
                        lblMessage.CssClass = "message text-danger";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblMessage.Text = "Database error: " +
                    Server.HtmlEncode(ex.Message);

                lblMessage.CssClass = "message text-danger";
            }
        }
        protected void btnPlantThisCrop_Click(object sender, EventArgs e)
        {
            lblPlantMessage.Text = "";

            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Farmer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (ViewState["RecommendedCrop"] == null ||
         ViewState["PredictionFieldID"] == null)
            {
                lblPlantMessage.Text =
                    "Please get a crop recommendation first.";
                lblPlantMessage.CssClass = "text-danger";
                return;
            }

            string cropName = Convert.ToString(
                       ViewState["RecommendedCrop"]);

            int userID;

            if (!int.TryParse(
                Convert.ToString(Session["UserID"]), out userID))
            {
                lblPlantMessage.Text = "Invalid user session. Please log in again.";
                lblPlantMessage.CssClass = "text-danger";
                return;
            }

            if (string.IsNullOrWhiteSpace(cropName))
            {
                lblPlantMessage.Text = "Please get a crop recommendation first.";
                return;
            }

            DateTime plantingDate;
            DateTime expectedHarvestDate;

            if (!DateTime.TryParseExact(
                txtPlantingDate.Text, "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out plantingDate))
            {
                lblPlantMessage.Text = "Please select a valid planting date.";
                return;
            }

            if (!DateTime.TryParseExact(
                txtExpectedHarvestDate.Text, "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out expectedHarvestDate))
            {
                lblPlantMessage.Text = "Please select an expected harvest date.";
                return;
            }

            if (expectedHarvestDate < plantingDate)
            {
                lblPlantMessage.Text =
                    "The expected harvest date cannot be before the planting date.";
                return;
            }

            int fieldID;

            if (!int.TryParse(
                Convert.ToString(ViewState["PredictionFieldID"]), out fieldID))
            {
                lblPlantMessage.Text = "Invalid field selection. Please get a new recommendation.";
                lblPlantMessage.CssClass = "text-danger";
                return;
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings["SmartAgriDB"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Verify that this field belongs to the logged-in farmer.
                string fieldQuery = @"
            SELECT COUNT(*)
            FROM Fields f
            INNER JOIN Farms fm ON f.FarmID = fm.FarmID
            INNER JOIN Farmers fr ON fm.FarmerID = fr.FarmerID
            WHERE f.FieldID = @FieldID
              AND fr.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(fieldQuery, con))
                {
                    cmd.Parameters.Add("@FieldID", SqlDbType.Int).Value = fieldID;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        lblPlantMessage.Text =
                            "The selected field does not belong to your account.";
                        return;
                    }
                }

                // Find the crop ID returned by the Python model.
                string cropQuery = @"
            SELECT CropID
            FROM Crops
            WHERE LTRIM(RTRIM(CropName)) = @CropName";

                int cropID;

                using (SqlCommand cmd = new SqlCommand(cropQuery, con))
                {
                    cmd.Parameters.Add("@CropName", SqlDbType.VarChar, 100)
                        .Value = cropName;

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        lblPlantMessage.Text =
                            "The recommended crop is not registered in the Crops table. " +
                            "Please register the crop before planting it.";
                        return;
                    }

                    cropID = Convert.ToInt32(result);
                }

                // Save the farmer's planting record.
                string insertQuery = @"
            INSERT INTO FieldCrops
                (FieldID, CropID, PlantingDate,
                 ExpectedHarvestDate, ActualHarvestDate, Status)
            VALUES
                (@FieldID, @CropID, @PlantingDate,
                 @ExpectedHarvestDate, NULL, @Status)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.Add("@FieldID", SqlDbType.Int).Value = fieldID;
                    cmd.Parameters.Add("@CropID", SqlDbType.Int).Value = cropID;
                    cmd.Parameters.Add("@PlantingDate", SqlDbType.Date)
                        .Value = plantingDate;
                    cmd.Parameters.Add("@ExpectedHarvestDate", SqlDbType.Date)
                        .Value = expectedHarvestDate;
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar, 30)
                        .Value = "Planned";

                    cmd.ExecuteNonQuery();
                }
            }

            lblPlantMessage.Text =
                "Crop planting record saved successfully!";

            lblPlantMessage.CssClass = "text-success";
        }


    }
}
 