<%@ Page 
    Title="Register"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#" 
    AutoEventWireup="true" 
    CodeBehind="Register.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.Register"
    UnobtrusiveValidationMode="None" %>

<asp:Content 
    ID="ContentRegister" 
    ContentPlaceHolderID="MainContent" 
    runat="server">

  <section class="page-section">
    <div class="main-container" style="max-width: 400px; margin: auto;">
      <h2>Create an Account</h2>
      <asp:ValidationSummary runat="server" CssClass="validation-summary" />


      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtUsername" Text="Username" />
        <asp:TextBox runat="server" ID="txtUsername" CssClass="form-control" />
        <asp:RequiredFieldValidator
            runat="server"
            ControlToValidate="txtUsername"
            ErrorMessage="Username is required."
            Display="Dynamic"
            CssClass="text-danger" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" />
        <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control" />
        <asp:RequiredFieldValidator
            runat="server"
            ControlToValidate="txtEmail"
            ErrorMessage="Email is required."
            Display="Dynamic"
            CssClass="text-danger" />
        <asp:RegularExpressionValidator
            runat="server"
            ControlToValidate="txtEmail"
            ErrorMessage="Invalid email format."
            Display="Dynamic"
            CssClass="text-danger"
            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" />
        <asp:TextBox 
            runat="server" 
            ID="txtPassword" 
            TextMode="Password" 
            CssClass="form-control" />
        <asp:RequiredFieldValidator
            runat="server" 
            ControlToValidate="txtPassword"
            ErrorMessage="Password is required." 
            Display="Dynamic"
            CssClass="text-danger" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm Password" />
        <asp:TextBox 
            runat="server" 
            ID="txtConfirm" 
            TextMode="Password" 
            CssClass="form-control" />
        <asp:CompareValidator
            runat="server"
            ControlToCompare="txtPassword"
            ControlToValidate="txtConfirm"
            ErrorMessage="Passwords do not match."
            Display="Dynamic"
            CssClass="text-danger" />
      </div>

    <!-- ROLE DROPDOWN -->
<div class="form-group">
    <asp:Label runat="server" AssociatedControlID="txtRole" Text="Role" />
    <asp:TextBox runat="server" ID="txtRole" CssClass="form-control" ReadOnly="true" Text="Student" />
</div>


<!-- MESSAGE LABEL -->
<asp:Label ID="lblMessage" runat="server" CssClass="text-danger" /><br /><br />


      <asp:Button
          runat="server"
          ID="btnRegister"
          CssClass="btn btn-secondary"
          Text="Register"
          OnClick="btnRegister_Click" />
    </div>
  </section>

</asp:Content>