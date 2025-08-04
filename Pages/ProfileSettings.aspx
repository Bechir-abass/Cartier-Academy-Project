<%@ Page 
    Title="Profile Settings"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="ProfileSettings.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.ProfileSettings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container" style="max-width:600px;margin:auto;">
      <h2>Profile Settings</h2>
      <asp:Label ID="lblMsg" runat="server" CssClass="text-success" />

      <!-- Edit Profile -->
      <h4>Edit Profile</h4>
      <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Full Name" /><br />
      <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email" /><br />
      <asp:Button ID="btnSaveProfile" runat="server" Text="Save Changes" CssClass="btn btn-primary" OnClick="btnSaveProfile_Click" /><br /><br />

      <!-- Change Password -->
      <h4>Change Password</h4>
      <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Current Password" /><br />
      <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="New Password" /><br />
      <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Confirm New Password" /><br />
      <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" CssClass="btn btn-secondary" OnClick="btnChangePassword_Click" /><br /><br />

      <!-- Delete Account -->
      <h4>Danger Zone</h4>
      <asp:Button ID="btnDeleteAccount" runat="server" Text="Delete Account" CssClass="btn btn-danger" OnClick="btnDeleteAccount_Click" 
        OnClientClick="return confirm('Are you sure you want to delete your account? This action cannot be undone.');" />
    </div>
  </section>
</asp:Content>
