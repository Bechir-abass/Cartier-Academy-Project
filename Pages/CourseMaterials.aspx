<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CourseMaterials.aspx.cs" Inherits="CartierAcademy.WebForms.Pages.CourseMaterials" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Manage Course Materials</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Upload Course Material</h2>
        <asp:DropDownList 
    ID="ddlCourses" 
    runat="server" 
    AutoPostBack="true" 
    OnSelectedIndexChanged="ddlCourses_SelectedIndexChanged" />
        <asp:FileUpload ID="fuMaterial" runat="server" />
        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" /><br /><br />

        <asp:Label ID="lblMessage" runat="server" ForeColor="Green" /><br />

        <h3>Existing Materials</h3>
        <asp:GridView ID="gvMaterials" runat="server" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="FileName" HeaderText="File Name" />
                <asp:BoundField DataField="UploadedAt" HeaderText="Uploaded At" DataFormatString="{0:g}" />
                <asp:TemplateField HeaderText="Download">
                    <ItemTemplate>
                        <a href='<%# Eval("FilePath") %>' target="_blank">Download</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
