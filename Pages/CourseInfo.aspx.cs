using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class CourseInfo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int courseId = 0;
                int.TryParse(Request.QueryString["courseId"], out courseId);

                
                litCourseTitle.Text = "Introduction to ASP.NET";
                litCourseMeta.Text = "Instructor: John Doe | Category: Web Development | Beginner | 1 July 2025";
                litCourseDesc.Text = "Learn the basics of ASP.NET web development.";

              
            }
        }


        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            int courseId = 0;
            int.TryParse(Request.QueryString["courseId"], out courseId);

            // Make sure user is logged in and has a session
            if (Session["UserId"] == null)
            {
                // Redirect to login or show message
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if already enrolled
                string checkSql = "SELECT COUNT(*) FROM Enrollments WHERE UserId = @UserId AND CourseId = @CourseId";
                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserId", userId);
                    checkCmd.Parameters.AddWithValue("@CourseId", courseId);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        // Insert into Enrollments table (only the columns that exist!)
                        string enrollSql = "INSERT INTO Enrollments (UserId, CourseId, Progress, Nextquiz) VALUES (@UserId, @CourseId, 0, NULL)";
                        using (SqlCommand enrollCmd = new SqlCommand(enrollSql, conn))
                        {
                            enrollCmd.Parameters.AddWithValue("@UserId", userId);
                            enrollCmd.Parameters.AddWithValue("@CourseId", courseId);
                            enrollCmd.ExecuteNonQuery();
                        }
                        // Redirect or show success
                        Response.Redirect("CourseDetails.aspx?courseId=" + courseId + "&enrolled=1");
                    }
                    else
                    {
                        // Already enrolled
                        Response.Redirect("CourseDetails.aspx?courseId=" + courseId + "&alreadyEnrolled=1");
                    }
                }
            }
        }

    }
}
