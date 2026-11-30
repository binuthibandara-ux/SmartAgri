using System;
using System.Data;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;
using Managers;

namespace SmartAgri1
{
    public partial class FarmerNotifications : Page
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
            // Only farmers can access this page.
            if (Session["UserID"] == null ||
                Session["Role"] == null ||
                Session["Role"].ToString() != "Farmer")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {

                LoadMessages();
                LoadDistrictOfficers();

            }
        }

        // -----------------------------------------
        // LOAD INBOX, SENT MESSAGES AND COUNTS
        // -----------------------------------------

        private void LoadMessages()
        {
            try
            {
                int userID = CurrentUserID;

                DataTable inbox =
                    notificationManager.GetFarmerInbox(userID);

                DataTable sent =
                    notificationManager.GetSentReports(userID);

                // Bind inbox.
                rptInbox.DataSource = inbox;
                rptInbox.DataBind();

                pnlEmptyInbox.Visible =
                    inbox == null || inbox.Rows.Count == 0;

                // Bind sent reports.
                rptSent.DataSource = sent;
                rptSent.DataBind();

                pnlEmptySent.Visible =
                    sent == null || sent.Rows.Count == 0;

                // Update summary cards.
                lblInboxCount.Text =
                    inbox == null ? "0" : inbox.Rows.Count.ToString();

                lblSentCount.Text =
                    sent == null ? "0" : sent.Rows.Count.ToString();

                int unreadCount = 0;

                if (inbox != null)
                {
                    foreach (DataRow row in inbox.Rows)
                    {
                        if (!Convert.ToBoolean(row["IsRead"]))
                        {
                            unreadCount++;
                        }
                    }
                }

                lblUnreadCount.Text = unreadCount.ToString();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Notification loading error: " + ex);

                ShowStatus(
                    "Could not load your messages. Please try again.",
                    false);
            }
        }

        // -----------------------------------------
        // FARMER SENDS A REPORT
        // -----------------------------------------

        protected void btnSendReport_Click(
            object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(ddlCategory.SelectedValue))
            {
                ShowStatus(
                    "Please select a problem category.",
                    false);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                ShowStatus("Please enter a subject.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                ShowStatus(
                    "Please describe your farm problem.",
                    false);
                return;
            }

            string category = ddlCategory.SelectedValue.Trim();
            string subject = txtSubject.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (message.Length > 500)
            {
                ShowStatus(
                    "Your message cannot exceed 500 characters.",
                    false);
                return;
            }

            // Add the selected category to the subject.
            string finalTitle = "[" + category + "] " + subject;

            // Notifications.Title allows 150 characters.
            if (finalTitle.Length > 150)
            {
                finalTitle = finalTitle.Substring(0, 150);
            }

            try
            {
                bool result =
       notificationManager.SendFarmerReport(
           CurrentUserID,
           finalTitle,
           message
       );

                if (result)
                {
                    txtSubject.Text = "";
                    txtMessage.Text = "";
                    ddlCategory.SelectedIndex = 0;

                    LoadMessages();

                    ShowStatus(
                        "Your report was successfully sent to the Agricultural Officer(s) in your district!",
                        true);
                }
                else
                {
                    ShowStatus(
                        "No active Agricultural Officer was found in your district. Please contact the administrator.",
                        false);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Send report error: " + ex);

                ShowStatus(
                    "An error occurred while sending your report.",
                    false);
            }
        }

        // -----------------------------------------
        // MARK INBOX MESSAGE AS READ
        // -----------------------------------------

        protected void rptInbox_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "MarkRead")
            {
                int notificationID;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out notificationID))
                {
                    ShowStatus("Invalid message.", false);
                    return;
                }

                try
                {
                    bool result =
                        notificationManager.MarkMessageAsRead(
                            notificationID,
                            CurrentUserID
                        );

                    if (result)
                    {
                        LoadMessages();

                        ShowStatus(
                            "Message marked as read.",
                            true);

                        OpenInboxTab();
                    }
                    else
                    {
                        ShowStatus(
                            "Message is already read or could not be updated.",
                            false);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(
                        "Mark as read error: " + ex);

                    ShowStatus(
                        "Could not update the message status.",
                        false);
                }
            }
        }



        private void ShowStatus(string message, bool success)
        {
            lblStatus.Text = Server.HtmlEncode(message);

            lblStatus.ForeColor = success
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;
        }

        // Keep the Inbox tab open after marking a message as read.
        private void OpenInboxTab()
        {
            string script = @"
                var inboxTab =
                    document.querySelector('[data-bs-target=""#inbox""]');

                if (inboxTab && window.bootstrap) {
                    bootstrap.Tab.getOrCreateInstance(inboxTab).show();
                }";

            ClientScript.RegisterStartupScript(
                GetType(),
                "OpenInboxTab",
                script,
                true
            );
        }


        // -----------------------------------------
        // LOAD AGRICULTURAL OFFICER ASSIGNED TO FARMER
        // -----------------------------------------

        private void LoadDistrictOfficers()
        {
            try
            {
                DataTable officers =
                    notificationManager.GetDistrictOfficers(CurrentUserID);

                if (officers == null || officers.Rows.Count == 0)
                {
                    lblAssignedOfficer.Text =
                        "No Agricultural Officer assigned to your district.";

                    return;
                }

                string officerNames = "";

                foreach (DataRow row in officers.Rows)
                {
                    if (officerNames.Length > 0)
                    {
                        officerNames += ", ";
                    }

                    string firstName = Convert.ToString(row["FirstName"]);
                    string lastName = Convert.ToString(row["LastName"]);

                    officerNames += firstName + " " + lastName;
                }

                lblAssignedOfficer.Text =
                    Server.HtmlEncode(officerNames);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Officer loading error: " + ex);

                lblAssignedOfficer.Text =
                    "Could not load the assigned Agricultural Officer.";
            }
        }
    }
}