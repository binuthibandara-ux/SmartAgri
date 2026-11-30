
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="OfficerNotifications.aspx.cs"
    Inherits="SmartAgri1.OfficerNotifications" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Officer Notifications - SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <link href="css/OfficerNotifications.css" rel="stylesheet" />
</head>

<body>
<form id="form1" runat="server">

<div class="notification-page">

    <!-- HEADER -->
    <div class="page-header">
        <a href="AgriculturalOfficerDashboard.aspx" class="back-link">
            <i class="bi bi-arrow-left"></i> Back to Dashboard
        </a>

        <h2 class="page-title mt-3">
            <i class="bi bi-bell-fill"></i>
            Farmer Reports & Notifications
        </h2>

        <p class="page-subtitle">
            View farmer problems and provide agricultural advice
            to farmers in your assigned district.
        </p>
    </div>

    <asp:Label ID="lblStatus" runat="server"
        CssClass="status-message"
        EnableViewState="false">
    </asp:Label>

    <!-- SUMMARY -->
    <div class="row g-3 summary-row">

        <div class="col-md-4">
            <div class="summary-card">
                <div class="summary-icon green-icon">
                    <i class="bi bi-inbox-fill"></i>
                </div>
                <div>
                    <p>Total Reports</p>
                    <h3>
                        <asp:Label ID="lblTotalReports"
                            runat="server" Text="0" />
                    </h3>
                </div>
            </div>
        </div>

        <div class="col-md-4">
            <div class="summary-card">
                <div class="summary-icon orange-icon">
                    <i class="bi bi-envelope-exclamation-fill"></i>
                </div>
                <div>
                    <p>Unread Reports</p>
                    <h3>
                        <asp:Label ID="lblUnreadReports"
                            runat="server" Text="0" />
                    </h3>
                </div>
            </div>
        </div>

        <div class="col-md-4">
            <div class="summary-card">
                <div class="summary-icon blue-icon">
                    <i class="bi bi-chat-dots-fill"></i>
                </div>
                <div>
                    <p>Read Reports</p>
                    <h3>
                        <asp:Label ID="lblReadReports"
                            runat="server" Text="0" />
                    </h3>
                </div>
            </div>
        </div>

    </div>

    <!-- REPORT LIST -->
    <div class="notification-card mt-4">

        <div class="section-heading">
            <h4>
                <i class="bi bi-chat-left-text-fill"></i>
                Reports Received from Farmers
            </h4>

            <p>
                Review each farmer's problem and send a reply.
            </p>
        </div>

        <asp:Repeater ID="rptReports" runat="server"
            OnItemCommand="rptReports_ItemCommand">

            <ItemTemplate>

                <div class="report-item">

                    <div class="report-header">

                        <div>
                            <span class="report-category">
                                <%#: Eval("Title") %>
                            </span>

                            <h5 class="report-farmer">
                                <i class="bi bi-person-circle"></i>
                                <%#: Eval("SenderUsername") %>
                            </h5>
                        </div>

                        <span class='<%# Convert.ToBoolean(Eval("IsRead")) ? "read-status" : "unread-status" %>'>
                            <%# Convert.ToBoolean(Eval("IsRead")) ? "Read" : "New" %>
                        </span>

                    </div>

                    <div class="report-message">
                        <%#: Eval("Message") %>
                    </div>

                    <div class="report-footer">
                        <span>
                            <i class="bi bi-calendar3"></i>
                            <%# Eval("CreatedAt", "{0:dd MMM yyyy, hh:mm tt}") %>
                        </span>
                    </div>

                    <asp:LinkButton ID="btnMarkRead"
                        runat="server"
                        CssClass="mark-read-link"
                        CommandName="MarkRead"
                        CommandArgument='<%# Eval("NotificationID") %>'
                        Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>'>

                        <i class="bi bi-check-circle"></i>
                        Mark as Read

                    </asp:LinkButton>

                    <div class="reply-section">

                        <label class="form-label">
                            Reply to Farmer
                        </label>

                        <asp:TextBox ID="txtReply"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3"
                            MaxLength="500"
                            placeholder="Enter your agricultural advice or reply...">
                        </asp:TextBox>

                        <div class="reply-actions">

                            <asp:Button ID="btnReply"
                                runat="server"
                                Text="Send Reply"
                                CssClass="btn btn-reply"
                                CommandName="SendReply"
                                CommandArgument='<%# Eval("NotificationID") %>' />

                        </div>

                    </div>

                </div>

            </ItemTemplate>

        </asp:Repeater>

        <asp:Panel ID="pnlEmptyReports"
            runat="server"
            Visible="false"
            CssClass="empty-state">

            <i class="bi bi-envelope-open"></i>

            <h5>No Farmer Reports Yet</h5>

            <p>
                Reports submitted by farmers in your assigned district
                will appear here.
            </p>

        </asp:Panel>

    </div>

</div>

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js">
</script>

</form>
</body>
</html>
