using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class InstructorDashboard : Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            rptCourses.ItemCommand += rptCourses_ItemCommand;

            if (!IsPostBack)
            {
                if (Session["Name"] != null)
                    lblInstructorName.Text = Session["Name"].ToString();
                else
                    lblInstructorName.Text = "Unknown Instructor";

                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            int instructorId = Convert.ToInt32(Session["UserID"]);
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = @"
                    SELECT c.CourseID, c.CourseName, 
                           (SELECT COUNT(*) FROM Enrollments e WHERE e.CourseID = c.CourseID) AS StudentCount
                    FROM Courses c
                    WHERE c.InstructorID = @InstructorID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@InstructorID", instructorId);

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                rptCourses.DataSource = dt;
                rptCourses.DataBind();
            }
        }

        protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int courseId = Convert.ToInt32(e.CommandArgument);
                DeleteCourseAndDependencies(courseId);
                LoadCourses();
            }
            else if (e.CommandName == "ViewDetails")
            {
                int courseId = Convert.ToInt32(e.CommandArgument);
                Response.Redirect($"~/Pages/CourseDetails.aspx?courseId={courseId}");
            }
        }

        private void DeleteCourseAndDependencies(int courseId)
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                con.Open();
                SqlTransaction txn = con.BeginTransaction();

                try
                {
                    // 1. Delete QuizQuestions
                    string deleteQuizQuestions = @"
                        DELETE FROM QuizQuestions
                        WHERE QuizId IN (SELECT QuizId FROM Quizzes WHERE CourseId = @CourseId)";
                    using (SqlCommand cmd = new SqlCommand(deleteQuizQuestions, con, txn))
                    {
                        cmd.Parameters.AddWithValue("@CourseId", courseId);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Delete Quizzes
                    string deleteQuizzes = "DELETE FROM Quizzes WHERE CourseId = @CourseId";
                    using (SqlCommand cmd = new SqlCommand(deleteQuizzes, con, txn))
                    {
                        cmd.Parameters.AddWithValue("@CourseId", courseId);
                        cmd.ExecuteNonQuery();
                    }

                    // 3. Delete CourseMaterials
                    string deleteMaterials = "DELETE FROM CourseMaterials WHERE CourseId = @CourseId";
                    using (SqlCommand cmd = new SqlCommand(deleteMaterials, con, txn))
                    {
                        cmd.Parameters.AddWithValue("@CourseId", courseId);
                        cmd.ExecuteNonQuery();
                    }

                    // 4. Delete Enrollments
                    string deleteEnrollments = "DELETE FROM Enrollments WHERE CourseId = @CourseId";
                    using (SqlCommand cmd = new SqlCommand(deleteEnrollments, con, txn))
                    {
                        cmd.Parameters.AddWithValue("@CourseId", courseId);
                        cmd.ExecuteNonQuery();
                    }

                    // 5. Delete CourseFeedback
                    string deleteFeedback = "DELETE FROM CourseFeedback WHERE CourseId = @CourseId";
                    using (SqlCommand cmd = new SqlCommand(deleteFeedback, con, txn))
                    {
                        cmd.Parameters.AddWithValue("@CourseId", courseId);
                        cmd.ExecuteNonQuery();
                    }

                    // 6. Delete the Course itself
                    string deleteCourse = "DELETE FROM Courses WHERE CourseId = @CourseId";
                    using (SqlCommand cmd = new SqlCommand(deleteCourse, con, txn))
                    {
                        cmd.Parameters.AddWithValue("@CourseId", courseId);
                        cmd.ExecuteNonQuery();
                    }

                    txn.Commit();
                }
                catch
                {
                    txn.Rollback();
                    throw;
                }
            }
        }
    }
}
