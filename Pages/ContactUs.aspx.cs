using System;
using System.Web.UI;

namespace CartierAcademy.WebForms.Pages
{
    public partial class ContactUs : System.Web.UI.Page
    {
        protected void btnSendContact_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                lblContactMsg.Text = "<span style='color: #c00'>Please fill in all fields.</span>";
                return;
            }
            lblContactMsg.Text = "Thank you for contacting us! We’ll get back to you soon.";
            txtName.Text = "";
            txtEmail.Text = "";
            txtMessage.Text = "";
        }
    }
}
