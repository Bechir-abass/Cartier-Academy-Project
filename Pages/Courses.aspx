<%@ Page
    Title="All Courses"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="Courses.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.Courses" %>

<asp:Content 
    ID="Content1" 
    ContentPlaceHolderID="MainContent" 
    runat="server">

  <section class="featured-courses-section">
    <div class="main-container">
      <h2 class="section-title">All Courses</h2>

      <!-- Filters (optional) -->
      <div class="course-filters" style="margin-bottom: 28px;">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search courses..." />
        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" />
        <asp:DropDownList ID="ddlSort" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
          <asp:ListItem Value="NameAsc" Text="Name A-Z" />
          <asp:ListItem Value="NameDesc" Text="Name Z-A" />
          <asp:ListItem Value="DateAsc" Text="Start Date (Earliest)" />
          <asp:ListItem Value="DateDesc" Text="Start Date (Latest)" />
        </asp:DropDownList>
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="FilterChanged" />
      </div>

      <!-- Courses Grid -->
      <div class="courses-grid">
        <asp:Repeater ID="rptAllCourses" runat="server">
          <ItemTemplate>
            <article class="course-card">
 
              <div class="course-header">
                <div class="course-category">
                  <%# Eval("Category") %>
                </div>
              </div>
              <div class="course-body">
                <div class="course-date">
                  <span>📅</span> Starts <%# Eval("StartDate", "{0:MMMM d, yyyy}") %>
                </div>
                <div class="course-title">
                  <%# Eval("CourseName") %>
                </div>
                <div class="course-footer">
                  <asp:HyperLink 
                    runat="server" 
                    CssClass="btn btn-outline-primary"
                    NavigateUrl='<%# Eval("CourseID", "~/Pages/CourseInfo.aspx?courseid={0}") %>'>
                    View Details →
                  </asp:HyperLink>
                </div>
              </div>
            </article>
          </ItemTemplate>
        </asp:Repeater>
      </div>
    </div>
  </section>

</asp:Content>
