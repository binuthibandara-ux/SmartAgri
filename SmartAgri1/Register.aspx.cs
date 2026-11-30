using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SmartAgri1
{
    public partial class Register : System.Web.UI.Page
    {
        SmartAgri servvice = new SmartAgri();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid) 
            {
               string fullName = txtFullName.Text.Trim();
               string email = txtEmail.Text.Trim();
               string phone = txtPhone.Text.Trim();
               string nic = txtNIC.Text.Trim();
                string password = txtPassword.Text.Trim();
                string confirmPassword = txtConfirmPassword.Text;
               string district = ddlDistrict.Text.Trim();

                string result = servvice.RegisterFarmer(
                fullName, email, phone,nic, password, confirmPassword, district
                );

                if (result == "Farmer registered successfully.")
                {

                    Response.Redirect("Login.aspx");

                }
                else {
                    lblMessage.Text = result;
                }

            }
        }
    }
}