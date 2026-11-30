
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="OfficerProfile.aspx.cs"
    Inherits="SmartAgri1.OfficerProfile" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>My Profile | SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
          rel="stylesheet" />

    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            background: #f5f8f5;
            color: #26352a;
            font-family: "Segoe UI", Arial, sans-serif;
        }

        .dashboard-wrapper {
            display: flex;
            min-height: 100vh;
        }

        /* SIDEBAR */

        .sidebar {
            width: 265px;
            min-width: 265px;
            min-height: 100vh;
            background: #174d32;
            color: white;
            padding: 25px 18px;
            display: flex;
            flex-direction: column;
        }

        .brand {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 0 8px 25px;
            border-bottom: 1px solid rgba(255,255,255,.17);
        }

        .brand img {
            width: 48px;
            height: 48px;
            object-fit: contain;
            background: white;
            border-radius: 8px;
            padding: 3px;
        }

        .brand h5 {
            margin: 0;
            color: white;
            font-size: 21px;
            font-weight: 800;
        }

        .brand small {
            color: #d4e5d8;
            font-size: 12px;
        }

        .menu-heading {
            color: #c1d6c7;
            font-size: 11px;
            font-weight: 700;
            letter-spacing: 1.2px;
            padding: 25px 10px 12px;
        }

        .sidebar-menu {
            display: flex;
            flex-direction: column;
            gap: 7px;
        }

        .menu-link {
            display: flex;
            align-items: center;
            gap: 13px;
            padding: 13px 14px;
            border-radius: 9px;
            color: #e0ece3;
            text-decoration: none;
            font-size: 14px;
            transition: .2s;
        }

        .menu-link i {
            width: 21px;
            font-size: 18px;
            text-align: center;
        }

        .menu-link:hover {
            background: #286b46;
            color: white;
        }

        .menu-link.active {
            background: #e5f2e8;
            color: #183b21;
            font-weight: 700;
            border-left: 4px solid #a7d5b3;
        }

        .sidebar-bottom {
            margin-top: auto;
            padding-top: 25px;
        }

        .logout-link {
            display: block;
            padding: 12px;
            color: #ffe0e0;
            text-decoration: none;
            border-radius: 8px;
            font-size: 14px;
        }

        .logout-link:hover {
            background: rgba(255,255,255,.12);
            color: white;
        }

        /* MAIN CONTENT */

        .main-content {
            flex: 1;
            min-width: 0;
            padding: 30px;
        }

        .topbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
        }

        .breadcrumb-text {
            color: #7b867e;
            font-size: 12px;
            margin-bottom: 7px;
        }

        .topbar h2 {
            color: #183b21;
            font-size: 27px;
            font-weight: 750;
            margin: 0;
        }

        .officer-tag {
            background: #e5f2e8;
            color: #198754;
            padding: 7px 13px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
        }

        /* PROFILE HEADER */

        .profile-banner {
            display: flex;
            align-items: center;
            gap: 22px;
            padding: 28px;
            background: linear-gradient(120deg, #183b21, #286b46);
            border-radius: 15px;
            color: white;
            margin-bottom: 25px;
        }

        .profile-avatar {
            width: 85px;
            height: 85px;
            min-width: 85px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: rgba(255,255,255,.17);
            border: 2px solid rgba(255,255,255,.35);
            border-radius: 50%;
            font-size: 34px;
            font-weight: 700;
        }

        .profile-banner h3 {
            margin: 0 0 7px;
            font-size: 23px;
            font-weight: 750;
        }

        .profile-banner p {
            margin: 0 0 9px;
            color: #dcebe0;
            font-size: 14px;
        }

        .active-status {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            background: rgba(255,255,255,.15);
            padding: 5px 11px;
            border-radius: 20px;
            font-size: 12px;
        }

        .active-status i {
            color: #a8e8b9;
        }

        /* PROFILE CARDS */

        .profile-card {
            background: white;
            border: 1px solid #e9efe9;
            border-radius: 14px;
            padding: 25px;
            margin-bottom: 22px;
            box-shadow: 0 5px 20px rgba(0,0,0,.035);
        }

        .card-heading {
            display: flex;
            align-items: center;
            gap: 11px;
            padding-bottom: 17px;
            margin-bottom: 22px;
            border-bottom: 1px solid #edf1ed;
        }

        .heading-icon {
            width: 40px;
            height: 40px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #e8f3eb;
            color: #198754;
            border-radius: 9px;
            font-size: 19px;
        }

        .card-heading h4 {
            margin: 0;
            color: #183b21;
            font-size: 17px;
            font-weight: 750;
        }

        .card-heading p {
            margin: 4px 0 0;
            color: #89918a;
            font-size: 12px;
        }

        .form-label {
            color: #526056;
            font-size: 13px;
            font-weight: 650;
            margin-bottom: 8px;
        }

        .form-control {
            min-height: 44px;
            border: 1px solid #dfe8e0;
            border-radius: 8px;
            font-size: 14px;
            color: #344238;
        }

        .form-control:focus {
            border-color: #198754;
            box-shadow: 0 0 0 .2rem rgba(25,135,84,.12);
        }

        .form-control[readonly] {
            background: #f5f8f5;
            color: #667168;
        }

        .field-note {
            display: block;
            margin-top: 6px;
            color: #89918a;
            font-size: 11px;
        }

        .save-button {
            background: #198754;
            border: none;
            color: white;
            padding: 11px 22px;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 650;
        }

        .save-button:hover {
            background: #146c43;
            color: white;
        }

        .cancel-button {
            display: inline-block;
            background: #edf2ed;
            color: #405246;
            text-decoration: none;
            padding: 11px 22px;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
        }

        .cancel-button:hover {
            background: #e1eae2;
            color: #183b21;
        }

        .message-area {
            display: block;
            margin-bottom: 18px;
            font-size: 13px;
        }

        .security-note {
            display: flex;
            align-items: flex-start;
            gap: 12px;
            padding: 16px;
            background: #f0f7f1;
            border: 1px solid #dcebdd;
            border-radius: 10px;
            color: #45614b;
            font-size: 12px;
            line-height: 1.6;
        }

        .security-note i {
            color: #198754;
            font-size: 19px;
        }

        .dashboard-footer {
            display: flex;
            justify-content: space-between;
            gap: 12px;
            color: #89918a;
            font-size: 12px;
            padding: 10px 0;
        }

        .password-wrapper {
    position: relative;
}

.password-wrapper .form-control {
    padding-right: 45px;
}

.password-toggle {
    position: absolute;
    top: 50%;
    right: 14px;
    transform: translateY(-50%);
    border: none;
    background: transparent;
    color: #7b867e;
    cursor: pointer;
    font-size: 18px;
    padding: 5px;
}

.password-toggle:hover {
    color: #198754;
}

        @media(max-width: 768px) {
            .dashboard-wrapper {
                flex-direction: column;
            }

            .sidebar {
                width: 100%;
                min-width: 0;
                min-height: auto;
            }

            .sidebar-menu {
                display: grid;
                grid-template-columns: repeat(2, 1fr);
            }

            .sidebar-bottom {
                margin-top: 15px;
            }

            .main-content {
                padding: 18px;
            }

            .profile-banner {
                padding: 20px;
            }

            .profile-avatar {
                width: 65px;
                height: 65px;
                min-width: 65px;
                font-size: 27px;
            }

            .profile-banner h3 {
                font-size: 19px;
            }

            .dashboard-footer {
                flex-direction: column;
            }
        }

        @media(max-width: 480px) {
            .sidebar-menu {
                grid-template-columns: 1fr;
            }

            .profile-banner {
                align-items: flex-start;
                flex-direction: column;
            }
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <div class="dashboard-wrapper">

        <!-- SIDEBAR -->
        <aside class="sidebar">

            <div class="brand">
                <img src="Images/agrilogo.png" alt="SmartAgri Logo" />
                <div>
                    <h5>SmartAgri</h5>
                    <small>Officer Portal</small>
                </div>
            </div>

            <div class="menu-heading">MAIN MENU</div>

            <nav class="sidebar-menu">

                <a href="AgricultureOfficerDashboard.aspx" class="menu-link">
                    <i class="bi bi-house-door-fill"></i>
                    <span>Dashboard</span>
                </a>

                <a href="OfficerFarmers.aspx" class="menu-link">
                    <i class="bi bi-people-fill"></i>
                    <span>Farmer Monitoring</span>
                </a>

                <a href="OfficerCropHealth.aspx" class="menu-link">
                    <i class="bi bi-heart-pulse-fill"></i>
                    <span>Crop Health</span>
                </a>

                <a href="OfficerRecommendations.aspx" class="menu-link">
                    <i class="bi bi-journal-check"></i>
                    <span>Recommendations</span>
                </a>

                <a href="OfficerNotifications.aspx" class="menu-link">
                    <i class="bi bi-bell-fill"></i>
                    <span>Alerts</span>
                </a>

                <a href="OfficerProfile.aspx" class="menu-link active">
                    <i class="bi bi-person-circle"></i>
                    <span>My Profile</span>
                </a>

                <a href="OfficerReports.aspx" class="menu-link">
                    <i class="bi bi-file-earmark-text-fill"></i>
                    <span>Reports</span>
                </a>

            </nav>

            <div class="sidebar-bottom">
                <asp:LinkButton ID="btnLogout" runat="server"
                    CssClass="logout-link"
                    OnClick="btnLogout_Click">
                    <i class="bi bi-box-arrow-left me-2"></i>
                    Logout
                </asp:LinkButton>
            </div>

        </aside>

        <!-- MAIN CONTENT -->
        <main class="main-content">

            <header class="topbar">
                <div>
                    <div class="breadcrumb-text">
                        SmartAgri / Officer Portal / My Profile
                    </div>
                    <h2>My Profile</h2>
                </div>

                <span class="officer-tag">
                    <i class="bi bi-shield-check me-1"></i>
                    AGRICULTURAL OFFICER
                </span>
            </header>

            <!-- PROFILE HEADER -->
            <section class="profile-banner">

                <div class="profile-avatar">
                    <asp:Label ID="lblInitial" runat="server" Text="O" />
                </div>

                <div>
                    <h3>
                        <asp:Label ID="lblFullName" runat="server" />
                    </h3>

                    <p>
                        <asp:Label ID="lblDesignation" runat="server" />
                        &nbsp; | &nbsp;
                        <asp:Label ID="lblOfficeName" runat="server" />
                    </p>

                    <span class="active-status">
                        <i class="bi bi-check-circle-fill"></i>
                        Active Officer Account
                    </span>
                </div>

            </section>

            <asp:Label ID="lblMessage" runat="server"
                CssClass="message-area" />

            <!-- PERSONAL INFORMATION -->
            <section class="profile-card">

                <div class="card-heading">
                    <div class="heading-icon">
                        <i class="bi bi-person-fill"></i>
                    </div>

                    <div>
                        <h4>Personal Information</h4>
                        <p>Your registered personal details</p>
                    </div>
                </div>

                <div class="row g-4">

                    <div class="col-md-6">
                        <label class="form-label">First Name</label>
                        <asp:TextBox ID="txtFirstName" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">Last Name</label>
                        <asp:TextBox ID="txtLastName" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">Phone Number</label>
                        <asp:TextBox ID="txtPhone" runat="server"
                            CssClass="form-control"
                            MaxLength="20" />

                        <small class="field-note">
                            You can update your registered phone number.
                        </small>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">Email Address</label>
                        <asp:TextBox ID="txtEmail" runat="server"
                            CssClass="form-control"
                            TextMode="Email"
                            MaxLength="100" />

                        <small class="field-note">
                            You can update your account email address.
                        </small>
                    </div>

                </div>

            </section>

            <!-- PROFESSIONAL INFORMATION -->
            <section class="profile-card">

                <div class="card-heading">
                    <div class="heading-icon">
                        <i class="bi bi-briefcase-fill"></i>
                    </div>

                    <div>
                        <h4>Professional Information</h4>
                        <p>Your official employment details</p>
                    </div>
                </div>

                <div class="row g-4">

                    <div class="col-md-6">
                        <label class="form-label">Employee Number</label>
                        <asp:TextBox ID="txtEmployeeNumber" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">Office Name</label>
                        <asp:TextBox ID="txtOfficeName" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">District</label>
                        <asp:TextBox ID="txtDistrict" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">Designation</label>
                        <asp:TextBox ID="txtDesignation" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                </div>

            </section>

            <!-- ACCOUNT INFORMATION -->
            <section class="profile-card">

                <div class="card-heading">
                    <div class="heading-icon">
                        <i class="bi bi-shield-lock-fill"></i>
                    </div>

                    <div>
                        <h4>Account Information</h4>
                        <p>Your SmartAgri login information</p>
                    </div>
                </div>

                <div class="row g-4">

                    <div class="col-md-6">
                        <label class="form-label">Username</label>
                        <asp:TextBox ID="txtUsername" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">Account Role</label>
                        <asp:TextBox ID="txtRole" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">Account Created</label>
                        <asp:TextBox ID="txtCreatedAt" runat="server"
                            CssClass="form-control" ReadOnly="true" />
                    </div>

                </div>

            </section>

            
<!-- CHANGE PASSWORD -->

<div class="row g-4">

    <!-- CURRENT PASSWORD -->
    <div class="col-md-12">
        <label class="form-label">Current Password</label>

        <div class="password-wrapper">
            <asp:TextBox ID="txtCurrentPassword" runat="server"
                CssClass="form-control"
                TextMode="Password"
                MaxLength="100" />

            <button type="button"
                class="password-toggle"
                onclick="togglePassword('<%= txtCurrentPassword.ClientID %>', this)"
                aria-label="Show current password">
                <i class="bi bi-eye"></i>
            </button>
        </div>
    </div>

    <!-- NEW PASSWORD -->
    <div class="col-md-6">
        <label class="form-label">New Password</label>

        <div class="password-wrapper">
            <asp:TextBox ID="txtNewPassword" runat="server"
                CssClass="form-control"
                TextMode="Password"
                MaxLength="100" />

            <button type="button"
                class="password-toggle"
                onclick="togglePassword('<%= txtNewPassword.ClientID %>', this)"
                aria-label="Show new password">
                <i class="bi bi-eye"></i>
            </button>
        </div>
    </div>

    <!-- CONFIRM PASSWORD -->
    <div class="col-md-6">
        <label class="form-label">Confirm New Password</label>

        <div class="password-wrapper">
            <asp:TextBox ID="txtConfirmPassword" runat="server"
                CssClass="form-control"
                TextMode="Password"
                MaxLength="100" />

            <button type="button"
                class="password-toggle"
                onclick="togglePassword('<%= txtConfirmPassword.ClientID %>', this)"
                aria-label="Show confirm password">
                <i class="bi bi-eye"></i>
            </button>
        </div>
    </div>

</div>

            <!-- SECURITY INFORMATION -->
            <div class="security-note mb-4">
                <i class="bi bi-info-circle-fill"></i>
                <div>
                    <strong>Profile security</strong><br />
                    Your employee number, designation, office and assigned
                    district are managed by the system administrator.
                    Contact your administrator if these details need correction.
                </div>
            </div>

            <!-- BUTTONS -->
            <div class="d-flex flex-wrap gap-2 mb-4">

                <asp:Button ID="btnSave" runat="server"
                    Text="Save Changes"
                    CssClass="save-button"
                    OnClick="btnSave_Click" />

                <a href="AgricultureOfficerDashboard.aspx"
                   class="cancel-button">
                    Back to Dashboard
                </a>

            </div>

            <footer class="dashboard-footer">
                <span>SmartAgri Agricultural Officer Portal</span>
                <span>Supporting smarter agriculture</span>
            </footer>

        </main>

    </div>

</form>

<script>
    function togglePassword(textBoxId, button) {

        const passwordInput = document.getElementById(textBoxId);
        const icon = button.querySelector("i");

        if (passwordInput.type === "password") {

            passwordInput.type = "text";

            icon.classList.remove("bi-eye");
            icon.classList.add("bi-eye-slash");

            button.setAttribute("aria-label", "Hide password");

        } else {

            passwordInput.type = "password";

            icon.classList.remove("bi-eye-slash");
            icon.classList.add("bi-eye");

            button.setAttribute("aria-label", "Show password");
        }
    }
</script>
</body>
</html>
