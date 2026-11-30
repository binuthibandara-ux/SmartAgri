<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Notifications.aspx.cs"
    Inherits="SmartAgri1.Notifications" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>Notifications - SmartAgri Admin</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />

    <link href="css/FarmerDashboard.css" rel="stylesheet" />
    <link href="css/Notifications.css" rel="stylesheet" />
</head>

<body>

<form id="form1" runat="server">

<div class="dashboard-wrapper">

    <!-- SIDEBAR -->
    <aside class="sidebar" id="sidebar">

        <div class="sidebar-brand">
            <img src="Images/agrilogo.png" alt="SmartAgri Logo" />
            <span>SmartAgri</span>
        </div>

        <ul class="sidebar-menu">

            <li>
                <a href="AdminDashboard.aspx">
                    <i class="bi bi-speedometer2"></i> Dashboard
                </a>
            </li>

            <li>
                <a href="Users.aspx">
                    <i class="bi bi-people"></i> Users
                </a>
            </li>

            <li>
                <a href="Farmers.aspx">
                    <i class="bi bi-person-badge"></i> Farmers
                </a>
            </li>

            <li>
                <a href="Crops.aspx">
                    <i class="bi bi-flower1"></i> Crops
                </a>
            </li>

            <li>
                <a href="AIActivity.aspx">
                    <i class="bi bi-cpu"></i> AI Activity
                </a>
            </li>

            <li>
                <a href="AdminReports.aspx">
                    <i class="bi bi-file-earmark-bar-graph"></i> Reports
                </a>
            </li>

            <li>
                <a href="Notifications.aspx" class="active">
                    <i class="bi bi-bell"></i> Notifications
                </a>
            </li>

        </ul>

        <div class="sidebar-footer">
            <asp:LinkButton ID="btnLogout" runat="server"
                CssClass="logout-btn"
                OnClick="btnLogout_Click">
                <i class="bi bi-box-arrow-left"></i> Logout
            </asp:LinkButton>
        </div>

    </aside>


    <!-- MAIN CONTENT -->
    <main class="main-content">

        <!-- TOP BAR -->
        <div class="topbar">

            <button type="button" class="menu-toggle"
                    onclick="toggleSidebar()">
                <i class="bi bi-list"></i>
            </button>

            <div class="topbar-date">
                <i class="bi bi-calendar3"></i>
                <span id="currentDate"></span>
            </div>

            <div class="topbar-user">
                <div class="user-avatar">A</div>
                <span>
                    Admin
                    <small class="admin-tag">Admin</small>
                </span>
            </div>

        </div>


        <!-- PAGE HEADING -->
        <div class="notification-heading">

            <div>
                <p class="page-subtitle">ADMIN MANAGEMENT</p>
                <h1>Notifications</h1>
                <p>
                    Manage system notifications, important alerts
                    and announcements for farmers.
                </p>
            </div>

            <div class="heading-icon">
                <i class="bi bi-bell"></i>
            </div>

        </div>


        <!-- MESSAGE -->
        <asp:Label ID="lblMessage" runat="server"
            Visible="false" />


        <!-- SUMMARY CARDS -->
        <div class="row g-4 mb-4">

            <div class="col-md-4">
                <div class="notification-stat-card">
                    <div class="notification-stat-icon icon-green">
                        <i class="bi bi-bell"></i>
                    </div>

                    <div>
                        <h3>
                            <asp:Label ID="lblTotalNotifications"
                                runat="server" Text="0" />
                        </h3>
                        <p>Total Notifications</p>
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="notification-stat-card">
                    <div class="notification-stat-icon icon-orange">
                        <i class="bi bi-envelope"></i>
                    </div>

                    <div>
                        <h3>
                            <asp:Label ID="lblUnreadNotifications"
                                runat="server" Text="0" />
                        </h3>
                        <p>Unread Notifications</p>
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="notification-stat-card">
                    <div class="notification-stat-icon icon-blue">
                        <i class="bi bi-send"></i>
                    </div>

                    <div>
                        <h3>
                            <asp:Label ID="lblAnnouncementsSent"
                                runat="server" Text="0" />
                        </h3>
                        <p>Announcements Sent</p>
                    </div>
                </div>
            </div>

        </div>


        <!-- SEND ANNOUNCEMENT -->
        <div class="notification-panel mb-4">

            <div class="panel-heading">
                <div>
                    <h4>
                        <i class="bi bi-megaphone"></i>
                        Send Announcement
                    </h4>

                    <p>Share important information with farmers.</p>
                </div>
            </div>
            <div class="announcement-form">
    <div class="row g-3">

        <div class="col-12">
            <label for="ddlRecipient" class="form-label">
                Select Recipient
            </label>

            <asp:DropDownList ID="ddlRecipient"
                runat="server"
                CssClass="form-select">
            </asp:DropDownList>
        </div>

        <div class="col-12">
            <label for="txtTitle" class="form-label">
                Announcement Title
            </label>

            <asp:TextBox ID="txtTitle"
                runat="server"
                CssClass="form-control"
                MaxLength="150"
                placeholder="Enter announcement title" />
        </div>

        <div class="col-12">
            <label for="txtMessage" class="form-label">
                Message
            </label>

            <asp:TextBox ID="txtMessage"
                runat="server"
                CssClass="form-control"
                TextMode="MultiLine"
                Rows="4"
                placeholder="Write your announcement here..." />
        </div>

        <div class="col-12 announcement-button">
            <asp:Button ID="btnSendAnnouncement"
                runat="server"
                Text="Send Announcement"
                CssClass="send-btn"
                OnClick="btnSendAnnouncement_Click"
                OnClientClick="return confirm('Send this announcement to the selected recipient(s)?');" />
        </div>

    </div>
