using System;
using System.Configuration;
using System.Data.SqlClient;

namespace CartierAcademy.WebForms.Pages
{
    public partial class ProfileSettings : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
        private int UserId => (Session["UserId"] != null) ? Convert.ToInt32(Session["UserId"]) : 0;
        private string UserRole => (Session["UserRole"] ?? "").ToString();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && UserId > 0)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            using (var con = new SqlConnection(ConnStr))
            {
                string sql = "SELECT Name, Email FROM Users WHERE UserId = @UserId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", UserId);
                    con.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtName.Text = dr["Name"].ToString();
                            txtEmail.Text = dr["Email"].ToString();
                        }
                    }
                }
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            using (var con = new SqlConnection(ConnStr))
            {
                string sql = "UPDATE Users SET Name = @Name, Email = @Email WHERE UserId = @UserId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@UserId", UserId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMsg.Text = "Profile updated successfully.";
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (newPassword != confirmPassword)
            {
                lblMsg.Text = "<span style='color:#c00'>Passwords do not match.</span>";
                return;
            }

            using (var con = new SqlConnection(ConnStr))
            {
                string sql = "SELECT Password FROM Users WHERE UserId = @UserId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", UserId);
                    con.Open();
                    var oldPass = cmd.ExecuteScalar()?.ToString();
                    if (oldPass != currentPassword)
                    {
                        lblMsg.Text = "<span style='color:#c00'>Current password is incorrect.</span>";
                        return;
                    }
                }

                // Update password
                string updateSql = "UPDATE Users SET Password = @Password WHERE UserId = @UserId";
                using (var cmd2 = new SqlCommand(updateSql, con))
                {
                    cmd2.Parameters.AddWithValue("@Password", newPassword);
                    cmd2.Parameters.AddWithValue("@UserId", UserId);
                    cmd2.ExecuteNonQuery();
                }
            }
            lblMsg.Text = "Password changed successfully.";
        }

        protected void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            using (var con = new SqlConnection(ConnStr))
            {
                string sql = "DELETE FROM Users WHERE UserId = @UserId";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", UserId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            // End session and redirect to home/login
            Session.Clear();
            Response.Redirect("~/Pages/Home.aspx");
        }
    }
}
