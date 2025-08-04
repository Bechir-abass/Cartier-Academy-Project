<%@ Page 
    Title="Contact Us"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="ContactUs.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.ContactUs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container" style="max-width: 550px; margin: auto;">
      <h2>Contact Us</h2>
      <p>If you have questions or need help, fill out the form below. We'll get back to you!</p>
      <asp:Label ID="lblContactMsg" runat="server" CssClass="text-success" />
      <div class="form-group">
        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Your Name" />
      </div>
      <div class="form-group">
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Your Email" />
      </div>
      <div class="form-group">
        <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" placeholder="Your Message" />
      </div>
      <asp:Button ID="btnSendContact" runat="server" Text="Send Message" CssClass="btn btn-primary" OnClick="btnSendContact_Click" />
    </div>
  </section>
</asp:Content>
