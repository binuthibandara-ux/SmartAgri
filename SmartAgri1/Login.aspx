<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SmartAgri1.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
     <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />

    <!-- Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
        rel="stylesheet" />

    <!-- Login CSS -->
    <link href="css/Login.css"
        rel="stylesheet"
        type="text/css" />
</head>
<body>

<form id="form1" runat="server">

    <!-- LOGIN PAGE -->

    <div class="login-page">

        <div class="login-container">

            <!-- LOGO -->

            <div class="logo-section">

                <img src="Images/agrilogo.png"
                     class="login-logo"
                     alt="SmartAgri Logo" />

                <h1 class="brand-name">
                    SmartAgri
                </h1>

                <p class="brand-description">
                    Smart Agriculture System
                </p>

            </div>


            <!-- LOGIN CARD -->

            <div class="login-card">

                <h2>
                    Login
                </h2>

                <p class="login-subtitle">
                    Welcome back! Please login to your account.
                </p>


                <!-- EMAIL -->

                <div class="form-group">

                    <label for="txtEmail">
                        Email Address
                    </label>

                    <div class="input-group">

                        <span class="input-group-text">
                            <i class="bi bi-envelope"></i>
                        </span>

                        <asp:TextBox ID="txtEmail"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter your email">
                        </asp:TextBox>

                    </div>

                </div>

<!-- PASSWORD -->

<div class="form-group">

    <label for="<%= txtPassword.ClientID %>">
        Password
    </label>

    <div class="input-group">

        <span class="input-group-text">
            <i class="bi bi-lock"></i>
        </span>

        <asp:TextBox ID="txtPassword"
            runat="server"
            CssClass="form-control"
            TextMode="Password"
            placeholder="Enter your password">
        </asp:TextBox>

        <button type="button"
            class="btn btn-outline-secondary"
            onclick="toggleLoginPassword()"
            title="Show or hide password">

            <i class="bi bi-eye" id="loginPasswordEye"></i>

        </button>

    </div>

</div>

<!-- MESSAGE -->

<div class="form-group">

    <asp:Label ID="lblMessage"
        runat="server"
        ForeColor="Red">
    </asp:Label>

</div>
                <!-- FORGOT PASSWORD -->

                <div class="forgot-password">

                    <a href="ForgotPassword.aspx">
                        Forgot Password?
                    </a>

                </div>


                <!-- LOGIN BUTTON -->

                <div class="login-button">

                    <asp:Button ID="btnLogin"
                        runat="server"
                        Text="Login"
                        CssClass="btn btn-success"
                        OnClick="btnLogin_Click" />

                </div>


                <!-- REGISTER -->

                <div class="register-section">

                    <span>
                        New here?
                    </span>

                    <a href="Register.aspx">
                        Register
                    </a>

                </div>

            </div>

        </div>

    </div>

</form>

<script>
function toggleLoginPassword() {

    var passwordField = document.getElementById('<%= txtPassword.ClientID %>');
        var eyeIcon = document.getElementById('loginPasswordEye');

        if (passwordField.type === "password") {

            passwordField.type = "text";

            eyeIcon.classList.remove("bi-eye");
            eyeIcon.classList.add("bi-eye-slash");

        } else {

            passwordField.type = "password";

            eyeIcon.classList.remove("bi-eye-slash");
            eyeIcon.classList.add("bi-eye");

        }
    }
</script>

</body>

</html>
