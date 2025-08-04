<%@ Page
    Title="Admin Panel"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="AdminDashboard.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-section">
        <div class="main-container">
            <h2>Admin Panel</h2>
            <p>Welcome, Super Admin.</p>

            <!-- Pending Instructor Approvals -->
            <h4>Pending Instructor Approvals</h4>
            <asp:Repeater ID="rptPendingInstructors" runat="server" OnItemCommand="rptPendingInstructors_ItemCommand">
                <HeaderTemplate>
                    <table class="table">
                        <tr>
                            <th>Instructor</th>
                            <th>Email</th>
                            <th>Phone</th>
                            <th>Qualifications</th>
                            <th>Experience</th>
                            <th>Bio</th>
                            <th>Actions</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("Name") %></td>
                        <td><%# Eval("Email") %></td>
                        <td><%# Eval("Phone") %></td>
                        <td><%# Eval("Qualifications") %></td>
                        <td><%# Eval("Experience") %></td>
                        <td><%# Eval("Bio") %></td>
                        <td>
                            <asp:Button runat="server" Text="Approve" CssClass="btn btn-primary btn-sm"
                                CommandName="Approve" CommandArgument='<%# Eval("UserID") %>' />
                            <asp:Button runat="server" Text="Reject" CssClass="btn btn-outline-dark btn-sm"
                                CommandName="Reject" CommandArgument='<%# Eval("UserID") %>' />
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></table></FooterTemplate>
            </asp:Repeater>

            <hr />

            <!-- All Courses -->
            <h4>All Courses</h4>
            <asp:Repeater ID="rptCourses" runat="server" OnItemCommand="rptCourses_ItemCommand">
                <HeaderTemplate>
                    <table class="table">
                        <tr>
                            <th>Course</th>
                            <th>Instructor</th>
                            <th>Actions</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("CourseName") %></td>
                        <td><%# Eval("InstructorName") %></td>
                        <td>
    <asp:HyperLink runat="server" Text="View Details" CssClass="btn btn-link btn-sm"
        NavigateUrl='<%# "~/Pages/CourseDetails.aspx?courseId=" + Eval("CourseID") %>' />
    <asp:Button runat="server" Text="Edit" CssClass="btn btn-primary btn-sm"
        CommandName="Edit" CommandArgument='<%# Eval("CourseID") %>' />
    <asp:Button runat="server" Text="Delete" CssClass="btn btn-outline-dark btn-sm"
        CommandName="Delete" CommandArgument='<%# Eval("CourseID") %>' />
</td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></table></FooterTemplate>
            </asp:Repeater>
            <hr />

            <!-- All Users -->
            <h4>All Users</h4>
            <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                <HeaderTemplate>
                    <table class="table">
                        <tr>
                            <th>Name</th>
                            <th>Role</th>
                            <th>Status</th>
                            <th>Actions</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("Name") %></td>
                        <td><%# Eval("Role") %></td>
                        <td><%# Eval("Status") %></td>
                        <td>
                           <asp:Button runat="server" Text="Suspend" CssClass="btn btn-outline-dark btn-sm"
    CommandName="Suspend" CommandArgument='<%# Eval("UserID") %>'
    Visible='<%# Eval("Role").ToString() != "Admin" && Eval("Status").ToString() == "Active" %>' />

<asp:Button runat="server" Text="Reactivate" CssClass="btn btn-success btn-sm"
    CommandName="Reactivate" CommandArgument='<%# Eval("UserID") %>'
    Visible='<%# Eval("Role").ToString() != "Admin" && Eval("Status").ToString() == "Suspended" %>' />

                            <asp:Button runat="server" Text="Remove" CssClass="btn btn-danger btn-sm"
                                CommandName="Remove" CommandArgument='<%# Eval("UserID") %>'
                                Visible='<%# Eval("Role").ToString() != "Admin" %>' />
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate></table></FooterTemplate>
            </asp:Repeater>
        </div>
    </section>
</asp:Content>
