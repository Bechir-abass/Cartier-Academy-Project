using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPendingInstructors();
                BindCourses();
                BindUsers();
            }
        }

        // Pending instructors approve/reject
        protected void rptPendingInstructors_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                con.Open();
                if (e.CommandName == "Approve")
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE Users SET Status='Active' WHERE UserID=@UserID", con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (e.CommandName == "Reject")
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE UserID=@UserID", con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            BindPendingInstructors();
            BindUsers();
        }

        // Courses edit/delete
        protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int courseId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Delete")
            {
                DeleteCourseAndDependencies(courseId);
                BindCourses();
            }
            else if (e.CommandName == "Edit")
            {
                Response.Redirect($"EditCourse.aspx?courseId={courseId}");
            }
            else if (e.CommandName == "ViewDetails")
            {
                Response.Redirect($"CourseDetails.aspx?courseId={courseId}");
            }
        }

        // Users suspend/remove
        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                con.Open();
                if (e.CommandName == "Suspend")
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE Users SET Status='Suspended' WHERE UserID=@UserID AND Role <> 'Admin'", con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (e.CommandName == "Reactivate")
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE Users SET Status='Active' WHERE UserID=@UserID AND Role <> 'Admin'", con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (e.CommandName == "Remove")
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE UserID=@UserID AND Role <> 'Admin'", con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            BindUsers();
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

        private void BindPendingInstructors()
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "SELECT * FROM Users WHERE Role='Instructor' AND Status='Pending'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(dr);
                        rptPendingInstructors.DataSource = dt;
                        rptPendingInstructors.DataBind();
                    }
                }
            }
        }

        private void BindCourses()
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = @"SELECT c.CourseID, c.CourseName, ISNULL(u.Name,'Instructor') as InstructorName
                                 FROM Courses c
                                 LEFT JOIN Users u ON c.InstructorID = u.UserID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(dr);
                        rptCourses.DataSource = dt;
                        rptCourses.DataBind();
                    }
                }
            }
        }

        private void BindUsers()
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "SELECT UserID, Name, Role, Status FROM Users";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(dr);
                        rptUsers.DataSource = dt;
                        rptUsers.DataBind();
                    }
                }
            }
        }
    }
}
