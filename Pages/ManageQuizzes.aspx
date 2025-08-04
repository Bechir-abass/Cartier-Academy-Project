<%@ Page 
    Title="Manage Quizzes"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="ManageQuizzes.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.ManageQuizzes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container" style="max-width:800px;margin:auto;">
      <h2>Manage Quizzes</h2>
      <asp:Label runat="server" ID="lblCourseInfo" CssClass="h4" />
      <hr />
      <asp:Repeater ID="rptQuizzes" runat="server">
        <HeaderTemplate>
          <table class="table">
            <tr>
              <th>#</th>
              <th>Quiz Number</th>
              <th>Number of Questions</th>
              <th>Actions</th>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
              <td><%# Container.ItemIndex + 1 %></td>
              <td><%# Eval("QuizNumber") %></td>
              <td><%# Eval("QuestionCount") %></td>
              <td>
                <asp:HyperLink runat="server"
                    CssClass="btn btn-primary btn-sm"
                    NavigateUrl='<%# "~/Pages/ManageQuizQuestions.aspx?courseId=" + Eval("CourseID") + "&quizNumber=" + Eval("QuizNumber") %>'>
                  View/Edit Questions
                </asp:HyperLink>
              </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
          </table>
        </FooterTemplate>
      </asp:Repeater>
      <asp:Label runat="server" ID="lblMessage" CssClass="text-danger" />
    </div>
  </section>
</asp:Content>
