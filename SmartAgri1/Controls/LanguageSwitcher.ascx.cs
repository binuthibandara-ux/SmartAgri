using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;

namespace SmartAgri1.Controls
{
    public partial class LanguageSwitcher : UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string language = Session["Language"] as string ?? "en";

                if (ddlLanguage.Items.FindByValue(language) != null)
                {
                    ddlLanguage.SelectedValue = language;
                }
            }
        }
        

      

        protected void ddlLanguage_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            Session["Language"] = ddlLanguage.SelectedValue;

            Response.Redirect(Request.RawUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}