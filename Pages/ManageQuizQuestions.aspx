<%@ Page
    Title="Manage Quiz Questions"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="ManageQuizQuestions.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.ManageQuizQuestions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container" style="max-width:900px;">
      <h2>Manage Quiz Questions</h2>
      <asp:Label ID="lblQuizTitle" runat="server" CssClass="h4" />

      <hr />

      <h4>Questions</h4>
      <asp:Repeater ID="rptQuestions" runat="server">
        <HeaderTemplate>
          <table class="table">
            <tr>
              <th>Question</th>
              <th>Option 1</th>
              <th>Option 2</th>
              <th>Option 3</th>
              <th>Option 4</th>
              <th>Correct Answer</th>
              <th>Actions</th>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td><%# Eval("QuestionText") %></td>
                <td><%# Eval("Option1") %></td>
                <td><%# Eval("Option2") %></td>
                <td><%# Eval("Option3") %></td>
                <td><%# Eval("Option4") %></td>
                <td><%# Eval("CorrectOption") %></td>
                <td>
                    <asp:Button runat="server" CssClass="btn btn-danger btn-sm" Text="Delete"
                        CommandName="DeleteQuestion" CommandArgument='<%# Eval("QuestionId") %>'
                        OnClientClick="return confirm('Delete this question?');" />
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
          </table>
        </FooterTemplate>
      </asp:Repeater>

      <!-- TEMP QUESTION TABLE -->
      <asp:Panel ID="pnlTempQuestions" runat="server" CssClass="mt-4">
        <h5>Unsaved Questions (Submit to save)</h5>
        <asp:GridView ID="gvTempQuestions" runat="server" AutoGenerateColumns="False" ShowHeader="true"
            OnRowCommand="gvTempQuestions_RowCommand" CssClass="table" EmptyDataText="No unsaved questions.">
            <Columns>
                <asp:BoundField DataField="Question" HeaderText="Question" />
                <asp:BoundField DataField="Option1" HeaderText="Option 1" />
                <asp:BoundField DataField="Option2" HeaderText="Option 2" />
                <asp:BoundField DataField="Option3" HeaderText="Option 3" />
                <asp:BoundField DataField="Option4" HeaderText="Option 4" />
                <asp:BoundField DataField="CorrectOption" HeaderText="Correct Answer" />
                <asp:ButtonField Text="Remove" CommandName="RemoveTemp" ButtonType="Button" HeaderText="Action" />
            </Columns>
        </asp:GridView>
        <asp:Button ID="btnSubmitAll" runat="server" Text="Submit All"
            CssClass="btn btn-success" OnClick="btnSubmitAll_Click" Visible="false" />
      </asp:Panel>

      <hr />
      <h4>Add New Question</h4>
      <asp:Panel ID="pnlAddQuestion" runat="server">
        <asp:TextBox ID="txtQuestionText" runat="server" CssClass="form-control" placeholder="Question text" />
        <asp:TextBox ID="txtOption1" runat="server" CssClass="form-control" placeholder="Option 1" />
        <asp:TextBox ID="txtOption2" runat="server" CssClass="form-control" placeholder="Option 2" />
        <asp:TextBox ID="txtOption3" runat="server" CssClass="form-control" placeholder="Option 3" />
        <asp:TextBox ID="txtOption4" runat="server" CssClass="form-control" placeholder="Option 4" />
        <asp:DropDownList ID="ddlCorrectOption" runat="server" CssClass="form-control">
            <asp:ListItem Text="Option 1" Value="1" />
            <asp:ListItem Text="Option 2" Value="2" />
            <asp:ListItem Text="Option 3" Value="3" />
            <asp:ListItem Text="Option 4" Value="4" />
        </asp:DropDownList>
        <asp:Button ID="btnAddQuestion" runat="server" Text="Add Question" CssClass="btn btn-primary" OnClick="btnAddQuestion_Click" />
        <asp:Label ID="lblQuestionMsg" runat="server" CssClass="text-success" />
      </asp:Panel>
    </div>
  </section>

  <!-- Quiz Added Modal -->
  <div class="modal fade" id="quizAddedModal" tabindex="-1" aria-labelledby="quizAddedModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
      <div class="modal-content" style="text-align:center;">
        <div class="modal-header">
          <h5 class="modal-title" id="quizAddedModalLabel">✅ Quiz Created Successfully!</h5>
        </div>
        <div class="modal-body">
          <p>Your quiz and questions have been added.</p>
          <asp:Button ID="btnBackToCourse" runat="server" Text="Back to Course Details" CssClass="btn btn-primary" OnClick="btnBackToCourse_Click" />
        </div>
      </div>
    </div>
  </div>
</asp:Content>
