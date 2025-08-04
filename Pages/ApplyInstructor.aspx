<%@ Page
    Title="Apply to be an Instructor"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="ApplyInstructor.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.ApplyInstructor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<div class="main-container" style="max-width:500px;margin:auto;">
    <h2 class="text-center">Apply to be an Instructor</h2>
    <asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
    <div class="form-group">
        <label>Name:</label>
        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
    </div>
    <div class="form-group">
        <label>Email:</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
    </div>
    <div class="form-group">
        <label>Password:</label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
    </div>
    <div class="form-group">
        <label>Phone Number:</label>
        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
    </div>
    <div class="form-group">
        <label>Qualifications:</label>
        <asp:TextBox ID="txtQualifications" runat="server" CssClass="form-control" />
    </div>
    <div class="form-group">
        <label>Experience:</label>
        <asp:TextBox ID="txtExperience" runat="server" CssClass="form-control" />
    </div>
    <div class="form-group">
        <label>Short Bio / Why do you want to teach?</label>
        <asp:TextBox ID="txtBio" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"/>
    </div>
    <div class="form-group text-center" style="margin-top: 10px;">
        <asp:Button ID="btnApply" runat="server" Text="Apply" OnClick="btnApply_Click" CssClass="btn btn-primary" />
    </div>
</div>

</asp:Content>
