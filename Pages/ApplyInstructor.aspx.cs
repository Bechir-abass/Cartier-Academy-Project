using System;
using System.Data.SqlClient;
using System.Configuration;

namespace CartierAcademy.WebForms.Pages
{
    public partial class ApplyInstructor : System.Web.UI.Page
    {
        protected void btnApply_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string qualifications = txtQualifications.Text.Trim();
            string experience = txtExperience.Text.Trim();
            string bio = txtBio.Text.Trim();

            // Basic validation
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(qualifications) || string.IsNullOrEmpty(experience) ||
                string.IsNullOrEmpty(bio))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please fill in all fields.";
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO Users 
                (Name, Email, Password, Role, Status, Phone, Qualifications, Experience, Bio) 
                VALUES 
                (@Name, @Email, @Password, 'Instructor', 'Pending', @Phone, @Qualifications, @Experience, @Bio)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Qualifications", qualifications);
                    cmd.Parameters.AddWithValue("@Experience", experience);
                    cmd.Parameters.AddWithValue("@Bio", bio);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "Application submitted! An admin will review your request.";
            txtName.Text = txtEmail.Text = txtPassword.Text = txtPhone.Text =
                txtQualifications.Text = txtExperience.Text = txtBio.Text = "";
        }
    }
}
