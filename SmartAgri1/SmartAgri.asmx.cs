
using Business;
using Managers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

namespace SmartAgri1
{
    [WebService(Namespace = "http://smartagri.lk/services")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class SmartAgri : WebService
    {
        private UserManager userManager = new UserManager();
        private readonly FieldManager fieldManager = new FieldManager();
        private readonly YieldManager yieldManager =
           new YieldManager();
        private readonly IrrigationManager irrigationManager =
    new IrrigationManager();
        private readonly ReportManager reportManager = new ReportManager();
        private CropManager cropManager = new CropManager();

        [WebMethod(Description = "Check whether an email is registered.")]
        public bool EmailExists(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return userManager.EmailExists(email.Trim());
        }

        [WebMethod(Description = "Retrieve a user's public account details by email.")]
        public User GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return userManager.GetUserByEmail(email.Trim());
        }

        [WebMethod(Description = "Check that the SmartAgri service is running.")]
        public string HealthCheck()
        {
            return "SmartAgri Web Service is online. Server time: " +
                   DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [WebMethod(Description = "Register a new farmer account.")]
        public string RegisterFarmer(
            string fullName,
            string email,
            string phone,
            string nic,
            string password,
            string confirmPassword,
            string district)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return "Please fill in all required fields.";
            }

            if (password != confirmPassword)
            {
                return "Passwords do not match.";
            }

            if (password.Length < 8)
            {
                return "Password must contain at least 8 characters.";
            }

            try
            {
                bool registered = userManager.RegisterFarmer(
                    fullName.Trim(),
                    email.Trim(),
                    phone,
                    password,
                    district
                );

                if (registered)
                {
                    return "Farmer registered successfully.";
                }

                return "This email is already registered or the details are invalid.";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.ToString();
            }
        }




        [WebMethod(Description = "Login to a SmartAgri account.", MessageName = "LoginUser")]
        public LoginResponse Login(string email, string password)
        {
            LoginResponse result = new LoginResponse
            {
                Success = false,
                Message = "Invalid email or password."
            };

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
            {
                result.Message = "Please enter your email and password.";
                return result;
            }

            try
            {
                UserManager userManager = new UserManager();

                // Validate credentials using the existing UserManager.
                var user = userManager.Login(email.Trim(), password);

                if (user == null)
                {
                    return result;
                }

                result.Success = true;
                result.Message = "Login successful.";
                result.UserID = user.UserID;
                result.Username = user.UserName;
                result.Email = user.Email;
                result.Role = user.Role;
                result.FirstName = user.UserName;

                // Retrieve the farmer's details if this is a farmer account.
                if (user.Role == "Farmer")
                {
                    var farmer =
                        userManager.GetFarmerByUserID(user.UserID);

                    if (farmer == null)
                    {
                        result.Success = false;
                        result.Message =
                            "Farmer profile not found. Please contact support.";
                        return result;
                    }

                    result.FarmerID = farmer.FarmerID;
                    result.FirstName = farmer.FirstName;
                }

                return result;
            }
            catch (Exception)
            {
                // Do not expose database or server exception details.
                result.Success = false;
                result.Message =
                    "Unable to log in right now. Please try again.";

                return result;
            }
        }


        [WebMethod(Description = "Get administrator dashboard statistics.")]
        public AdminDashboardResponses GetAdminDashboardData()
        {
            AdminDashboardResponses response = new AdminDashboardResponses();

            try
            {
                AdminManager manager = new AdminManager();

                response.TotalFarmers = manager.TotalFarmers();
                response.TotalFarms = manager.TotalFarms();
                response.ActiveUsers = manager.ActiveUsers();
                response.TotalAIPredictions = manager.TotalAIPredictions();

                response.RecentUsers = manager.GetRecentUsers(8);
                response.Success = true;
                response.Message = "Dashboard data loaded successfully.";

                return response;
            }
            catch (Exception)
            {
                response.Success = false;
                response.Message = "Unable to load dashboard data.";
                return response;
            }
        }

        [WebMethod(Description = "Get agricultural officer dashboard data.")]
        public Business.AgricultureOfficerDashboardData GetOfficerDashboardData()
        {
            Business.AgricultureOfficerDashboardData result =
                new Business.AgricultureOfficerDashboardData();

            try
            {
                // Require an authenticated officer session.
                if (Context.Session == null ||
                    Context.Session["UserID"] == null ||
                    Convert.ToString(Context.Session["Role"])
                        != "AgriculturalOfficer")
                {
                    result.Success = false;
                    result.Message = "Please log in as an agricultural officer.";
                    return result;
                }

                int officerUserID =
                    Convert.ToInt32(Context.Session["UserID"]);

                Business.OfficerManager manager =
                    new Business.OfficerManager();

                return manager.GetDashboardData(officerUserID);
            }
            catch (Exception)
            {
                result.Success = false;
                result.Message = "Unable to load officer dashboard data.";
                return result;
            }
        }

