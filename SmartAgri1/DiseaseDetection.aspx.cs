using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SmartAgri1
{
    public partial class DiseaseDetection : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
               Session["Role"] == null ||
               Session["Role"].ToString() != "Farmer")
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                LoadFieldCrops();
                LoadDiseaseHistory();
            }

        }

        protected void btnDetectDisease_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            // Check whether a field crop has been selected.
            if (string.IsNullOrWhiteSpace(ddlFieldCrop.SelectedValue))
            {
                lblMessage.Text = "Please select a field and crop first.";
                lblMessage.CssClass = "disease-message text-danger";
                return;
            }

            // Check whether an image has been uploaded.
            if (!fuLeafImage.HasFile)
            {
                lblMessage.Text = "Please upload a crop leaf image.";
                lblMessage.CssClass = "disease-message text-danger";
                return;
            }

            // Check the file extension.
            string extension = System.IO.Path.GetExtension(
                fuLeafImage.FileName).ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                lblMessage.Text = "Please upload a JPG or PNG image.";
                lblMessage.CssClass = "disease-message text-danger";
                return;
            }

            // The image has passed basic validation.
            // Python model integration will be added here.

            try
            {
                int userID = Convert.ToInt32(Session["UserID"]);

                int fieldCropID = Convert.ToInt32(ddlFieldCrop.SelectedValue);

                string cropName = GetSelectedCropName(fieldCropID, userID);

                if (string.IsNullOrWhiteSpace(cropName))
                {
                    lblMessage.Text = "Invalid field or crop selection.";
                    lblMessage.CssClass = "disease-message text-danger";
                    return;
                }

                if (!cropName.Equals("Rice", StringComparison.OrdinalIgnoreCase) &&
                    !cropName.Equals("Coffee", StringComparison.OrdinalIgnoreCase))
                {
                    lblMessage.Text =
                        "Disease detection is currently available only for Rice and Coffee.";

                    lblMessage.CssClass = "disease-message text-danger";
                    return;
                }

                string apiUrl = "http://127.0.0.1:5001/predict";

                string boundary = "----SmartAgriBoundary" +
                                  Guid.NewGuid().ToString("N");

                HttpWebRequest request =
                    (HttpWebRequest)WebRequest.Create(apiUrl);

                request.Method = "POST";
                request.ContentType = "multipart/form-data; boundary=" + boundary;
                request.Timeout = 120000;
                request.ReadWriteTimeout = 120000;

                using (MemoryStream memory = new MemoryStream())
                {
                    // Send the selected crop name.
                    byte[] cropHeader = Encoding.UTF8.GetBytes(
                        "--" + boundary + "\r\n" +
                        "Content-Disposition: form-data; name=\"crop\"\r\n\r\n" +
                        cropName + "\r\n");

                    memory.Write(cropHeader, 0, cropHeader.Length);

                    // Send the leaf image.
                    byte[] header = Encoding.UTF8.GetBytes(
                        "--" + boundary + "\r\n" +
                        "Content-Disposition: form-data; name=\"image\"; " +
                        "filename=\"leaf" + extension + "\"\r\n" +
                        "Content-Type: application/octet-stream\r\n\r\n");

                    memory.Write(header, 0, header.Length);

                    fuLeafImage.FileContent.CopyTo(memory);

                    byte[] footer = Encoding.UTF8.GetBytes(
                        "\r\n--" + boundary + "--\r\n");

                    memory.Write(footer, 0, footer.Length);

                    byte[] body = memory.ToArray();

                    request.ContentLength = body.Length;

                    using (Stream requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(body, 0, body.Length);
                    }
                }

                string responseText;

                using (HttpWebResponse response =
                    (HttpWebResponse)request.GetResponse())
                using (StreamReader reader =
                    new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                Dictionary<string, object> result =
                    serializer.Deserialize<Dictionary<string, object>>(
                        responseText);

                string disease = Convert.ToString(result["predicted_disease"]);

                double confidence = Convert.ToDouble(
                    result["confidence"],
                    System.Globalization.CultureInfo.InvariantCulture);

                // Convert confidence to percentage if API returns 0-1.
                if (confidence <= 1.0)
                {
                    confidence *= 100.0;
                }

                ViewState["DiseaseConfidence"] = confidence;

                // Read treatment and prevention advice returned by Python.
                string treatmentAdvice = result.ContainsKey("treatment_advice")
                    ? Convert.ToString(result["treatment_advice"])
                    : "Please consult an agricultural officer.";

                string preventionAdvice = result.ContainsKey("prevention_advice")
                    ? Convert.ToString(result["prevention_advice"])
                    : "Use healthy seeds and follow recommended field hygiene.";

                // Save the uploaded image
                string uploadFolder = Server.MapPath("~/Uploads/DiseaseLeaves/");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                string imageFileName = Guid.NewGuid().ToString("N") + extension;
                string imageFullPath = Path.Combine(uploadFolder, imageFileName);

                fuLeafImage.SaveAs(imageFullPath);

                string imagePath = "~/Uploads/DiseaseLeaves/" + imageFileName;

                // Store prediction details in ViewState
                ViewState["PredictedDisease"] = disease;
                ViewState["DiseaseConfidence"] = confidence;
                ViewState["TreatmentAdvice"] = treatmentAdvice;
                ViewState["PreventionAdvice"] = preventionAdvice;
                ViewState["PredictedFieldCropID"] = ddlFieldCrop.SelectedValue;
                ViewState["DiseaseImagePath"] = imagePath;

                // Continue with your existing code to display the prediction
                lblDiseaseName.Text = Server.HtmlEncode(disease);

                // The API should return confidence between 0 and 1.
                if (confidence <= 1.0)
                {
                    confidence *= 100.0;
                }


                lblDiseaseName.Text = Server.HtmlEncode(disease);
                // Display treatment advice safely.
                litTreatment.Text =
                    "<p>" + Server.HtmlEncode(treatmentAdvice) + "</p>";

                // Display prevention advice safely.
                litPrevention.Text =
                    "<p>" + Server.HtmlEncode(preventionAdvice) + "</p>";
                lblConfidence.Text = confidence.ToString("0.00") + "%";

                // Show the prediction panel and hide the empty-state panel.
                pnlNoResult.Visible = false;
                pnlResult.Visible = true;

                // Update the confidence progress bar.
                double safeConfidence = Math.Max(0, Math.Min(100, confidence));
                pnlConfidenceBar.Style["width"] =
                    safeConfidence.ToString(
                        "0.##",
                        System.Globalization.CultureInfo.InvariantCulture
                    ) + "%";

                pnlConfidenceBar.Attributes["role"] = "progressbar";
                pnlConfidenceBar.Attributes["aria-valuenow"] =
                    safeConfidence.ToString(
                        "0.##",
                        System.Globalization.CultureInfo.InvariantCulture
                    );
                pnlConfidenceBar.Attributes["aria-valuemin"] = "0";
                pnlConfidenceBar.Attributes["aria-valuemax"] = "100";

                // Display the success message.
                lblMessage.Text = "Disease prediction completed successfully.";
                lblMessage.CssClass = "disease-message text-success";


            }

            catch (WebException ex)
            {
                string details = ex.Message;
                string status = "Connection Error";

                if (ex.Response != null)
                {
                    HttpWebResponse response =
                        (HttpWebResponse)ex.Response;

                    status = response.StatusCode.ToString();

                    using (StreamReader reader =
                        new StreamReader(response.GetResponseStream()))
                    {
                        details = reader.ReadToEnd();
                    }
                }

                System.Diagnostics.Debug.WriteLine(
                    "API STATUS: " + status);

                System.Diagnostics.Debug.WriteLine(
                    "API DETAILS: " + details);

                lblMessage.Text =
                    "API Error: " + Server.HtmlEncode(status) +
                    " - " + Server.HtmlEncode(details);

                lblMessage.CssClass = "disease-message text-danger";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblMessage.Text = "Prediction failed: " +
                    Server.HtmlEncode(ex.Message);

                lblMessage.CssClass = "disease-message text-danger";
            }

        }

        protected void btnSaveRecord_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            // Confirm that a prediction exists.
            if (ViewState["PredictedDisease"] == null ||
                ViewState["DiseaseImagePath"] == null ||
                ViewState["DiseaseConfidence"] == null ||
                ViewState["PredictedFieldCropID"] == null)
            {
                lblMessage.Text =
                    "Please detect a disease again before saving the record.";
                lblMessage.CssClass = "disease-message text-danger";
                return;
            }

            try
            {
                int userID = Convert.ToInt32(Session["UserID"]);

                int fieldCropID = Convert.ToInt32(
                    ViewState["PredictedFieldCropID"]);

                string imagePath = Convert.ToString(
                    ViewState["DiseaseImagePath"]);

                string disease = Convert.ToString(
                    ViewState["PredictedDisease"]);

                double confidence = Convert.ToDouble(
                    ViewState["DiseaseConfidence"],
                    System.Globalization.CultureInfo.InvariantCulture);

                string treatment = Convert.ToString(
                    ViewState["TreatmentAdvice"]);

                string prevention = Convert.ToString(
                    ViewState["PreventionAdvice"]);

                string recommendation =
                    "Treatment: " + treatment +
                    " Prevention: " + prevention;

                // Your Recommendation column is varchar(1000).
                if (recommendation.Length > 1000)
                {
                    recommendation = recommendation.Substring(0, 1000);
                }

                string connectionString =
                    ConfigurationManager.ConnectionStrings["SmartAgriDB"]
                    .ConnectionString;

                string sql = @"
            INSERT INTO dbo.DiseaseRecords
            (
                FieldCropID,
                ImagePath,
                DiseaseName,
                ConfidenceScore,
                DetectedDate,
                Recommendation,
                CaseStatus
            )
            SELECT
                fc.FieldCropID,
                @ImagePath,
                @DiseaseName,
                @ConfidenceScore,
                GETDATE(),
                @Recommendation,
                @CaseStatus
            FROM dbo.FieldCrops fc
            INNER JOIN dbo.Fields f
                ON fc.FieldID = f.FieldID
            INNER JOIN dbo.Farms fm
                ON f.FarmID = fm.FarmID
            INNER JOIN dbo.Farmers fr
                ON fm.FarmerID = fr.FarmerID
            WHERE fc.FieldCropID = @FieldCropID
              AND fr.UserID = @UserID;";

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@FieldCropID", SqlDbType.Int)
                        .Value = fieldCropID;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    cmd.Parameters.Add("@ImagePath", SqlDbType.VarChar, 500)
                        .Value = imagePath;

                    cmd.Parameters.Add("@DiseaseName", SqlDbType.VarChar, 100)
                        .Value = disease;

                    SqlParameter confidenceParameter =
                        cmd.Parameters.Add(
                            "@ConfidenceScore", SqlDbType.Decimal);

                    confidenceParameter.Precision = 5;
                    confidenceParameter.Scale = 2;
                    confidenceParameter.Value = confidence;

                    cmd.Parameters.Add(
                        "@Recommendation", SqlDbType.VarChar, 1000)
                        .Value = recommendation;

                    cmd.Parameters.Add(
                        "@CaseStatus", SqlDbType.VarChar, 30)
                        .Value = "Pending";

                    con.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        lblMessage.Text =
                            "The record was not saved. Please check your selected field crop.";
                        lblMessage.CssClass =
                            "disease-message text-danger";
                        return;
                    }
                }

                LoadDiseaseHistory();

                lblMessage.Text =
                    "Disease record saved successfully!";
                lblMessage.CssClass =
                    "disease-message text-success";

                // Clear the stored prediction to avoid duplicate saves.
                ViewState.Remove("DiseaseImagePath");
                ViewState.Remove("PredictedDisease");
                ViewState.Remove("DiseaseConfidence");
                ViewState.Remove("TreatmentAdvice");
                ViewState.Remove("PreventionAdvice");
                ViewState.Remove("PredictedFieldCropID");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                lblMessage.Text =
                    "Could not save the record. Check the database connection and error log.";
                lblMessage.CssClass =
                    "disease-message text-danger";
            }
        }

        private void LoadFieldCrops()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["SmartAgriDB"]
                .ConnectionString;

            int userID = Convert.ToInt32(Session["UserID"]);

            string sql = @"
        SELECT
            fc.FieldCropID,
            f.FieldName,
            c.CropName
        FROM dbo.FieldCrops fc
        INNER JOIN dbo.Fields f
            ON fc.FieldID = f.FieldID
        INNER JOIN dbo.Farms fm
            ON f.FarmID = fm.FarmID
        INNER JOIN dbo.Farmers fr
            ON fm.FarmerID = fr.FarmerID
        INNER JOIN dbo.Crops c
            ON fc.CropID = c.CropID
        WHERE fr.UserID = @UserID
        ORDER BY f.FieldName, c.CropName;";

            using (SqlConnection con =
                new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    ddlFieldCrop.DataSource = dt;
                    ddlFieldCrop.DataTextField = "FieldCropDisplay";
                    ddlFieldCrop.DataValueField = "FieldCropID";

                    // Create a readable label for the dropdown.
                    if (!dt.Columns.Contains("FieldCropDisplay"))
                    {
                        dt.Columns.Add("FieldCropDisplay", typeof(string));
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        row["FieldCropDisplay"] =
                            Convert.ToString(row["FieldName"]) + " - " +
                            Convert.ToString(row["CropName"]);
                    }

                    ddlFieldCrop.DataBind();

                    ddlFieldCrop.Items.Insert(
                        0,
                        new ListItem("-- Select Field and Crop --", "")
                    );

                    if (dt.Rows.Count == 0)
                    {
                        lblMessage.Text =
                            "No planted crops found. Please record a crop for one of your fields first.";
                        lblMessage.CssClass =
                            "disease-message text-warning";
                    }
                }
            }
        }

        private void LoadDiseaseHistory()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["SmartAgriDB"]
                .ConnectionString;

            int userID = Convert.ToInt32(Session["UserID"]);

            string sql = @"
        SELECT
            dr.DiseaseName,
            dr.ConfidenceScore,
            dr.DetectedDate,
            dr.Recommendation
        FROM dbo.DiseaseRecords dr
        INNER JOIN dbo.FieldCrops fc
            ON dr.FieldCropID = fc.FieldCropID
        INNER JOIN dbo.Fields f
            ON fc.FieldID = f.FieldID
        INNER JOIN dbo.Farms fm
            ON f.FarmID = fm.FarmID
        INNER JOIN dbo.Farmers fr
            ON fm.FarmerID = fr.FarmerID
        WHERE fr.UserID = @UserID
        ORDER BY dr.DetectedDate DESC;";

            using (SqlConnection con =
                new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();

                    adapter.Fill(dt);

                    gvDiseaseHistory.DataSource = dt;
                    gvDiseaseHistory.DataBind();
                }
            }
        }

            private string GetSelectedCropName(int fieldCropID, int userID)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["SmartAgriDB"]
                .ConnectionString;

            string sql = @"
        SELECT c.CropName
        FROM dbo.FieldCrops fc
        INNER JOIN dbo.Fields f ON fc.FieldID = f.FieldID
        INNER JOIN dbo.Farms fm ON f.FarmID = fm.FarmID
        INNER JOIN dbo.Farmers fr ON fm.FarmerID = fr.FarmerID
        INNER JOIN dbo.Crops c ON fc.CropID = c.CropID
        WHERE fc.FieldCropID = @FieldCropID
          AND fr.UserID = @UserID";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@FieldCropID", SqlDbType.Int).Value = fieldCropID;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null ? null : result.ToString();
            }
        }
    }
    }

    
   