</div>
             

        </div>


        <!-- NOTIFICATION LIST -->
        <div class="notification-panel">

            <div class="panel-heading notification-list-heading">

                <div>
                    <h4>
                        <i class="bi bi-clock-history"></i>
                        Recent Notifications
                    </h4>

                    <p>View and manage recent system activities.</p>
                </div>

                <asp:Button ID="btnMarkAllRead"
                    runat="server"
                    Text="Mark All as Read"
                    CssClass="mark-read-btn"
                    OnClick="btnMarkAllRead_Click" />

            </div>


            <!-- SEARCH AND FILTER -->
            <div class="notification-filters">

                <div class="search-box">
                    <i class="bi bi-search"></i>

                    <input type="text"
                           id="searchNotification"
                           placeholder="Search notifications..."
                           onkeyup="filterNotifications()" />
                </div>

                <select id="filterType"
                        class="form-select filter-select"
                        onchange="filterNotifications()">

                    <option value="all">All Types</option>
                    <option value="registration">Registration</option>
                    <option value="disease">Disease</option>
                    <option value="system">System</option>
                    <option value="announcement">Announcement</option>

                </select>

                <select id="filterStatus"
                        class="form-select filter-select"
                        onchange="filterNotifications()">

                    <option value="all">All Status</option>
                    <option value="unread">Unread</option>
                    <option value="read">Read</option>

                </select>

            </div>


            <!-- REAL NOTIFICATIONS FROM DATABASE -->
            <div id="notificationList">

                <asp:Repeater ID="rptNotifications" runat="server"
                    OnItemCommand="rptNotifications_ItemCommand">

                    <ItemTemplate>

                        <div class='notification-item <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "unread" %>'
                             data-type='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("NotificationType")).ToLower()) %>'
                             data-status='<%# Convert.ToBoolean(Eval("IsRead")) ? "read" : "unread" %>'>

                            <div class="notification-icon bg-green">
                                <i class="bi bi-bell"></i>
                            </div>

                            <div class="notification-details">

                                <div class="notification-title-row">
                                    <h5>
                                        <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("Title"))) %>
                                    </h5>
                                </div>

                                <p>
                                    <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("Message"))) %>
                                </p>

                                <div class="notification-meta">

                                    <span>
                                        <i class="bi bi-tag"></i>

                                        <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("NotificationType"))) %>
                                    </span>

                                    <span>
                                        <i class="bi bi-clock"></i>

                                        <%# Eval("CreatedAt", "{0:dd MMM yyyy, hh:mm tt}") %>
                                    </span>

                                </div>

                                <asp:LinkButton ID="btnMarkRead"
                                    runat="server"
                                    CommandName="MarkRead"
                                    CommandArgument='<%# Eval("NotificationID") %>'
                                    Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>'
                                    CssClass="mark-read-link">
                                    Mark as read
                                </asp:LinkButton>

                            </div>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

            </div>


            <!-- EMPTY MESSAGE -->
            <asp:Panel ID="emptyNotifications"
                runat="server"
                CssClass="empty-notifications"
                Visible="false">

                <i class="bi bi-bell-slash"></i>
                <p>No notifications found.</p>

            </asp:Panel>

        </div>


        <p class="page-footer">
            SmartAgri Admin Panel &copy; 2026
        </p>

    </main>

</div>

</form>


<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

<script>

    function toggleSidebar() {
        document.getElementById("sidebar").classList.toggle("show");
    }

    // Display current date
    document.getElementById("currentDate").textContent =
        new Date().toLocaleDateString("en-GB", {
            day: "2-digit",
            month: "short",
            year: "numeric"
        });

    // Search and filter database notifications
    function filterNotifications() {

        const search = document.getElementById("searchNotification")
            .value.toLowerCase();

        const type = document.getElementById("filterType").value;
        const status = document.getElementById("filterStatus").value;

        const items = document.querySelectorAll(
            "#notificationList .notification-item"
        );

        let visibleCount = 0;

        items.forEach(function (item) {

            const text = item.textContent.toLowerCase();

            const itemType = item.dataset.type;
            const itemStatus = item.dataset.status;

            const matchesSearch = text.includes(search);

            const matchesType =
                type === "all" || itemType === type;

            const matchesStatus =
                status === "all" || itemStatus === status;

            const visible =
                matchesSearch && matchesType && matchesStatus;

            item.style.display = visible ? "flex" : "none";

            if (visible) {
                visibleCount++;
            }

        });

        const emptyMessage =
            document.getElementById("emptyNotifications");

        if (emptyMessage) {
            emptyMessage.style.display =
                visibleCount === 0 ? "block" : "none";
        }
    }

</script>

</body>
</html>