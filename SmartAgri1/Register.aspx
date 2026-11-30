<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="SmartAgri1.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>REgister - SmartAgri</title>
    <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />

    <!-- Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"
        rel="stylesheet" />

    <!-- Register CSS -->
    <link href="css/Register.css"
        rel="stylesheet"
        type="text/css" />
</head>

<body>

<form id="form1" runat="server">

    <div class="register-page">

        <div class="register-container">

            <!-- LOGO -->

            <div class="logo-section">

                <img src="Images/agrilogo.png"
                     class="register-logo"
                     alt="SmartAgri Logo" />

                <h1 class="brand-name">
                    SmartAgri
                </h1>

                <p class="brand-description">
                    Smart Agriculture System
                </p>

            </div>


            <!-- REGISTER CARD -->

            <div class="register-card">

                <h2>
                    Create Account
                </h2>

                <p class="register-subtitle">
                    Register as a Farmer
                </p>


                <!-- FULL NAME -->

                <div class="form-group">

                    <label for="txtFullName">
                        Full Name
                    </label>

                    <asp:TextBox ID="txtFullName"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter your full name">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="rfvFullName"
                        runat="server"
                        ControlToValidate="txtFullName"
                        ErrorMessage="Please enter your full name."
                        CssClass="validation-error"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>

                </div>


                <!-- EMAIL -->

                <div class="form-group">

                    <label for="txtEmail">
                        Email Address
                    </label>

                    <asp:TextBox ID="txtEmail"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Email"
                        placeholder="Enter your email address">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="rfvEmail"
                        runat="server"
                        ControlToValidate="txtEmail"
                        ErrorMessage="Please enter your email address."
                        CssClass="validation-error"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>

                </div>


                <!-- PHONE NUMBER -->

                <div class="form-group">

                    <label for="txtPhone">
                        Phone Number
                    </label>

                    <asp:TextBox ID="txtPhone"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter your phone number">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="rfvPhone"
                        runat="server"
                        ControlToValidate="txtPhone"
                        ErrorMessage="Please enter your phone number."
                        CssClass="validation-error"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>

                </div>


                <!-- NIC NUMBER -->

<div class="form-group">

    <label for="txtNIC">
        NIC Number
    </label>

    <asp:TextBox ID="txtNIC"
        runat="server"
        CssClass="form-control"
        MaxLength="12"
        placeholder="Enter your NIC number">
    </asp:TextBox>

    <asp:RequiredFieldValidator
        ID="rfvNIC"
        runat="server"
        ControlToValidate="txtNIC"
        ErrorMessage="Please enter your NIC number."
        CssClass="validation-error"
        Display="Dynamic">
    </asp:RequiredFieldValidator>

    <asp:RegularExpressionValidator
        ID="revNIC"
        runat="server"
        ControlToValidate="txtNIC"
        ValidationExpression="^([0-9]{9}[vVxX]|[0-9]{12})$"
        ErrorMessage="Please enter a valid NIC number."
        CssClass="validation-error"
        Display="Dynamic">
    </asp:RegularExpressionValidator>

</div>

               <!-- PASSWORD -->

<div class="form-group">

    <label for="txtPassword">
        Password
    </label>

    <div class="password-wrapper">

        <asp:TextBox ID="txtPassword"
            runat="server"
            CssClass="form-control"
            TextMode="Password"
            placeholder="Create a password">
        </asp:TextBox>

        <button type="button"
            class="password-toggle"
            onclick="togglePassword('<%= txtPassword.ClientID %>', this)"
            aria-label="Show password">

            <i class="bi bi-eye"></i>

        </button>

    </div>

    <asp:RequiredFieldValidator
        ID="rfvPassword"
        runat="server"
        ControlToValidate="txtPassword"
        ErrorMessage="Please enter a password."
        CssClass="validation-error"
        Display="Dynamic">
    </asp:RequiredFieldValidator>

</div>


               
               <!-- CONFIRM PASSWORD -->

