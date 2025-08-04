using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace CartierAcademy.WebForms.Pages
{
    public partial class StudentDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEnrolledCourses();
                LoadRecentActivity();
            }
        }

     
        private void LoadEnrolledCourses()
        {
            string connStr = WebConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT 
                        c.CourseName,
                        e.Progress,
                        '/Pages/CourseDetails.aspx?courseId=' + CAST(c.CourseID AS VARCHAR) AS DetailsLink
                    FROM Enrollments e
                    INNER JOIN Courses c ON e.CourseID = c.CourseID
                    WHERE e.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        rptEnrolledCourses.DataSource = dt;
                        rptEnrolledCourses.DataBind();
                    }
                }
            }
        }

        private void LoadRecentActivity()
        {
            string connStr = WebConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            int userId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT TOP 5 
                        ActivityText 
                    FROM UserActivity
                    WHERE UserID = @UserID
                    ORDER BY ActivityDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        rptActivity.DataSource = dt;
                        rptActivity.DataBind();
                    }
                }
            }
        }

        
        protected void LogActivity(int userId, string type, string text)
        {
            string connStr = WebConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO UserActivity (UserID, ActivityType, ActivityText) VALUES (@uid, @type, @text)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@text", text);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
