<%@ Page 
    Title="Create Quiz" 
    MasterPageFile="~/MasterPages/Site.master" 
    Language="C#" 
    AutoEventWireup="true" 
    CodeBehind="CreateQuiz.aspx.cs" 
    Inherits="CartierAcademy.WebForms.Pages.CreateQuiz" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-section">
        <div class="main-container" style="max-width:700px; margin:auto;">
            <h2>Add Quiz Questions</h2>
            <asp:Label ID="lblCourseTitle" runat="server" CssClass="h4" />
            <br />

            <!-- Quiz Number Textbox -->
            <div class="form-group">
                <label>Quiz Number:</label>
                <asp:TextBox 
                    ID="txtQuizNumber" 
                    runat="server" 
                    CssClass="form-control" />
            </div>

            <!-- Question and Options -->
            <div class="form-group">
                <label>Question:</label>
                <asp:TextBox ID="txtQuestion" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label>Option A:</label>
                <asp:TextBox ID="txtOptionA" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label>Option B:</label>
                <asp:TextBox ID="txtOptionB" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label>Option C:</label>
                <asp:TextBox ID="txtOptionC" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label>Option D:</label>
                <asp:TextBox ID="txtOptionD" runat="server" CssClass="form-control" />
            </div>

            <!-- Correct Answer Dropdown -->
            <div class="form-group">
    <label>Correct Answer:</label>
    <asp:DropDownList ID="ddlCorrect" runat="server" CssClass="form-control">
        <asp:ListItem Value="1" Text="Option 1" />
        <asp:ListItem Value="2" Text="Option 2" />
        <asp:ListItem Value="3" Text="Option 3" />
        <asp:ListItem Value="4" Text="Option 4" />
    </asp:DropDownList>
</div>


            <asp:Button ID="btnAddQuestion" runat="server" CssClass="btn btn-primary" Text="Add Question" OnClick="btnAddQuestion_Click" />
            <br /><br />
            <asp:Label ID="lblMessage" runat="server" CssClass="text-success" />

            <hr />
            <h4>Questions for this Quiz</h4>
            <asp:Repeater ID="rptQuestions" runat="server" OnItemCommand="rptQuestions_ItemCommand">
                <HeaderTemplate>
                    <table class="table">
                        <tr>
                            <th>#</th>
                            <th>Question</th>
                            <th>A</th>
                            <th>B</th>
                            <th>C</th>
                            <th>D</th>
                            <th>Correct</th>
                            <th>Actions</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Container.ItemIndex + 1 %></td>
                        <td><%# Eval("Question") %></td>
                        <td><%# Eval("OptionA") %></td>
                        <td><%# Eval("OptionB") %></td>
                        <td><%# Eval("OptionC") %></td>
                        <td><%# Eval("OptionD") %></td>
                        <td><%# Eval("CorrectOption") %></td>
                        <td>
                            <asp:Button ID="btnEdit" runat="server" Text="Edit"
                                CommandName="EditDraft" CommandArgument='<%# Container.ItemIndex %>' CssClass="btn btn-secondary btn-sm" />
                            <asp:Button ID="btnDelete" runat="server" Text="Delete"
                                CommandName="DeleteDraft" CommandArgument='<%# Container.ItemIndex %>' CssClass="btn btn-danger btn-sm"
                                OnClientClick="return confirm('Delete this question?');" />
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>

            <asp:Button ID="btnSubmitAll" runat="server" CssClass="btn btn-success" Text="Submit All Questions"
                OnClick="btnSubmitAll_Click" />

            <!-- This label is used to trigger JS to show modal (invisible) -->
            <asp:Label ID="lblQuizCreated" runat="server" CssClass="d-none" />

        </div>
    </section>

    <!-- Bootstrap Modal for Success -->
    <div class="modal fade" id="quizCreatedModal" tabindex="-1" role="dialog" aria-labelledby="quizCreatedModalLabel" aria-hidden="true">
      <div class="modal-dialog modal-dialog-centered" role="document">
        <div class="modal-content" style="text-align:center;">
          <div class="modal-body">
            <span style="font-size:3rem; color:green;">
              <i class="fa fa-check-circle"></i>
            </span>
            <h3 class="mt-3 mb-2">Quiz Created Successfully!</h3>
            <p>Your quiz and questions have been added.</p>
            <asp:Button ID="btnBackToCourse" runat="server" CssClass="btn btn-primary" Text="Back to Course Details" OnClick="btnBackToCourse_Click" />
          </div>
        </div>
      </div>
    </div>

    <script>
        $(document).ready(function () {
            var quizCreated = '<%= lblQuizCreated.Text %>';
            if (quizCreated === "1") {
                $('#quizCreatedModal').modal('show');
            }
        });
    </script>
</asp:Content>
