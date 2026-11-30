<%@ Control Language="C#" AutoEventWireup="true"
    CodeBehind="LanguageSwitcher.ascx.cs"
    Inherits="SmartAgri1.Controls.LanguageSwitcher" %>

<div class="language-switcher">
    <asp:DropDownList
        ID="ddlLanguage"
        runat="server"
        AutoPostBack="true"
        OnSelectedIndexChanged="ddlLanguage_SelectedIndexChanged"
        CssClass="language-dropdown">

        <asp:ListItem Text="English" Value="en" />
        <asp:ListItem Text="සිංහල" Value="si" />
        <asp:ListItem Text="தமிழ்" Value="ta" />

    </asp:DropDownList>

  
</div>