<%@ Page 
    Title="Course Info"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="CourseInfo.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.CourseInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-section">
        <div class="main-container" style="max-width:700px; margin:auto;">
            <h2>
                <asp:Literal ID="litCourseTitle" runat="server" />
            </h2>
            <p class="text-muted" style="margin-bottom: 8px;">
                <asp:Literal ID="litCourseMeta" runat="server" />
            </p>
            <div style="margin-bottom: 20px;">
                <asp:Literal ID="litCourseDesc" runat="server" />
            </div>
            
            <asp:Button 
                ID="btnEnroll" 
                runat="server" 
                Text="Enroll" 
                CssClass="btn btn-secondary"
                OnClick="btnEnroll_Click" 
            />
            <asp:Label ID="lblMessage" runat="server" CssClass="text-success" style="margin-left:10px;" />
        </div>
    </section>
</asp:Content>
