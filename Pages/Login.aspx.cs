using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            string connStr = System.Web.Configuration.WebConfigurationManager
                .ConnectionStrings["CartierDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        
                        string status = reader["Status"].ToString();
                        if (status == "Suspended")
                        {
                            lblMessage.Text = "❌ Your account has been suspended. Please contact the administrator.";
                            return;
                        }

                        Session["UserID"] = reader["UserID"];
                        Session["Email"] = reader["Email"].ToString();
                        Session["Role"] = reader["Role"].ToString();
                        Session["Name"] = reader["Name"].ToString();

                        string role = reader["Role"].ToString();

                        // Redirect based on role
                        if (role == "Student")
                            Response.Redirect("StudentDashboard.aspx");
                        else if (role == "Admin")
                            Response.Redirect("AdminDashboard.aspx");
                        else if (role == "Instructor")
                            Response.Redirect("InstructorDashboard.aspx");
                        else
                            lblMessage.Text = "❌ Unknown role.";
                    }
                    else
                    {
                        lblMessage.Text = "❌ Invalid email or password.";
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "❌ Error: " + ex.Message;
                }
            }
        }

    }
}
