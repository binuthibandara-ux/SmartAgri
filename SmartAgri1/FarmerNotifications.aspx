
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="FarmerNotifications.aspx.cs"
    Inherits="SmartAgri1.FarmerNotifications" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Farmer Notifications - SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <link href="css/FarmerNotifications.css" rel="stylesheet" />
</head>

<body>
<form id="form1" runat="server">

    <div class="notification-page">

        <!-- Header -->
        <div class="page-header">
            <div>
                <a href="FarmerDashboard.aspx" class="back-link">
                    <i class="bi bi-arrow-left"></i> Back to Dashboard
                </a>

                <h2 class="page-title mt-3">
                    <i class="bi bi-bell-fill"></i>
                    Notifications & Messages
                </h2>

                <p class="page-subtitle">
                    Communicate with agriculture officers and receive
                    important updates about your farm.
                </p>
            </div>
        </div>

        <!-- Message -->
        <asp:Label ID="lblStatus" runat="server"
            CssClass="status-message" EnableViewState="false">
        </asp:Label>

        <!-- Summary cards -->
        <div class="row g-3 summary-row">

            <div class="col-md-4">
                <div class="summary-card">
                    <div class="summary-icon green-icon">
                        <i class="bi bi-inbox-fill"></i>
                    </div>
                    <div>
                        <p>Inbox</p>
                        <h3>
                            <asp:Label ID="lblInboxCount" runat="server"
                                Text="0" />
                        </h3>
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="summary-card">
                    <div class="summary-icon blue-icon">
                        <i class="bi bi-send-fill"></i>
                    </div>
                    <div>
                        <p>Reports Sent</p>
                        <h3>
                            <asp:Label ID="lblSentCount" runat="server"
                                Text="0" />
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
                        <p>Unread Messages</p>
                        <h3>
                            <asp:Label ID="lblUnreadCount" runat="server"
                                Text="0" />
                        </h3>
                    </div>
                </div>
            </div>

        </div>

        <!-- Navigation tabs -->
        <div class="notification-card mt-4">

            <ul class="nav nav-tabs notification-tabs" role="tablist">

                <li class="nav-item" role="presentation">
                    <button class="nav-link active"
                        type="button"
                        data-bs-toggle="tab"
                        data-bs-target="#sendReport">
                        <i class="bi bi-pencil-square"></i>
                        Send Report
                    </button>
                </li>

                <li class="nav-item" role="presentation">
                    <button class="nav-link"
                        type="button"
                        data-bs-toggle="tab"
                        data-bs-target="#inbox">
                        <i class="bi bi-inbox"></i>
                        Inbox
                    </button>
                </li>

                <li class="nav-item" role="presentation">
                    <button class="nav-link"
                        type="button"
                        data-bs-toggle="tab"
                        data-bs-target="#sentMessages">
                        <i class="bi bi-send"></i>
                        Sent Messages
                    </button>
                </li>

            </ul>

            <div class="tab-content">

                <!-- SEND REPORT -->
                <div class="tab-pane fade show active"
                    id="sendReport">

                    <div class="section-heading">
                        <h4>
                            <i class="bi bi-chat-square-text"></i>
                            Report a Farm Problem
                        </h4>
                        <p>
                            Send your issue directly to an Admin or
                            Agriculture Officer.
                        </p>
                    </div>

                    <div class="report-form">

                        <div class="row g-3">

                 <div class="col-md-6">
    <label class="form-label">
        Assigned Agricultural Officer
    </label>

    <asp:Label ID="lblAssignedOfficer"
        runat="server"
        CssClass="form-control d-block">
    </asp:Label>

    <small class="text-muted">
        Your report will automatically be sent to the
        Agricultural Officer assigned to your district.
    </small>
