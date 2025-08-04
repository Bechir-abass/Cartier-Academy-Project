using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace CartierAcademy.WebForms.Pages
{
    public partial class ManageQuizzes : System.Web.UI.Page
    {
        protected int CourseID => int.TryParse(Request.QueryString["courseId"], out int id) ? id : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (CourseID == 0)
                {
                    lblMessage.Text = "No course selected!";
                    rptQuizzes.Visible = false;
                    return;
                }
                LoadCourseInfo();
                LoadQuizList();
            }
        }

        private void LoadCourseInfo()
        {
            string connStr = WebConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (var con = new SqlConnection(connStr))
            {
                string query = "SELECT CourseName FROM Courses WHERE CourseID = @CourseID";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseID", CourseID);
                    con.Open();
                    object name = cmd.ExecuteScalar();
                    lblCourseInfo.Text = name != null ? $"Course: <b>{name}</b>" : "Unknown Course";
                }
            }
        }

        private void LoadQuizList()
        {
            string connStr = WebConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (var con = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT QuizNumber, COUNT(*) AS QuestionCount, MIN(CourseID) AS CourseID
                    FROM QuizQuestions
                    WHERE CourseID = @CourseID
                    GROUP BY QuizNumber
                    ORDER BY QuizNumber ASC";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseID", CourseID);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    rptQuizzes.DataSource = dt;
                    rptQuizzes.DataBind();
                }
            }
        }
    }
}
