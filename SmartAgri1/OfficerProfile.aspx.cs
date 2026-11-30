
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI;
using Managers;

namespace SmartAgri1
{
    public partial class OfficerProfile : Page
    {
        private readonly OfficerProfileManager profileManager =
            new OfficerProfileManager();

        private int CurrentUserID
        {
            get
            {
                return Convert.ToInt32(Session["UserID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check whether the user is logged in as an officer
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "AgriculturalOfficer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        // Load profile information from the database
        private void LoadProfile()
        {
            try
            {
                DataTable profile =
                    profileManager.GetProfile(CurrentUserID);

                if (profile == null || profile.Rows.Count == 0)
                {
                    ShowMessage(
                        "Officer profile could not be found.",
                        "danger");

                    btnSave.Enabled = false;
                    return;
                }

                DataRow row = profile.Rows[0];

                string firstName = GetValue(row, "FirstName");
                string lastName = GetValue(row, "LastName");

                // Profile heading
                lblFullName.Text =
                    (firstName + " " + lastName).Trim();

                lblDesignation.Text =
                    GetValue(row, "Designation");

                lblOfficeName.Text =
                    GetValue(row, "OfficeName");

                lblInitial.Text =
                    string.IsNullOrWhiteSpace(firstName)
                    ? "O"
                    : firstName.Substring(0, 1).ToUpper();

                // Personal information
                txtFirstName.Text = firstName;
                txtLastName.Text = lastName;
                txtPhone.Text = GetValue(row, "Phone");
                txtEmail.Text = GetValue(row, "Email");

                // Professional information
                txtEmployeeNumber.Text =
                    GetValue(row, "EmployeeNumber");

                txtOfficeName.Text =
                    GetValue(row, "OfficeName");

                txtDistrict.Text =
                    GetValue(row, "District");

                txtDesignation.Text =
                    GetValue(row, "Designation");

                // Account information
                txtUsername.Text =
                    GetValue(row, "Username");

                txtRole.Text =
                    GetValue(row, "Role");

                if (row["AccountCreatedAt"] != DBNull.Value)
                {
                    DateTime createdAt =
                        Convert.ToDateTime(row["AccountCreatedAt"]);

                    txtCreatedAt.Text =
                        createdAt.ToString("dd MMMM yyyy");
                }
                else
                {
                    txtCreatedAt.Text = "Not available";
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to load profile: " + ex.Message,
                    "danger");
            }
        }

        // Save permitted profile changes
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // Validate email
            if (string.IsNullOrWhiteSpace(email))
            {
                ShowMessage(
                    "Please enter your email address.",
                    "danger");
                return;
            }

            if (email.Length > 100 ||
                !Regex.IsMatch(
                    email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowMessage(
                    "Please enter a valid email address.",
                    "danger");
                return;
            }

            // Validate phone
            if (string.IsNullOrWhiteSpace(phone))
            {
                ShowMessage(
                    "Please enter your phone number.",
                    "danger");
                return;
            }

            if (phone.Length > 20)
            {
                ShowMessage(
                    "Phone number cannot exceed 20 characters.",
                    "danger");
                return;
            }

            try
            {
                // Check for duplicate email
                bool emailExists =
                    profileManager.IsEmailAlreadyUsed(
                        email,
                        CurrentUserID);

                if (emailExists)
                {
                    ShowMessage(
                        "This email address is already registered to another account.",
                        "danger");
                    return;
                }

                // Update profile
                profileManager.UpdateProfile(
                    CurrentUserID,
                    email,
                    phone);

                // Reload updated profile
                LoadProfile();

                ShowMessage(
                    "Your profile has been updated successfully.",
                    "success");
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to update profile: " + ex.Message,
                    "danger");
            }
        }

        // Safely read database values
        private string GetValue(DataRow row, string columnName)
        {
            if (row[columnName] == DBNull.Value)
            {
                return "";
            }

            return Convert.ToString(row[columnName]);
        }

        // Display messages
        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;

            lblMessage.CssClass =
                "alert alert-" + type +
                " message-area d-block";
        }

        // Logout
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx");
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ShowMessage("Please fill in all password fields.", "danger");
                return;
            }

            if (newPassword.Length < 8 || newPassword.Length > 100)
            {
                ShowMessage(
                    "New password must contain between 8 and 100 characters.",
                    "danger");
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowMessage(
                    "New password and confirmation do not match.",
                    "danger");
                return;
            }

            if (currentPassword == newPassword)
            {
                ShowMessage(
                    "Your new password must be different from your current password.",
                    "danger");
                return;
            }

            try
            {
                bool result = profileManager.ChangePassword(
                    CurrentUserID,
                    currentPassword,
                    newPassword);

                if (result)
                {
                    txtCurrentPassword.Text = "";
                    txtNewPassword.Text = "";
                    txtConfirmPassword.Text = "";

                    lblMessage.Text =
                        "Password changed successfully for UserID: " + CurrentUserID;
                }
                else
                {
                    ShowMessage(
                        "Current password is incorrect or your account could not be found.",
                        "danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Unable to change password: " + ex.Message,
                    "danger");
            }
        }
    }

}
