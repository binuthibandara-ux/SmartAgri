using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Managers;

namespace SmartAgri1
{
    public partial class Notifications : Page
    {
        private readonly NotificationManager notificationManager =
            new NotificationManager();

        private int CurrentAdminID
        {
            get
            {
                return Convert.ToInt32(Session["UserID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check admin login
            if (Session["UserID"] == null ||
                Convert.ToString(Session["Role"]) != "Admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadNotifications();
                LoadSummary();
                LoadAnnouncementRecipients();
            }
        }

        // Load notifications from database
        private void LoadNotifications()
        {
            DataTable dt =
                notificationManager.GetNotifications(CurrentAdminID);

            rptNotifications.DataSource = dt;
            rptNotifications.DataBind();

            emptyNotifications.Style["display"] =
                dt.Rows.Count == 0 ? "block" : "none";
        }

        // Load summary cards
        private void LoadSummary()
        {
            DataTable dt =
                notificationManager.GetNotificationSummary(CurrentAdminID);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                lblTotalNotifications.Text =
                    Convert.ToString(row["TotalNotifications"]);

                lblUnreadNotifications.Text =
                    Convert.ToString(row["UnreadNotifications"]);

                lblAnnouncementsSent.Text =
                    Convert.ToString(row["AnnouncementsSent"]);
            }
        }

        // Send announcement
        protected void btnSendAnnouncement_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string message = txtMessage.Text.Trim();
            string selectedRecipient = ddlRecipient.SelectedValue;

            if (string.IsNullOrWhiteSpace(selectedRecipient))
            {
                ShowMessage("Please select a recipient.");
                return;
            }

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(message))
            {
                ShowMessage("Please enter the announcement title and message.");
                return;
            }

            if (title.Length > 150)
            {
                ShowMessage("The title cannot exceed 150 characters.");
                return;
            }

            string recipientType;
            int recipientID = 0;

            if (selectedRecipient == "ALL_FARMERS")
            {
                recipientType = "ALL_FARMERS";
            }
            else if (selectedRecipient == "ALL_OFFICERS")
            {
                recipientType = "ALL_OFFICERS";
            }
            else if (selectedRecipient.StartsWith("USER_"))
            {
                recipientType = "INDIVIDUAL";

                if (!int.TryParse(selectedRecipient.Substring(5), out recipientID))
                {
                    ShowMessage("Invalid recipient.");
                    return;
                }
            }
            else
            {
                ShowMessage("Invalid recipient selection.");
                return;
            }

            try
            {
                int inserted = notificationManager.SendAnnouncement(
                    title,
                    message,
                    CurrentAdminID,
                    recipientType,
                    recipientID
                );

                if (inserted > 0)
                {
                    txtTitle.Text = "";
                    txtMessage.Text = "";
                    ddlRecipient.SelectedIndex = 0;

                    LoadNotifications();
                    LoadSummary();

                    ShowMessage(
                        "Announcement sent successfully to " +
                        inserted + " recipient(s)!"
                    );
                }
                else
                {
                    ShowMessage(
                        "No notifications were sent. Check the selected recipients and Admin account."
                    );
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error sending announcement: " + ex.Message);
            }
        }

        // Mark individual notification as read
        protected void rptNotifications_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "MarkRead")
            {
                int notificationID;

                if (int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out notificationID))
                {
                    bool success =
                        notificationManager.MarkAsRead(
                            notificationID,
                            CurrentAdminID
                        );

                    if (success)
                    {
                        LoadNotifications();
                        LoadSummary();

                        ShowMessage(
                            "Notification marked as read.");
                    }
                }
            }
        }

        // Mark all notifications as read
        protected void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            int updated =
                notificationManager.MarkAllAsRead(CurrentAdminID);

            LoadNotifications();
            LoadSummary();

            ShowMessage(
                updated + " notification(s) marked as read.");
        }

        // Logout
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx");
        }

        // Display messages
        private void ShowMessage(string message)
        {
            lblMessage.Text = HttpUtility.HtmlEncode(message);
            lblMessage.Visible = true;
        }



        // Load recipients into the dropdown list
        private void LoadAnnouncementRecipients()
        {
            DataTable dt = notificationManager.GetAnnouncementRecipients();

            ddlRecipient.Items.Clear();

            ddlRecipient.Items.Add(
                new ListItem("Select Recipient", "")
            );

            ddlRecipient.Items.Add(
                new ListItem("All Active Farmers", "ALL_FARMERS")
            );

            ddlRecipient.Items.Add(
                new ListItem("All Agricultural Officers", "ALL_OFFICERS")
            );

            foreach (DataRow row in dt.Rows)
            {
                string userID = Convert.ToString(row["UserID"]);
                string username = Convert.ToString(row["Username"]);
                string role = Convert.ToString(row["Role"]);

                string displayName = username + " (" + role + ")";

                ddlRecipient.Items.Add(
                    new ListItem(displayName, "USER_" + userID)
                );
            }
        }
    }
}