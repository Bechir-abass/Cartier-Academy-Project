<%@ Page 
    Title="Quiz"
    MasterPageFile="~/MasterPages/Site.master" 
    Language="C#" 
    AutoEventWireup="true" 
    CodeBehind="Quiz.aspx.cs" 
    Inherits="CartierAcademy.WebForms.Pages.Quiz" 
    UnobtrusiveValidationMode="None" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <section class="page-section">
    <div class="main-container" style="max-width: 800px; margin: auto;">
      <asp:Label ID="lblQuizTitle" runat="server" Font-Bold="true" Font-Size="Large" />
      <asp:Literal ID="litQuizDesc" runat="server" Visible="false" />
      <br /><br />

      <asp:Panel ID="pnlQuiz" runat="server">
        <asp:Repeater ID="rptQuestions" runat="server" OnItemDataBound="rptQuestions_ItemDataBound">
          <ItemTemplate>
            <div class="quiz-question-block" style="margin-bottom: 32px;">
              <b>Q<%# Container.ItemIndex + 1 %>:</b>
              <span><%# Eval("Question") %></span>
              <asp:HiddenField ID="hfQuestionId" runat="server" Value='<%# Eval("QuestionID") %>' />
              <asp:HiddenField ID="hfCorrectOption" runat="server" Value='<%# Eval("CorrectOption") %>' />
              <br />
              <asp:RadioButtonList 
                ID="rblOptions" 
                runat="server" 
                RepeatDirection="Vertical"
                CssClass="quiz-options">
              </asp:RadioButtonList>
              <asp:Label ID="lblCorrectAnswer" runat="server" EnableViewState="false" Visible="false" />
            </div>
          </ItemTemplate>
        </asp:Repeater>
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
        <asp:Button ID="btnBackToCourse" runat="server" Text="Back to Course Details" CssClass="btn btn-secondary" OnClick="btnBackToCourse_Click" Visible="false" style="margin-left:15px;" />
        <br /><br />
        <asp:Label ID="lblResult" runat="server" Font-Bold="true" Font-Size="Large" />
      </asp:Panel>
    </div>
  </section>
</asp:Content>