<div class="form-group">

    <label for="txtConfirmPassword">
        Confirm Password
    </label>

    <div class="password-wrapper">

        <asp:TextBox ID="txtConfirmPassword"
            runat="server"
            CssClass="form-control"
            TextMode="Password"
            placeholder="Confirm your password">
        </asp:TextBox>

        <button type="button"
            class="password-toggle"
            onclick="togglePassword('<%= txtConfirmPassword.ClientID %>', this)"
            aria-label="Show confirm password">

            <i class="bi bi-eye"></i>

        </button>

    </div>

    <asp:CompareValidator
        ID="cvPassword"
        runat="server"
        ControlToValidate="txtConfirmPassword"
        ControlToCompare="txtPassword"
        ErrorMessage="Passwords do not match."
        CssClass="validation-error"
        Display="Dynamic">
    </asp:CompareValidator>

</div>

                <!-- DISTRICT -->

                <div class="form-group">

                    <label for="ddlDistrict">
                        District
                    </label>

                    <asp:DropDownList ID="ddlDistrict"
                        runat="server"
                        CssClass="form-select">

                        <asp:ListItem
                            Text="Select your district"
                            Value="">
                        </asp:ListItem>

                        <asp:ListItem>Ampara</asp:ListItem>
                        <asp:ListItem>Anuradhapura</asp:ListItem>
                        <asp:ListItem>Badulla</asp:ListItem>
                        <asp:ListItem>Batticaloa</asp:ListItem>
                        <asp:ListItem>Colombo</asp:ListItem>
                        <asp:ListItem>Galle</asp:ListItem>
                        <asp:ListItem>Gampaha</asp:ListItem>
                        <asp:ListItem>Hambantota</asp:ListItem>
                        <asp:ListItem>Jaffna</asp:ListItem>
                        <asp:ListItem>Kalutara</asp:ListItem>
                        <asp:ListItem>Kandy</asp:ListItem>
                        <asp:ListItem>Kegalle</asp:ListItem>
                        <asp:ListItem>Kilinochchi</asp:ListItem>
                        <asp:ListItem>Kurunegala</asp:ListItem>
                        <asp:ListItem>Mannar</asp:ListItem>
                        <asp:ListItem>Matale</asp:ListItem>
                        <asp:ListItem>Matara</asp:ListItem>
                        <asp:ListItem>Monaragala</asp:ListItem>
                        <asp:ListItem>Mullaitivu</asp:ListItem>
                        <asp:ListItem>Nuwara Eliya</asp:ListItem>
                        <asp:ListItem>Polonnaruwa</asp:ListItem>
                        <asp:ListItem>Puttalam</asp:ListItem>
                        <asp:ListItem>Ratnapura</asp:ListItem>
                        <asp:ListItem>Trincomalee</asp:ListItem>
                        <asp:ListItem>Vavuniya</asp:ListItem>

                    </asp:DropDownList>

                </div>
                <!-- MESSAGE -->

<div class="form-group">

    <asp:Label ID="lblMessage"
        runat="server"
        CssClass="validation-error">
    </asp:Label>

</div>

                <!-- REGISTER BUTTON -->

                <div class="register-button">

                    <asp:Button ID="btnRegister"
                        runat="server"
                        Text="Create Account"
                        CssClass="btn btn-success"
                        OnClick="btnRegister_Click" />

                </div>


                <!-- LOGIN LINK -->

                <div class="login-section">

                    <span>
                        Already have an account?
                    </span>

                    <a href="Login.aspx">
                        Login
                    </a>

                </div>

            </div>

        </div>

    </div>
    <script>

function togglePassword(textBoxId, button) {

    var passwordInput = document.getElementById(textBoxId);
    var icon = button.querySelector("i");

    if (passwordInput.type === "password") {

        passwordInput.type = "text";

        icon.classList.remove("bi-eye");
        icon.classList.add("bi-eye-slash");

        button.setAttribute("aria-label", "Hide password");

    }
    else {

        passwordInput.type = "password";

        icon.classList.remove("bi-eye-slash");
        icon.classList.add("bi-eye");

        button.setAttribute("aria-label", "Show password");

    }

}

</script>

</form>

</body>

</html>