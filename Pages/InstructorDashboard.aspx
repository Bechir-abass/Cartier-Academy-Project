<%@ Page
    Title="Instructor Panel"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="InstructorDashboard.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.InstructorDashboard" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

  <section class="page-section">
    <div class="main-container">
      <h2>Instructor Panel</h2>
      <p>
        Welcome,
        <asp:Label runat="server" ID="lblInstructorName" Text="Instructor Name" />!
      </p>

      <h3>Your Courses</h3>
      <asp:HyperLink
        runat="server"
        CssClass="btn btn-secondary"
        NavigateUrl="~/Pages/CreateCourse.aspx">
        + Add New Course
      </asp:HyperLink>
      <br /><br />

      <asp:Repeater ID="rptCourses" runat="server">
        <HeaderTemplate>
          <table class="table table-bordered table-striped dashboard-table" style="margin-top: var(--space-l); background:#fff;">
            <thead>
              <tr>
                <th>Course</th>
                <th>Enrolled Students</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
        </HeaderTemplate>
        <ItemTemplate>
          <tr>
            <td><%# Eval("CourseName") %></td>
            <td><%# Eval("StudentCount") %></td>
            <td>
              <asp:HyperLink
                runat="server"
                CssClass="btn btn-info btn-sm"
                NavigateUrl='<%# "~/Pages/CourseDetails.aspx?courseId=" + Eval("CourseID") %>'>
                View Details
              </asp:HyperLink>
              &nbsp;
              <asp:Button
                runat="server"
                CssClass="btn btn-danger btn-sm"
                Text="Delete"
                CommandName="Delete"
                CommandArgument='<%# Eval("CourseID") %>'
                OnClientClick="return confirm('Are you sure you want to delete this course?');" />
            </td>
          </tr>
        </ItemTemplate>
        <FooterTemplate>
            </tbody>
          </table>
        </FooterTemplate>
      </asp:Repeater>
    </div>
  </section>

</asp:Content>
