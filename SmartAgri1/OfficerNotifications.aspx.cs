
using System;
using System.Data;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;
using Managers;

namespace SmartAgri1
{
    public partial class OfficerNotifications : Page
    {
        private readonly NotificationManager notificationManager =
            new NotificationManager();

        private int CurrentUserID
        {
            get
            {
                return Convert.ToInt32(Session["UserID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Only Agricultural Officers can access this page.
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "AgriculturalOfficer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadReports();
            }
        }

        // -----------------------------------------
        // LOAD FARMER REPORTS
        // -----------------------------------------

        private void LoadReports()
        {
            try
            {
                DataTable reports =
                    notificationManager.GetFarmerReports(CurrentUserID);

                rptReports.DataSource = reports;
                rptReports.DataBind();

                pnlEmptyReports.Visible =
                    reports == null || reports.Rows.Count == 0;

                int total = reports == null ? 0 : reports.Rows.Count;

                int unread = 0;
                int read = 0;

                if (reports != null)
                {
                    foreach (DataRow row in reports.Rows)
                    {
                        if (Convert.ToBoolean(row["IsRead"]))
                        {
                            read++;
                        }
                        else
                        {
                            unread++;
                        }
                    }
                }

                lblTotalReports.Text = total.ToString();
                lblUnreadReports.Text = unread.ToString();
                lblReadReports.Text = read.ToString();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Report loading error: " + ex);

                ShowStatus(
                    "Could not load farmer reports.",
                    false);
            }
        }

        // -----------------------------------------
        // MARK REPORT AS READ / SEND REPLY
        // -----------------------------------------

        protected void rptReports_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int notificationID;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out notificationID))
            {
                ShowStatus("Invalid report ID.", false);
                return;
            }

            try
            {
                // MARK AS READ
                if (e.CommandName == "MarkRead")
                {
                    bool result =
                        notificationManager.MarkMessageAsRead(
                            notificationID,
                            CurrentUserID);

                    if (result)
                    {
                        LoadReports();

                        ShowStatus(
                            "Report marked as read.",
                            true);
                    }
                    else
                    {
                        ShowStatus(
                            "Could not update the report.",
                            false);
                    }
                }

                // SEND REPLY
                else if (e.CommandName == "SendReply")
                {
                    TextBox txtReply =
                        e.Item.FindControl("txtReply") as TextBox;

                    if (txtReply == null ||
                        string.IsNullOrWhiteSpace(txtReply.Text))
                    {
                        ShowStatus(
                            "Please enter your reply.",
                            false);
                        return;
                    }

                    string replyMessage = txtReply.Text.Trim();

                    if (replyMessage.Length > 500)
                    {
                        ShowStatus(
                            "Reply cannot exceed 500 characters.",
                            false);
                        return;
                    }

                    bool result =
                        notificationManager.SendReply(
                            notificationID,
                            CurrentUserID,
                            replyMessage);

                    if (result)
                    {
                        LoadReports();

                        ShowStatus(
                            "Your reply was successfully sent to the farmer.",
                            true);
                    }
                    else
                    {
                        ShowStatus(
                            "Could not send your reply.",
                            false);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Report action error: " + ex);

                ShowStatus(
                    "An error occurred. Please try again.",
                    false);
            }
        }

        // -----------------------------------------
        // DISPLAY STATUS MESSAGE
        // -----------------------------------------

        private void ShowStatus(string message, bool success)
        {
            lblStatus.Text = Server.HtmlEncode(message);

            lblStatus.ForeColor = success
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;
        }
    }
}