        [WebMethod]
        public DataTable GetFarmerFields(int userID)
        {
            if (userID <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }

            return fieldManager.GetFieldsByUserId(userID);
        }


        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetFarmerFieldCrops()
        {
            if (Context.Session["UserID"] == null ||
                Convert.ToString(Context.Session["Role"]) != "Farmer")
            {
                Context.Response.StatusCode = 401;
                return new { Success = false, Message = "Please log in as a farmer." };
            }

            int userID = Convert.ToInt32(Context.Session["UserID"]);

            string cs = ConfigurationManager
                .ConnectionStrings["SmartAgriDB"].ConnectionString;

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"
            SELECT
                fc.FieldCropID,
                f.FieldName,
                fm.FarmName,
                c.CropName
            FROM FieldCrops fc
            INNER JOIN Fields f ON fc.FieldID = f.FieldID
            INNER JOIN Farms fm ON f.FarmID = fm.FarmID
            INNER JOIN Farmers fr ON fm.FarmerID = fr.FarmerID
            INNER JOIN Crops c ON fc.CropID = c.CropID
            WHERE fr.UserID = @UserID
            ORDER BY fm.FarmName, f.FieldName, c.CropName";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            var crops = new List<object>();

            foreach (DataRow row in dt.Rows)
            {
                crops.Add(new
                {
                    FieldCropID = Convert.ToInt32(row["FieldCropID"]),
                    DisplayName =
                        row["FarmName"] + " - " +
                        row["FieldName"] + " - " +
                        row["CropName"]
                });
            }

            return new { Success = true, Data = crops };
        }


        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object SaveDiseaseDetection(
            int fieldCropID,
            string imagePath,
            string diseaseName,
            decimal confidenceScore,
            string recommendation)
        {
            if (Context.Session["UserID"] == null ||
                Convert.ToString(Context.Session["Role"]) != "Farmer")
            {
                Context.Response.StatusCode = 401;
                return new { Success = false, Message = "Please log in as a farmer." };
            }

            if (fieldCropID <= 0 ||
                string.IsNullOrWhiteSpace(imagePath) ||
                string.IsNullOrWhiteSpace(diseaseName) ||
                confidenceScore < 0 || confidenceScore > 100)
            {
                return new { Success = false, Message = "Invalid detection details." };
            }

            int userID = Convert.ToInt32(Context.Session["UserID"]);

            string cs = ConfigurationManager
                .ConnectionStrings["SmartAgriDB"].ConnectionString;

            // Verify that this crop belongs to the current farmer.
            using (SqlConnection con = new SqlConnection(cs))
            {
                string checkSql = @"
            SELECT COUNT(*)
            FROM FieldCrops fc
            INNER JOIN Fields f ON fc.FieldID = f.FieldID
            INNER JOIN Farms fm ON f.FarmID = fm.FarmID
            INNER JOIN Farmers fr ON fm.FarmerID = fr.FarmerID
            WHERE fc.FieldCropID = @FieldCropID
              AND fr.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(checkSql, con))
                {
                    cmd.Parameters.Add("@FieldCropID", SqlDbType.Int)
                        .Value = fieldCropID;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    con.Open();

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        return new
                        {
                            Success = false,
                            Message = "The selected crop is not available to your account."
                        };
                    }
                }
            }

            DiseaseManager manager = new DiseaseManager();

            int rows = manager.SaveDiseaseRecord(
                fieldCropID,
                imagePath,
                diseaseName,
                confidenceScore,
                recommendation);

            return new
            {
                Success = rows > 0,
                Message = rows > 0
                    ? "Disease detection saved successfully."
                    : "The detection record could not be saved."
            };
        }


        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetDiseaseHistory(int fieldCropID)
        {
            if (Context.Session["UserID"] == null ||
                Convert.ToString(Context.Session["Role"]) != "Farmer")
            {
                Context.Response.StatusCode = 401;
                return new { Success = false, Message = "Please log in as a farmer." };
            }

            int userID = Convert.ToInt32(Context.Session["UserID"]);

            string cs = ConfigurationManager
                .ConnectionStrings["SmartAgriDB"].ConnectionString;

            // Verify ownership before retrieving records.
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"
            SELECT COUNT(*)
            FROM FieldCrops fc
            INNER JOIN Fields f ON fc.FieldID = f.FieldID
            INNER JOIN Farms fm ON f.FarmID = fm.FarmID
            INNER JOIN Farmers fr ON fm.FarmerID = fr.FarmerID
            WHERE fc.FieldCropID = @FieldCropID
              AND fr.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@FieldCropID", SqlDbType.Int)
                        .Value = fieldCropID;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    con.Open();

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        return new
                        {
                            Success = false,
                            Message = "The selected crop is invalid."
                        };
                    }
                }
            }

            DiseaseManager manager = new DiseaseManager();
            DataTable dt = manager.GetDiseaseRecords(fieldCropID);

            var records = new List<object>();

            foreach (DataRow row in dt.Rows)
            {
                records.Add(new
                {
                    DiseaseRecordID = Convert.ToInt32(row["DiseaseRecordID"]),
                    DiseaseName = Convert.ToString(row["DiseaseName"]),
                    ConfidenceScore = Convert.ToDecimal(row["ConfidenceScore"]),
                    DetectedDate = Convert.ToDateTime(row["DetectedDate"])
                        .ToString("yyyy-MM-dd HH:mm"),
                    Recommendation = Convert.ToString(row["Recommendation"]),
                    ImagePath = Convert.ToString(row["ImagePath"])
                });
            }

            return new { Success = true, Data = records };
        }
        private int GetLoggedInUserID()
        {
            if (Context.Session["UserID"] == null ||
                Context.Session["Role"] == null ||
                Context.Session["Role"].ToString() != "Farmer")
            {
                throw new UnauthorizedAccessException(
                    "Please log in as a farmer.");
            }

            return Convert.ToInt32(Context.Session["UserID"]);
        }
        [WebMethod(EnableSession = true)]
        public List<Dictionary<string, object>> GetYieldFields()
        {
            int userID = GetLoggedInUserID();
            DataTable dt = yieldManager.GetFields(userID);
            return ToList(dt);
        }

        [WebMethod(EnableSession = true)]
        public List<Dictionary<string, object>> GetYieldCrops(int fieldID)
        {
            int userID = GetLoggedInUserID();

            DataTable dt =
                yieldManager.GetPlantedCrops(fieldID, userID);

            return ToList(dt);
        }

        [WebMethod(EnableSession = true)]
        public Dictionary<string, object> PredictYield(
            int fieldCropID,
            double rainfall,
            double temperature,
            double humidity)
        {
            int userID = GetLoggedInUserID();

            return yieldManager.PredictYield(
                fieldCropID,
                userID,
                rainfall,
                temperature,
                humidity);
        }

        private List<Dictionary<string, object>> ToList(DataTable dt)
        {
            var rows = new List<Dictionary<string, object>>();

            foreach (DataRow row in dt.Rows)
            {
                var item = new Dictionary<string, object>();

                foreach (DataColumn column in dt.Columns)
                {
                    item[column.ColumnName] =
                        row[column] == DBNull.Value
                            ? null
                            : row[column];
                }

                rows.Add(item);
            }

            return rows;
        }

        [WebMethod(EnableSession = true)]
        public bool SaveYieldPrediction(
        int fieldCropID,
        double predictedYield,
        double? confidenceScore)
        {
            int userID = GetLoggedInUserID();

            return yieldManager.SaveYieldPrediction(
                   fieldCropID,
                   userID,
                   predictedYield,
                    confidenceScore);
        }


        private int GetLoggedInFarmerUserID()
        {
            if (Context.Session == null ||
                Context.Session["UserID"] == null ||
                Convert.ToString(Context.Session["Role"]) != "Farmer")
            {
                throw new UnauthorizedAccessException(
                    "Please log in as a farmer.");
            }

            return Convert.ToInt32(Context.Session["UserID"]);
        }

        // 1. Get fields belonging to the logged-in farmer
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<IrrigationFieldOption> GetIrrigationFields()
        {
            int userID = GetLoggedInFarmerUserID();

            DataTable dt = irrigationManager.GetFields(userID);

            List<IrrigationFieldOption> fields =
                new List<IrrigationFieldOption>();

            foreach (DataRow row in dt.Rows)
            {
                fields.Add(new IrrigationFieldOption
                {
                    FieldID = Convert.ToInt32(row["FieldID"]),
                    FieldName = Convert.ToString(row["FieldName"])
                });
            }

            return fields;
        }

        // 2. Calculate irrigation advice
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public Dictionary<string, object> CalculateIrrigationAdvice(
            int fieldID,
            double soilMoisture,
            double temperature,
            double humidity,
            double rainfall)
        {
            int userID = GetLoggedInFarmerUserID();

            return irrigationManager.CalculateAdvice(
                fieldID,
                userID,
                soilMoisture,
                temperature,
                humidity,
                rainfall);
        }

        // 3. Save irrigation advice
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public bool SaveIrrigationAdvice(
            int fieldID,
            double soilMoisture,
            double temperature,
            double humidity,
            double rainfall)
        {
            int userID = GetLoggedInFarmerUserID();

            // Recalculate the advice on the server.
            // Do not trust a decision sent by the browser.
            Dictionary<string, object> advice =
                irrigationManager.CalculateAdvice(
                    fieldID,
                    userID,
                    soilMoisture,
                    temperature,
                    humidity,
                    rainfall);

            string waterDecision =
                Convert.ToString(advice["WaterDecision"]);

            string explanation =
                Convert.ToString(advice["Explanation"]);

            double? suggestedWaterAmount = null;

            if (advice["SuggestedWaterAmount"] != null &&
                advice["SuggestedWaterAmount"] != DBNull.Value)
            {
                suggestedWaterAmount = Convert.ToDouble(
                    advice["SuggestedWaterAmount"]);
            }

            return irrigationManager.SaveAdvice(
                fieldID,
                userID,
                soilMoisture,
                temperature,
                humidity,
                rainfall,
                waterDecision,
                suggestedWaterAmount,
                explanation);
        }

        // 4. Get irrigation history for a selected field
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<IrrigationHistoryItem> GetIrrigationHistory(
            int fieldID)
        {
            int userID = GetLoggedInFarmerUserID();

            DataTable dt =
                irrigationManager.GetIrrigationHistory(fieldID, userID);

            List<IrrigationHistoryItem> history =
                new List<IrrigationHistoryItem>();

            foreach (DataRow row in dt.Rows)
            {
                history.Add(new IrrigationHistoryItem
                {
                    AdviceDate = Convert.ToDateTime(row["AdviceDate"]),

                    WaterDecision =
                        Convert.ToString(row["WaterDecision"]),

                    SuggestedWaterAmount =
                        row["SuggestedWaterAmount"] == DBNull.Value
                            ? (double?)null
                            : Convert.ToDouble(row["SuggestedWaterAmount"]),

                    Explanation =
                        Convert.ToString(row["Explanation"])
                });
            }

            return history;
        }
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public DataTable GetReportFarms()
        {
            int userID = Convert.ToInt32(Session["UserID"]);
            return reportManager.GetFarms(userID);
        }

        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public DataTable GetReportCrops()
        {
            int userID = Convert.ToInt32(Session["UserID"]);
            return reportManager.GetCrops(userID);
        }




        // Get crop recommendation history for Reports page
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public DataTable GetCropRecommendationReport(
            string fromDate,
            string toDate,
            int farmID,
            int cropID)
        {
            // Validate farmer session
            if (Context.Session == null ||
                Context.Session["UserID"] == null ||
                Convert.ToString(Context.Session["Role"]) != "Farmer")
            {
                throw new UnauthorizedAccessException(
                    "Please log in as a farmer.");
            }

            int userID =
                Convert.ToInt32(Context.Session["UserID"]);

            DateTime? from = null;
            DateTime? to = null;

            // Parse From Date
            if (!string.IsNullOrWhiteSpace(fromDate))
            {
                DateTime parsedFrom;

                if (!DateTime.TryParseExact(
                    fromDate,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out parsedFrom))
                {
                    throw new ArgumentException("Invalid From Date.");
                }

                from = parsedFrom.Date;
            }

            // Parse To Date
            if (!string.IsNullOrWhiteSpace(toDate))
            {
                DateTime parsedTo;

                if (!DateTime.TryParseExact(
                    toDate,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out parsedTo))
                {
                    throw new ArgumentException("Invalid To Date.");
                }

                to = parsedTo.Date;
            }

            if (from.HasValue && to.HasValue &&
                from.Value.Date > to.Value.Date)
            {
                throw new ArgumentException(
                    "From Date cannot be later than To Date.");
            }

            return reportManager.GetCropRecommendationHistory(
                userID,
                from,
                to,
                farmID > 0 ? (int?)farmID : null,
                cropID > 0 ? (int?)cropID : null
            );
        }

            private bool IsAdmin()
        {
            return HttpContext.Current != null
                && HttpContext.Current.Session != null
                && HttpContext.Current.Session["UserID"] != null
                && HttpContext.Current.Session["Role"] != null
                && HttpContext.Current.Session["Role"].ToString() == "Admin";
        }

        // CROP DATA MODEL
        public class CropInfo
        {
            public int CropID { get; set; }
            public string CropName { get; set; }
            public string ScientificName { get; set; }
            public string CropCategory { get; set; }
            public int GrowingPeriodDays { get; set; }
            public string Description { get; set; }
        }

        // GET ALL CROPS / SEARCH
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<CropInfo> GetCrops(string search)
        {
            if (!IsAdmin())
                throw new Exception("Administrator access required.");

            DataTable dt = cropManager.GetCrops(search ?? "");

            List<CropInfo> crops = new List<CropInfo>();

            foreach (DataRow row in dt.Rows)
            {
                crops.Add(new CropInfo
                {
                    CropID = Convert.ToInt32(row["CropID"]),
                    CropName = Convert.ToString(row["CropName"]),
                    ScientificName = row["ScientificName"] == DBNull.Value
                        ? "" : Convert.ToString(row["ScientificName"]),
                    CropCategory = Convert.ToString(row["CropCategory"]),
                    GrowingPeriodDays = Convert.ToInt32(row["GrowingPeriodDays"]),
                    Description = row["Description"] == DBNull.Value
                        ? "" : Convert.ToString(row["Description"])
                });
            }

            return crops;
        }

        // GET CROP BY ID
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public CropInfo GetCropByID(int cropID)
        {
            if (!IsAdmin())
                throw new Exception("Administrator access required.");

            DataTable dt = cropManager.GetCropByID(cropID);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new CropInfo
            {
                CropID = Convert.ToInt32(row["CropID"]),
                CropName = Convert.ToString(row["CropName"]),
                ScientificName = row["ScientificName"] == DBNull.Value
                    ? "" : Convert.ToString(row["ScientificName"]),
                CropCategory = Convert.ToString(row["CropCategory"]),
                GrowingPeriodDays = Convert.ToInt32(row["GrowingPeriodDays"]),
                Description = row["Description"] == DBNull.Value
                    ? "" : Convert.ToString(row["Description"])
            };
        }

        // ADD CROP
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string AddCrop(
            string cropName,
            string scientificName,
            string category,
            int growingPeriod,
            string description)
        {
            if (!IsAdmin())
                return "Unauthorized";

            if (string.IsNullOrWhiteSpace(cropName) ||
                string.IsNullOrWhiteSpace(category) ||
                growingPeriod <= 0)
                return "Invalid crop information.";

            bool result = cropManager.AddCrop(
                cropName, scientificName, category,
                growingPeriod, description);

            return result ? "Crop added successfully." : "Crop could not be added.";
        }

        // UPDATE CROP
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string UpdateCrop(
            int cropID,
            string cropName,
            string scientificName,
            string category,
            int growingPeriod,
            string description)
        {
            if (!IsAdmin())
                return "Unauthorized";

            if (cropID <= 0 ||
                string.IsNullOrWhiteSpace(cropName) ||
                string.IsNullOrWhiteSpace(category) ||
                growingPeriod <= 0)
                return "Invalid crop information.";

            bool result = cropManager.UpdateCrop(
                cropID, cropName, scientificName,
                category, growingPeriod, description);

            return result ? "Crop updated successfully." : "Crop could not be updated.";
        }

        // DELETE CROP
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string DeleteCrop(int cropID)
        {
            if (!IsAdmin())
                return "Unauthorized";

            if (cropID <= 0)
                return "Invalid crop ID.";

            try
            {
                bool result = cropManager.DeleteCrop(cropID);

                return result
                    ? "Crop deleted successfully."
                    : "Crop not found.";
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    return "This crop is linked to other records and cannot be deleted.";

                throw;
            }
        }

        // GET CROP SUMMARY
        [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public object GetCropSummary()
        {
            if (!IsAdmin())
                throw new Exception("Administrator access required.");

            return new
            {
                TotalCrops = cropManager.GetTotalCrops(),
                TotalCategories = cropManager.GetTotalCategories(),
                AverageGrowingDays = cropManager.GetAverageGrowingDays()
            };
        }
    }

    }




    

