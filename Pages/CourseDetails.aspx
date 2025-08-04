<%@ Page
    Title="Course Details"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="CourseDetails.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.CourseDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container">
      <div style="margin-bottom: 15px;">
        <asp:HyperLink ID="lnkEditCourse" runat="server" CssClass="btn btn-secondary" Text="Edit Course" />
        <asp:Button ID="btnDeleteCourse" runat="server" CssClass="btn btn-danger" Text="Delete Course"
            OnClick="btnDeleteCourse_Click" OnClientClick="return confirm('Are you sure you want to delete this course?');" />
      </div>

      <h2><asp:Literal ID="litCourseTitle" runat="server" /></h2>
      <p class="text-muted"><asp:Literal ID="litCourseMeta" runat="server" /></p>
      <div><asp:Literal ID="litCourseDesc" runat="server" /></div>

      <asp:Repeater ID="rptrSyllabus" runat="server">
        <HeaderTemplate><h3>Syllabus</h3><ul></HeaderTemplate>
        <ItemTemplate><li><%# Eval("ModuleTitle") %></li></ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
      </asp:Repeater>

      <asp:Button ID="btnEnroll" runat="server" Text="Enroll" OnClick="btnEnroll_Click" CssClass="btn btn-secondary" />

   
      <asp:Panel ID="pnlQuizzes" runat="server" Visible="false">
        <h4>Quizzes for this Course</h4>
        <asp:Repeater ID="rptQuizzes" runat="server" OnItemCommand="rptQuizzes_ItemCommand">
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
                  CssClass="btn btn-info btn-sm"
                  NavigateUrl='<%# "~/Pages/ManageQuizQuestions.aspx?quizId=" + Eval("QuizId") %>'>
                  View / Edit Questions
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

        <asp:Button 
          ID="btnAddQuizPage" 
          runat="server" 
          Text="Add New Quiz" 
          CssClass="btn btn-primary mt-2"
          OnClick="btnAddQuizPage_Click" />
        <asp:Label ID="lblQuizMsg" runat="server" CssClass="text-success" />
      </asp:Panel>

      <!-- Student Quiz List (Students only) -->
      <asp:Panel ID="pnlStudentQuizzes" runat="server" Visible="false">
        <h3>Quizzes</h3>
        <asp:Repeater ID="rptStudentQuizzes" runat="server">
            <HeaderTemplate>
                <table class="table">
                    <tr>
                        <th>Quiz Title</th>
                        <th>Questions</th>
                        <th>Status</th>
                        <th>Action</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("QuizTitle") %></td>
                    <td><%# Eval("QuestionCount") %></td>
                    <td>
                        <%# Eval("StudentScore") == DBNull.Value || Eval("StudentScore") == null ? "Not Attempted" : "Completed" %>
                    </td>
                    <td>
                        <asp:HyperLink runat="server"
                            NavigateUrl='<%# "/Pages/Quiz.aspx?courseId=" + Eval("CourseId") + "&quizId=" + Eval("QuizId") %>'
                            Text='<%# Eval("StudentScore") == DBNull.Value || Eval("StudentScore") == null ? "Take Quiz" : "View Result" %>'
                            CssClass="btn btn-primary btn-sm" />
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
      </asp:Panel>

   
      <asp:Panel ID="pnlStudentFeedback" runat="server" Visible="false">
        <h3>Leave Feedback</h3>
        <asp:TextBox ID="txtFeedback" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" />
        <asp:Button ID="btnSubmitFeedback" runat="server" Text="Submit Feedback" CssClass="btn btn-primary" OnClick="btnSubmitFeedback_Click" />
        <asp:Label ID="lblFeedbackMsg" runat="server" CssClass="text-success" />
      </asp:Panel>

      
      <asp:Panel ID="pnlFeedbackList" runat="server" Visible="false">
        <h3>Student Feedback</h3>
        <asp:Repeater ID="rptFeedback" runat="server">
            <HeaderTemplate>
                <table class="table">
                    <tr>
                        <th>Student</th>
                        <th>Feedback</th>
                        <th>Date</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("StudentName") %></td>
                    <td><%# Eval("FeedbackText") %></td>
                    <td><%# Convert.ToDateTime(Eval("SubmittedAt")).ToString("yyyy-MM-dd HH:mm") %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
      </asp:Panel>

      <hr />

      <h3>Course Materials</h3>
      <asp:Panel ID="pnlUploadMaterials" runat="server" Visible="false">
          <asp:Label runat="server" Text="Upload new material:" /><br />
          <asp:FileUpload ID="fileUploadMaterial" runat="server" />
          <asp:Button ID="btnUploadMaterial" runat="server" Text="Upload" OnClick="btnUploadMaterial_Click" CssClass="btn btn-primary" />
          <asp:Label ID="lblUploadStatus" runat="server" CssClass="text-success" />
      </asp:Panel>
      <asp:Repeater ID="rptMaterials" runat="server">
          <HeaderTemplate>
              <table class="table">
                  <tr>
                      <th>File Name</th>
                      <th>Uploaded On</th>
                      <th>Download</th>
                  </tr>
          </HeaderTemplate>
          <ItemTemplate>
                  <tr>
                      <td><%# Eval("FileName") %></td>
                      <td><%# Eval("UploadedAt", "{0:yyyy-MM-dd}") %></td>
                      <td>
                           <a href='<%# ResolveUrl(Eval("FilePath").ToString()) %>' download='<%# Eval("FileName") %>'>Download</a>
                      </td>
                  </tr>
          </ItemTemplate>
          <FooterTemplate>
              </table>
          </FooterTemplate>
      </asp:Repeater>

      <div class="modal fade" id="quizAddedModal" tabindex="-1" aria-labelledby="quizAddedModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
          <div class="modal-content" style="text-align:center;">
            <div class="modal-header">
              <h5 class="modal-title" id="quizAddedModalLabel">✅ Quiz Added Successfully!</h5>
            </div>
            <div class="modal-body">
              <p>Your new quiz has been added.</p>
              <asp:Button ID="btnBackToCourse" runat="server" Text="Back to Course Details" CssClass="btn btn-primary" OnClick="btnBackToCourse_Click" />
            </div>
          </div>
        </div>
      </div>
     

    </div>
  </section>
</asp:Content>
