using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace CartierAcademy.WebForms.Pages
{
    public partial class CourseQuizzes : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCourseTitle();
                BindQuizzes();
            }
        }

        private int GetCourseIdFromQuery()
        {
            int courseId = 0;
            int.TryParse(Request.QueryString["courseId"], out courseId);
            return courseId;
        }

        private void LoadCourseTitle()
        {
            int courseId = GetCourseIdFromQuery();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "SELECT CourseName FROM Courses WHERE CourseID = @CourseID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseID", courseId);
                    con.Open();
                    var title = cmd.ExecuteScalar();
                    lblCourseTitle.Text = title != null ? title.ToString() : "(Unknown Course)";
                }
            }
        }

        private void BindQuizzes()
        {
            int courseId = GetCourseIdFromQuery();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = @"
                    SELECT q.QuizId, q.QuizTitle, q.CreatedAt,
                        (SELECT COUNT(*) FROM QuizQuestions qq WHERE qq.QuizId = q.QuizId) AS QuestionCount
                    FROM Quizzes q
                    WHERE q.CourseId = @CourseId
                    ORDER BY q.CreatedAt DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    rptQuizzes.DataSource = dt;
                    rptQuizzes.DataBind();
                }
            }
        }

        protected void btnAddQuiz_Click(object sender, EventArgs e)
        {
            int courseId = GetCourseIdFromQuery();
            string title = txtQuizTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                lblQuizMsg.Text = "Quiz title cannot be empty.";
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "INSERT INTO Quizzes (CourseId, QuizTitle, CreatedAt) VALUES (@CourseId, @QuizTitle, GETDATE())";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.Parameters.AddWithValue("@QuizTitle", title);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            txtQuizTitle.Text = "";
            lblQuizMsg.Text = "Quiz added!";
            BindQuizzes();
        }

        protected void rptQuizzes_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteQuiz")
            {
                int quizId = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection con = new SqlConnection(ConnStr))
                {
                    // Delete questions first
                    string q1 = "DELETE FROM QuizQuestions WHERE QuizId = @QuizId";
                    using (SqlCommand cmd1 = new SqlCommand(q1, con))
                    {
                        cmd1.Parameters.AddWithValue("@QuizId", quizId);
                        con.Open();
                        cmd1.ExecuteNonQuery();
                        con.Close();
                    }

                    // Then delete quiz itself
                    string q2 = "DELETE FROM Quizzes WHERE QuizId = @QuizId";
                    using (SqlCommand cmd2 = new SqlCommand(q2, con))
                    {
                        cmd2.Parameters.AddWithValue("@QuizId", quizId);
                        con.Open();
                        cmd2.ExecuteNonQuery();
                        con.Close();
                    }
                }
                BindQuizzes();
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            rptQuizzes.ItemCommand += rptQuizzes_ItemCommand;
        }
    }
}