</div>

                            <div class="col-md-6">
                                <label class="form-label">
                                    Problem Category
                                    <span class="required">*</span>
                                </label>

                                <asp:DropDownList ID="ddlCategory"
                                    runat="server"
                                    CssClass="form-select">

                                    <asp:ListItem Value="">
                                        Select Problem Category
                                    </asp:ListItem>

                                    <asp:ListItem Value="Crop Disease">
                                        Crop Disease
                                    </asp:ListItem>

                                    <asp:ListItem Value="Pest Attack">
                                        Pest Attack
                                    </asp:ListItem>

                                    <asp:ListItem Value="Irrigation Problem">
                                        Irrigation Problem
                                    </asp:ListItem>

                                    <asp:ListItem Value="Soil Problem">
                                        Soil Problem
                                    </asp:ListItem>

                                    <asp:ListItem Value="Fertilizer Advice">
                                        Fertilizer Advice
                                    </asp:ListItem>

                                    <asp:ListItem Value="Weather Damage">
                                        Weather Damage
                                    </asp:ListItem>

                                    <asp:ListItem Value="Other">
                                        Other
                                    </asp:ListItem>

                                </asp:DropDownList>
                            </div>

                            <div class="col-12">
                                <label class="form-label">
                                    Subject <span class="required">*</span>
                                </label>

                                <asp:TextBox ID="txtSubject"
                                    runat="server"
                                    CssClass="form-control"
                                    MaxLength="150"
                                    placeholder="Enter the subject of your problem">
                                </asp:TextBox>
                            </div>

                            <div class="col-12">
                                <label class="form-label">
                                    Describe Your Problem
                                    <span class="required">*</span>
                                </label>

                                <asp:TextBox ID="txtMessage"
                                    runat="server"
                                    CssClass="form-control message-textarea"
                                    TextMode="MultiLine"
                                    MaxLength="500"
                                    Rows="6"
                                    placeholder="Describe the disease, symptoms or farm problem in detail...">
                                </asp:TextBox>

                                <small class="text-muted">
                                    Maximum 500 characters.
                                </small>
                            </div>

                        </div>

                        <div class="form-actions">
                            <asp:Button ID="btnSendReport"
                                runat="server"
                                Text="Send Report"
                                CssClass="btn btn-send"
                                OnClick="btnSendReport_Click" />
                        </div>

                    </div>
                </div>

                <!-- INBOX -->
                <div class="tab-pane fade" id="inbox">

                    <div class="section-heading">
                        <h4>
                            <i class="bi bi-inbox-fill"></i>
                            Received Messages
                        </h4>
                        <p>
                            Replies from officers and announcements
                            from the administration.
                        </p>
                    </div>

                    <asp:Repeater ID="rptInbox" runat="server"
                        OnItemCommand="rptInbox_ItemCommand">

                        <ItemTemplate>

                            <div class="message-item">

                                <div class="message-top">
                                    <div>
                                        <span class="message-type">
                                            <%#: Eval("NotificationType") %>
                                        </span>

                                        <h5>
                                            <%#: Eval("Title") %>
                                        </h5>
                                    </div>

                                    <span class='<%# Convert.ToBoolean(Eval("IsRead")) ? "read-status" : "unread-status" %>'>
                                        <%# Convert.ToBoolean(Eval("IsRead")) ? "Read" : "New" %>
                                    </span>
                                </div>

                                <p class="message-content">
                                    <%#: Eval("Message") %>
                                </p>

                                <div class="message-footer">
                                    <span>
                                        <i class="bi bi-person-circle"></i>
                                        <%#: Eval("SenderUsername") ?? "SmartAgri Administration" %>
                                        <%#: Eval("SenderRole") %>
                                    </span>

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
                                    <i class="bi bi-check2-circle"></i>
                                    Mark as Read
                                </asp:LinkButton>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                    <asp:Panel ID="pnlEmptyInbox" runat="server"
                        Visible="false" CssClass="empty-state">

                        <i class="bi bi-envelope-open"></i>
                        <h5>No messages yet</h5>
                        <p>You will see replies and announcements here.</p>

                    </asp:Panel>

                </div>

                <!-- SENT MESSAGES -->
                <div class="tab-pane fade" id="sentMessages">

                    <div class="section-heading">
                        <h4>
                            <i class="bi bi-send-fill"></i>
                            Your Sent Reports
                        </h4>
                        <p>
                            View the reports you have sent to
                            Admins and Agriculture Officers.
                        </p>
                    </div>

                    <asp:Repeater ID="rptSent" runat="server">

                        <ItemTemplate>

                            <div class="message-item">

                                <div class="message-top">
                                    <div>
                                        <span class="message-type report-type">
                                            Farm Report
                                        </span>

                                        <h5><%#: Eval("Title") %></h5>
                                    </div>
                                </div>

                                <p class="message-content">
                                    <%#: Eval("Message") %>
                                </p>

                                <div class="message-footer">
                                    <span>
                                        <i class="bi bi-person-circle"></i>
                                        <%#: Eval("ReceiverUsername") %>
                                        (<%#: Eval("ReceiverRole") %>)
                                    </span>

                                    <span>
                                        <i class="bi bi-calendar3"></i>
                                        <%# Eval("CreatedAt", "{0:dd MMM yyyy, hh:mm tt}") %>
                                    </span>
                                </div>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                    <asp:Panel ID="pnlEmptySent" runat="server"
                        Visible="false" CssClass="empty-state">

                        <i class="bi bi-send"></i>
                        <h5>No reports sent yet</h5>
                        <p>Your submitted farm reports will appear here.</p>

                    </asp:Panel>

                </div>

            </div>
        </div>

    </div>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js">
    </script>

</form>
</body>
</html>
