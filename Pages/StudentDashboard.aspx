<%@ Page 
    Title="Student Dashboard"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="StudentDashboard.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.StudentDashboard" %>

<asp:Content 
    ID="Content1" 
    ContentPlaceHolderID="MainContent" 
    runat="server">

  <section class="page-section">
    <div class="main-container">
      <h2>Student Dashboard</h2>
      <div style="clear:both;"></div>

      <h3>Your Enrolled Courses</h3>
      <asp:Repeater ID="rptEnrolledCourses" runat="server">
        <HeaderTemplate>
          <table class="table table-bordered table-striped dashboard-table" style="width:100%; margin-bottom:16px; background:#fff;">
            <thead>
              <tr>
                <th>Course</th>
                <th>Progress (%)</th>
                <th>Action</th>
              </tr>
            </thead>
            <tbody>
        </HeaderTemplate>
        <ItemTemplate>
          <tr>
            <td><%# Eval("CourseName") %></td>
            <td><%# Eval("Progress") %></td>
            <td>
              <asp:HyperLink
                runat="server"
                CssClass="btn btn-primary btn-sm"
                NavigateUrl='<%# Eval("DetailsLink") %>'
                Text="View Details" />
            </td>
          </tr>
        </ItemTemplate>
        <FooterTemplate>
            </tbody>
          </table>
        </FooterTemplate>
      </asp:Repeater>

      <h3>Recent Activity</h3>
      <ul class="recent-activity" style="list-style-type:disc; margin-left:24px;">
        <asp:Repeater ID="rptActivity" runat="server">
          <ItemTemplate>
            <li><%# Eval("ActivityText") %></li>
          </ItemTemplate>
        </asp:Repeater>
      </ul>

    </div>
  </section>
</asp:Content>
