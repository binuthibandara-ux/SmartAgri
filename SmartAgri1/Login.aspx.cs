using Managers;
using System;
using Business;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SmartAgri1
{
    public partial class Login : System.Web.UI.Page
    {
        SmartAgri servvice = new SmartAgri();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack &&
                 Session["UserID"] != null &&
                 Convert.ToString(Session["Role"]) == "Farmer")
            {
                Response.Redirect("FarmerDashboard.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            // Temporary admin login for testing only
            if (email == "admin@smartagri.lk" &&
     password == "Admin@123")
            {
                UserManager userManager = new UserManager();

                User admin = userManager.GetUserByEmail(email);

                // Create the database account if it does not exist
                if (admin == null)
                {
                    bool created = userManager.CreateAdminAccount(
                        "admin",
                        "admin@smartagri.lk",
                        "Admin@123"
                    );

                    if (!created)
                    {
                        ClientScript.RegisterStartupScript(
                            this.GetType(),
                            "error",
                            "alert('Could not create the Admin account.');",
                            true
                        );
                        return;
                    }
                }
                else if (admin.Role != "Admin" || !admin.IsActive)
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "error",
                        "alert('The Admin account is inactive or has an incorrect role.');",
                        true
                    );
                    return;
                }

                // Verify credentials against the database
                admin = userManager.Login(email, password);

                if (admin != null)
                {
                    Session["UserID"] = admin.UserID;
                    Session["Role"] = admin.Role;
                    Session["UserName"] = admin.UserName;
                    Session["FirstName"] = "Admin";

                    Response.Redirect("AdminDashboard.aspx");
                    return;
                }
            }
       

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter your email and password.";
                return;
            }

            try
            {
                // Call the ASMX Web Service.
                var result = servvice.Login(email, password);

                if (result == null || !result.Success)
                {
                    lblMessage.Text = result == null
                        ? "Unable to log in. Please try again."
                        : result.Message;

                    return;
                }

                // Create the session using the service response.
                Session.Clear();

                Session["UserID"] = result.UserID;
                Session["FarmerID"] = result.FarmerID;
                Session["FirstName"] = result.FirstName;
                Session["UserName"] = result.Username;
                Session["Email"] = result.Email;
                Session["Role"] = result.Role;

                if (result.Role == "Farmer")
                {
                    Response.Redirect("FarmerDashboard.aspx", false);
                }
                else if (result.Role == "Admin")
                {
                    Response.Redirect("AdminDashboard.aspx", false);
                }
                else if (result.Role == "AgriculturalOfficer")
                {
                    Response.Redirect("AgricultureOfficerDashboard.aspx", false);
                }
                else
                {
                    Session.Clear();
                    lblMessage.Text = "Unrecognized account role.";
                    return;
                }

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception)
            {
                lblMessage.Text =
                    "Unable to log in right now. Please try again.";
            }
        }
    }
}