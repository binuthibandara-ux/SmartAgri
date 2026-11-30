<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="SmartAgri1.Users" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Users Management - SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="css/Users.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">

    <div class="sidebar">
        <div class="brand">
            <img src="Images/agrilogo.png" alt="SmartAgri" />
            <span>SmartAgri</span>
        </div>

        <div class="menu-label">MAIN MENU</div>
        <a href="AdminDashboard.aspx"><i class="bi bi-grid"></i> Dashboard</a>
        <a href="Users.aspx" class="active"><i class="bi bi-people"></i> Users</a>
        <a href="Farmers.aspx"><i class="bi bi-person"></i> Farmers</a>
        <a href="Crops.aspx"><i class="bi bi-flower1"></i> Crops</a>
        <a href="AIActivity.aspx"><i class="bi bi-cpu"></i> AI Activity</a>
        <a href="Reports.aspx"><i class="bi bi-file-earmark-bar-graph"></i> Reports</a>
        <a href="Notifications.aspx"><i class="bi bi-bell"></i> Notifications</a>

        <div class="sidebar-bottom">
            <a href="Login.aspx"><i class="bi bi-box-arrow-right"></i> Logout</a>
        </div>
    </div>

    <main class="main-content">
        <div class="topbar">
            <div>
                <h4>Users Management</h4>
                <p>Manage farmer and agricultural officer accounts</p>
            </div>
            <div class="admin-label">
                <i class="bi bi-shield-check"></i> Administrator
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="alert-message" />

        <div class="summary-grid">
            <div class="summary-card">
                <div class="summary-icon"><i class="bi bi-people"></i></div>
                <div>
                    <span>Total Users</span>
                    <h3><asp:Label ID="lblTotalUsers" runat="server" Text="0" /></h3>
                </div>
            </div>

            <div class="summary-card">
                <div class="summary-icon"><i class="bi bi-person-badge"></i></div>
                <div>
                    <span>Farmers</span>
                    <h3><asp:Label ID="lblFarmers" runat="server" Text="0" /></h3>
                </div>
            </div>

            <div class="summary-card">
                <div class="summary-icon"><i class="bi bi-person-workspace"></i></div>
                <div>
                    <span>Agricultural Officers</span>
                    <h3><asp:Label ID="lblOfficers" runat="server" Text="0" /></h3>
                </div>
            </div>

            <div class="summary-card">
                <div class="summary-icon"><i class="bi bi-check-circle"></i></div>
                <div>
                    <span>Active Accounts</span>
                    <h3><asp:Label ID="lblActive" runat="server" Text="0" /></h3>
                </div>
            </div>
        </div>

        <div class="content-card">
            <div class="section-heading">
                <div>
                    <h5>All Users</h5>
                    <p>Search, filter and manage registered accounts</p>
                </div>
                <button type="button" class="btn-add"
                    data-bs-toggle="modal" data-bs-target="#officerModal">
                    <i class="bi bi-plus-lg"></i> Add Agricultural Officer
                </button>
            </div>

            <div class="filter-row">
                <asp:TextBox ID="txtSearch" runat="server"
                    CssClass="form-control search-box"
                    placeholder="Search name, email or username..."
                    AutoPostBack="true"
                    OnTextChanged="Filter_Changed" />

                <asp:DropDownList ID="ddlRole" runat="server"
                    CssClass="form-select filter-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All Roles" Value="All" />
                    <asp:ListItem Text="Farmer" Value="Farmer" />
                    <asp:ListItem Text="Agricultural Officer" Value="AgriculturalOfficer" />
                </asp:DropDownList>

                <asp:DropDownList ID="ddlStatus" runat="server"
                    CssClass="form-select filter-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All Statuses" Value="All" />
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                </asp:DropDownList>

                <asp:Button ID="btnClear" runat="server" Text="Clear"
                    CssClass="btn-clear" OnClick="btnClear_Click" />
            </div>

            <div class="table-responsive">
                <asp:GridView ID="gvUsers" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table users-table"
                    GridLines="None"
                    DataKeyNames="UserID"
                    EmptyDataText="No users found."
                    OnRowCommand="gvUsers_RowCommand">

                    <Columns>
                        <asp:BoundField DataField="UserID" HeaderText="ID" />

                        <asp:BoundField DataField="FullName" HeaderText="Name" />

                        <asp:BoundField DataField="Username" HeaderText="Username" />

                        <asp:BoundField DataField="Email" HeaderText="Email" />

                        <asp:TemplateField HeaderText="Role">
                            <ItemTemplate>
                                <span class='<%# Convert.ToString(Eval("Role")) == "Farmer" ? "role-badge farmer" : "role-badge officer" %>'>
                                    <%# Convert.ToString(Eval("Role")) == "AgriculturalOfficer" ? "Agricultural Officer" : Eval("Role") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="District" HeaderText="District" />

                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "status-badge active" : "status-badge inactive" %>'>
                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnToggleStatus" runat="server"
                                    CommandName="ToggleStatus"
                                    CommandArgument='<%# Eval("UserID") + "|" + Eval("IsActive") %>'
                                    CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "action-btn deactivate" : "action-btn activate" %>'
                                    OnClientClick="return confirm('Are you sure you want to change this account status?');">
                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </main>

    <!-- Register Agricultural Officer Modal -->
    <div class="modal fade" id="officerModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <div>
                        <h5 class="modal-title">Register Agricultural Officer</h5>
                        <small>Create a login account and officer profile</small>
                    </div>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label>First Name *</label>
                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label>Last Name *</label>
                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label>Username *</label>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label>Email *</label>
                            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
    <label>Password *</label>

    <div class="input-group">
        <asp:TextBox ID="txtPassword" runat="server"
            TextMode="Password"
            CssClass="form-control"
            placeholder="Enter password" />

        <button type="button"
            class="btn btn-outline-secondary"
            onclick="toggleOfficerPassword()"
            title="Show or hide password">

            <i class="bi bi-eye" id="passwordEyeIcon"></i>

        </button>
    </div>
</div>
                        <div class="col-md-6">
                            <label>Employee Number *</label>
                            <asp:TextBox ID="txtEmployeeNumber" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label>Phone</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label>Office Name</label>
                            <asp:TextBox ID="txtOfficeName" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label>District</label>
                            <asp:TextBox ID="txtDistrict" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <label>Designation</label>
                            <asp:TextBox ID="txtDesignation" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn-cancel" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnRegisterOfficer" runat="server"
                        Text="Register Officer"
                        CssClass="btn-add"
                        OnClick="btnRegisterOfficer_Click" />
                </div>
            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</form>
<script>
function toggleOfficerPassword() {

    var passwordField = document.getElementById('<%= txtPassword.ClientID %>');
        var eyeIcon = document.getElementById('passwordEyeIcon');

        if (passwordField.type === "password") {
            passwordField.type = "text";
            eyeIcon.classList.remove("bi-eye");
            eyeIcon.classList.add("bi-eye-slash");
        }
        else {
            passwordField.type = "password";
            eyeIcon.classList.remove("bi-eye-slash");
            eyeIcon.classList.add("bi-eye");
        }
    }
</script>
</body>
</html>
