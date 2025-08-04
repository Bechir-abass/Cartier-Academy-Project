<%@ Page 
    Title="Create New Course"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="CreateCourse.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.CreateCourse"
    UnobtrusiveValidationMode="None" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container" style="max-width:600px; margin:auto;">
      <h2>Create New Course</h2>

      <div class="form-group">
        <label for="txtTitle">Course Title</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
      </div>

      <div class="form-group">
        <label for="txtDescription">Course Description</label>
        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />
      </div>

      <div class="form-group">
        <label for="ddlCategory">Category</label>
        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
          <asp:ListItem Text="Select" Value="" />
          <asp:ListItem Text="Web Development" Value="Web" />
          <asp:ListItem Text="Database Design" Value="Database" />
          <asp:ListItem Text="AI" Value="AI" />
        </asp:DropDownList>
      </div>

      <div class="form-group">
        <label for="ddlLevel">Course Level</label>
        <asp:DropDownList ID="ddlLevel" runat="server" CssClass="form-control">
          <asp:ListItem Text="Beginner" Value="Beginner" />
          <asp:ListItem Text="Intermediate" Value="Intermediate" />
          <asp:ListItem Text="Advanced" Value="Advanced" />
        </asp:DropDownList>
      </div>

      <div class="form-group">
        <label for="txtStartDate">Start Date</label>
        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date" />
      </div>

      <div class="form-group">
        <label for="txtEndDate">End Date</label>
        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date" />
      </div>

      <div class="form-group">
        <label for="txtPrice">Price (USD)</label>
        <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" TextMode="Number" />
      </div>

      <div class="form-group">
  <label for="txtInstructor">Instructor Name</label>
  <asp:TextBox ID="txtInstructor" runat="server" CssClass="form-control" ReadOnly="true" />
</div>


      <div class="form-group">
        <label for="fuThumbnail">Thumbnail Image</label>
        <asp:FileUpload ID="fuThumbnail" runat="server" CssClass="form-control" />
      </div>

        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" />

      <asp:Button 
          ID="btnCreate" 
          runat="server" 
          CssClass="btn btn-primary" 
          Text="Create Course" 
          OnClick="btnCreate_Click" />
    </div>
  </section>
</asp:Content>
