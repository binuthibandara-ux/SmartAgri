<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="SmartAgri1.Profile" %>


<!DOCTYPE html>
<html>
<head runat="server">
    <title>Farmer Profile - SmartAgri</title>
 <link rel="icon"
      type="image/png"
      href="Images/agrilogo.png" />
 <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <style>
        body {
            background: #f3f7f2;
            font-family: Arial, sans-serif;
        }

        .profile-container {
            max-width: 850px;
            margin: 45px auto;
            padding: 30px;
            background: white;
            border-radius: 15px;
            box-shadow: 0 4px 18px rgba(0,0,0,.08);
        }

        .profile-heading {
            color: #246b45;
            font-weight: bold;
            margin-bottom: 25px;
        }

        .form-label {
            font-weight: 600;
            color: #344b3b;
        }

        .form-control {
            border-radius: 8px;
            padding: 10px;
        }

        .btn-save {
            background: #267347;
            color: white;
        }

        .btn-save:hover {
            background: #1d5937;
            color: white;
        }

        .btn-delete {
            background: #dc3545;
            color: white;
        }

        .btn-delete:hover {
            background: #bb2d3b;
            color: white;
        }

        .back-link {
            color: #267347;
            text-decoration: none;
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <div class="container">
        <div class="profile-container">

            <a href="FarmerDashboard.aspx" class="back-link">
                ← Back to Dashboard
            </a>

            <h2 class="profile-heading mt-4">
                <i class="bi bi-person-circle"></i>
                My Profile
            </h2>

            <asp:Label ID="lblMessage" runat="server"
                CssClass="d-block mb-3 fw-bold">
            </asp:Label>

            <div class="row">

                <div class="col-md-6 mb-3">
                    <label class="form-label">Username</label>
                    <asp:TextBox ID="txtUsername" runat="server"
                        CssClass="form-control" ReadOnly="true">
                    </asp:TextBox>
                </div>

                <div class="col-md-6 mb-3">
                    <label class="form-label">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server"
                        CssClass="form-control" TextMode="Email">
                    </asp:TextBox>
                </div>

                <div class="col-md-6 mb-3">
                    <label class="form-label">First Name</label>
                    <asp:TextBox ID="txtFirstName" runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="col-md-6 mb-3">
                    <label class="form-label">Last Name</label>
                    <asp:TextBox ID="txtLastName" runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="col-md-6 mb-3">
                    <label class="form-label">NIC</label>
                    <asp:TextBox ID="txtNIC" runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="col-md-6 mb-3">
                    <label class="form-label">Phone</label>
                    <asp:TextBox ID="txtPhone" runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="col-md-6 mb-3">
                    <label class="form-label">District</label>
                    <asp:TextBox ID="txtDistrict" runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="col-md-12 mb-3">
                    <label class="form-label">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine" Rows="3">
                    </asp:TextBox>
                </div>

            </div>

            <div class="d-flex flex-wrap gap-2 mt-3">

                <asp:Button ID="btnSave" runat="server"
                    Text="Save Changes"
                    CssClass="btn btn-save px-4"
                    OnClick="btnSave_Click" />

                <asp:Button ID="btnDelete" runat="server"
                    Text="Delete Profile"
                    CssClass="btn btn-delete px-4"
                    OnClick="btnDelete_Click"
                    OnClientClick="return confirm('Are you sure you want to deactivate your profile?');" />

            </div>

        </div>
    </div>

</form>
</body>
</html>

