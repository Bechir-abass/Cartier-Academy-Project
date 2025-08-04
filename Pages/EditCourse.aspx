<%@ Page 
    Title="Edit Course"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#" 
    AutoEventWireup="true" 
    CodeBehind="EditCourse.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.EditCourse"
    UnobtrusiveValidationMode="None" %>

<asp:Content ID="ContentEdit" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container" style="max-width:700px; margin:auto;">
      <h2>Edit Course</h2>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtTitle" Text="Course Title" />
        <asp:TextBox runat="server" ID="txtTitle" CssClass="form-control" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtDescription" Text="Course Description" />
        <asp:TextBox runat="server" ID="txtDescription" TextMode="MultiLine" Rows="4" CssClass="form-control" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="ddlCategory" Text="Category" />
        <asp:DropDownList runat="server" ID="ddlCategory" CssClass="form-control">
          <asp:ListItem Text="Select" />
          <asp:ListItem Text="Web Development" />
          <asp:ListItem Text="Data Science" />
          <asp:ListItem Text="Design" />
        </asp:DropDownList>
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="ddlLevel" Text="Course Level" />
        <asp:DropDownList runat="server" ID="ddlLevel" CssClass="form-control">
          <asp:ListItem Text="Beginner" />
          <asp:ListItem Text="Intermediate" />
          <asp:ListItem Text="Advanced" />
        </asp:DropDownList>
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtStartDate" Text="Start Date" />
        <asp:TextBox runat="server" ID="txtStartDate" CssClass="form-control" TextMode="Date" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtEndDate" Text="End Date" />
        <asp:TextBox runat="server" ID="txtEndDate" CssClass="form-control" TextMode="Date" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtPrice" Text="Price (USD)" />
        <asp:TextBox runat="server" ID="txtPrice" CssClass="form-control" TextMode="Number" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtInstructor" Text="Instructor Name" />
        <asp:TextBox runat="server" ID="txtInstructor" CssClass="form-control" />
      </div>

      <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="fileUpload" Text="Thumbnail Image" />
        <asp:FileUpload runat="server" ID="fileUpload" CssClass="form-control" />
      </div>

      <asp:Button ID="btnSave" runat="server" Text="Save Changes" OnClick="btnSave_Click" CssClass="btn btn-primary" />

    </div>
  </section>
</asp:Content>

