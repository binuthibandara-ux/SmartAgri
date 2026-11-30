using Business;
using Managers;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SmartAgri1
{
    public partial class Users : Page
    {
        private readonly AdminUserManager manager = new AdminUserManager();
        private readonly UserManager userManager = new UserManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            try
            {
                gvUsers.DataSource = manager.GetUsers(
                    txtSearch.Text.Trim(),
                    ddlRole.SelectedValue,
                    ddlStatus.SelectedValue
                );

                gvUsers.DataBind();

                var counts = manager.GetUserCounts();

                lblTotalUsers.Text = counts.TotalUsers.ToString();
                lblFarmers.Text = counts.Farmers.ToString();
                lblOfficers.Text = counts.Officers.ToString();
                lblActive.Text = counts.ActiveUsers.ToString();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load users: " + ex.Message, false);
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            LoadUsers();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlRole.SelectedValue = "All";
            ddlStatus.SelectedValue = "All";
            LoadUsers();
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleStatus")
                return;

            try
            {
                string[] values = e.CommandArgument.ToString().Split('|');

                int userID = Convert.ToInt32(values[0]);
                bool currentStatus = Convert.ToBoolean(values[1]);

                bool newStatus = !currentStatus;

                manager.UpdateUserStatus(userID, newStatus);

                ShowMessage(
                    newStatus ? "Account activated successfully." :
                                "Account deactivated successfully.",
                    true
                );

                LoadUsers();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to update account: " + ex.Message, false);
            }
        }


        protected void btnRegisterOfficer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtEmployeeNumber.Text))
            {
                ShowMessage("Please complete all required fields.", false);
                return;
            }

            if (txtPassword.Text.Length < 8)
            {
                ShowMessage("Password must contain at least 8 characters.", false);
                return;
            }

            try
            {
                // Get officer details before clearing the form
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string officerName = firstName + " " + lastName;

                string username = txtUsername.Text.Trim();
                string email = txtEmail.Text.Trim();
                string employeeNumber = txtEmployeeNumber.Text.Trim();

                string phone = txtPhone.Text.Trim();
                string officeName = txtOfficeName.Text.Trim();
                string district = txtDistrict.Text.Trim();
                string designation = txtDesignation.Text.Trim();

                // Check whether email already exists
                if (userManager.EmailExists(email))
                {
                    ShowMessage(
                        "This email address is already registered.", false);
                    return;
                }

                // Register officer in database
                bool success = userManager.RegisterAgriculturalOfficer(
                    username,
                    email,
                    txtPassword.Text,
                    employeeNumber,
                    firstName,
                    lastName,
                    phone,
                    officeName,
                    district,
                    designation
                );

                if (success)
                {
                    // Send registration email
                    EmailService emailService = new EmailService();

                    string emailError;

                    bool emailSent =
    emailService.SendOfficerRegistrationEmail(
        officerName,
        employeeNumber,
        username,
        email,
        txtPassword.Text,
        officeName,
        district,
        designation,
        out emailError
    );

                    // Clear form and refresh user list
                    ClearOfficerForm();
                    LoadUsers();

                    if (emailSent)
                    {
                        ShowMessage(
                            "Agricultural Officer registered successfully. " +
                            "Registration email sent to " + email + ".",
                            true
                        );
                    }
                    else
                    {
                        ShowMessage(
                            "Officer registered successfully, but the email " +
                            "could not be sent. Email error: " + emailError,
                            false
                        );
                    }
                }
                else
                {
                    ShowMessage(
                        "Officer registration was unsuccessful.", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Registration failed: " + ex.Message, false);
            }
        }


        private void ClearOfficerForm()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtUsername.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtEmployeeNumber.Text = "";
            txtPhone.Text = "";
            txtOfficeName.Text = "";
            txtDistrict.Text = "";
            txtDesignation.Text = "";
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "alert-message success"
                : "alert-message error";
        }
    }
}