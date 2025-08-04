<%@ Page
    Title="Manage Quizzes"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="CourseQuizzes.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.CourseQuizzes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container" style="max-width:800px;">
      <h2>Manage Quizzes</h2>
      <asp:Label ID="lblCourseTitle" runat="server" CssClass="h4" />

      <hr />

      <h4>Quizzes for this Course</h4>
      <asp:Repeater ID="rptQuizzes" runat="server">
        <HeaderTemplate>
          <table class="table">
            <tr>
              <th>Quiz Title</th>
              <th>Questions</th>
              <th>Created</th>
              <th>Actions</th>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td><%# Eval("QuizTitle") %></td>
                <td><%# Eval("QuestionCount") %></td>
                <td><%# Eval("CreatedAt", "{0:yyyy-MM-dd}") %></td>
                <td>
                    <asp:HyperLink
                        runat="server"
                        CssClass="btn btn-primary btn-sm"
                        NavigateUrl='<%# "~/Pages/ManageQuizQuestions.aspx?quizId=" + Eval("QuizId") %>'>
                        Manage Questions
                    </asp:HyperLink>
                    &nbsp;
                    <asp:Button
                        runat="server"
                        CssClass="btn btn-danger btn-sm"
                        Text="Delete"
                        CommandName="DeleteQuiz"
                        CommandArgument='<%# Eval("QuizId") %>'
                        OnClientClick="return confirm('Delete this quiz?');" />
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
          </table>
        </FooterTemplate>
      </asp:Repeater>

      <hr />
      <h4>Add New Quiz</h4>
      <asp:Panel ID="pnlAddQuiz" runat="server">
        <asp:TextBox ID="txtQuizTitle" runat="server" CssClass="form-control" placeholder="Quiz Title" />
        <asp:Button ID="btnAddQuiz" runat="server" Text="Add Quiz" CssClass="btn btn-primary" OnClick="btnAddQuiz_Click" />
        <asp:Label ID="lblQuizMsg" runat="server" CssClass="text-success" />
      </asp:Panel>
    </div>
  </section>
</asp:Content>
