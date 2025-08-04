using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class CourseDetails : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            int courseId = GetCourseIdFromQuery();
            if (courseId == 0)
            {
                Response.Write("<h3>Error: CourseId missing from query string.</h3>");
                Response.End();
                return;
            }
            if (!IsPostBack)
            {
                BindCourseDetails();
                BindMaterials();
                btnEnroll.Visible = true;

                bool isInstructor = IsCurrentUserCourseInstructor();
                bool isStudent = IsCurrentUserStudent();
                bool isEnrolled = IsCurrentUserEnrolled();

                
                if (isInstructor)
                {
                    pnlQuizzes.Visible = true;
                    pnlStudentQuizzes.Visible = false;
                    pnlUploadMaterials.Visible = true;
                    lnkEditCourse.Visible = true;
                    btnDeleteCourse.Visible = true;
                    pnlFeedbackList.Visible = true;
                    pnlStudentFeedback.Visible = false;
                    btnEnroll.Visible = false;

                    BindQuizzes();
                    BindFeedbackList();

                    if (Request.QueryString["quizAdded"] == "1")
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "ShowQuizModal",
                            "$('#quizAddedModal').modal('show');", true);
                    }
                }
                
                else if (isStudent && isEnrolled)
                {
                    pnlQuizzes.Visible = false;
                    pnlStudentQuizzes.Visible = true;
                    pnlUploadMaterials.Visible = false;
                    lnkEditCourse.Visible = false;
                    btnDeleteCourse.Visible = false;
                    pnlStudentFeedback.Visible = true;
                    pnlFeedbackList.Visible = false;
                    btnEnroll.Visible = false;

                    BindStudentQuizList();
                }
                
                else
                {
                    pnlQuizzes.Visible = false;
                    pnlStudentQuizzes.Visible = false;
                    pnlUploadMaterials.Visible = false;
                    lnkEditCourse.Visible = false;
                    btnDeleteCourse.Visible = false;
                    pnlStudentFeedback.Visible = false;
                    pnlFeedbackList.Visible = false;

                    
                    btnEnroll.Visible = (isStudent && !isEnrolled);
                }

               
                if (lnkEditCourse != null)
                    lnkEditCourse.NavigateUrl = "~/Pages/EditCourse.aspx?courseId=" + courseId;
            }

        }

        protected void btnAddQuizPage_Click(object sender, EventArgs e)
        {
            int courseId = GetCourseIdFromQuery();
            Response.Redirect("~/Pages/CreateQuiz.aspx?courseId=" + courseId);
        }

        protected void btnBackToCourse_Click(object sender, EventArgs e)
        {
            int courseId = GetCourseIdFromQuery();
            Response.Redirect("~/Pages/CourseDetails.aspx?courseId=" + courseId);
        }

        protected void rptQuizzes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteQuiz")
            {
                int quizId = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection con = new SqlConnection(ConnStr))
                {
                    string q1 = "DELETE FROM QuizQuestions WHERE QuizId = @QuizId";
                    using (SqlCommand cmd1 = new SqlCommand(q1, con))
                    {
                        cmd1.Parameters.AddWithValue("@QuizId", quizId);
                        con.Open();
                        cmd1.ExecuteNonQuery();
                        con.Close();
                    }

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

        private void BindStudentQuizList()
        {
            int courseId = GetCourseIdFromQuery();
            int userId = GetCurrentUserId();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = @"
                    SELECT 
                        q.QuizId,
                        q.QuizTitle,
                        q.CreatedAt,
                        (SELECT COUNT(*) FROM QuizQuestions qq WHERE qq.QuizId = q.QuizId) AS QuestionCount,
                        q.CourseId,
                        NULL AS StudentScore
                    FROM Quizzes q
                    WHERE q.CourseId = @CourseId
                    ORDER BY q.CreatedAt DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    con.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        dt.Load(dr);
                        rptStudentQuizzes.DataSource = dt;
                        rptStudentQuizzes.DataBind();
                    }
                }
            }
        }

        protected void btnSubmitFeedback_Click(object sender, EventArgs e)
        {
            int courseId = GetCourseIdFromQuery();
            int userId = GetCurrentUserId();
            string feedback = txtFeedback.Text.Trim();

            if (userId == 0 || courseId == 0 || string.IsNullOrWhiteSpace(feedback))
            {
                lblFeedbackMsg.Text = "Please enter your feedback.";
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = @"INSERT INTO CourseFeedback (CourseId, UserId, FeedbackText, SubmittedAt)
                                 VALUES (@CourseId, @UserId, @FeedbackText, GETDATE())";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@FeedbackText", feedback);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            lblFeedbackMsg.Text = "Thank you for your feedback!";
            txtFeedback.Text = "";
        }

        private void BindFeedbackList()
        {
            int courseId = GetCourseIdFromQuery();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = @"
                    SELECT u.Name AS StudentName, f.FeedbackText, f.SubmittedAt
                    FROM CourseFeedback f
                    INNER JOIN Users u ON f.UserId = u.UserId
                    WHERE f.CourseId = @CourseId
                    ORDER BY f.SubmittedAt DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    con.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        dt.Load(dr);
                        rptFeedback.DataSource = dt;
                        rptFeedback.DataBind();
                    }
                }
            }
        }

        private void BindCourseDetails()
        {
            int courseId = GetCourseIdFromQuery();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "SELECT CourseName, Description, InstructorID, Category, Level, StartDate, EndDate, Price FROM Courses WHERE CourseID = @CourseID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseID", courseId);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            if (litCourseTitle != null) litCourseTitle.Text = dr["CourseName"].ToString();
                            if (litCourseDesc != null) litCourseDesc.Text = dr["Description"].ToString();

                            string instructorId = dr["InstructorID"] != DBNull.Value ? dr["InstructorID"].ToString() : "-";
                            string category = dr["Category"] != DBNull.Value ? dr["Category"].ToString() : "-";
                            string level = dr["Level"] != DBNull.Value ? dr["Level"].ToString() : "-";
                            string price = dr["Price"] != DBNull.Value ? $"RM {dr["Price"]}" : "-";

                            string startDate = "-";
                            string endDate = "-";
                            if (dr["StartDate"] != DBNull.Value)
                                startDate = Convert.ToDateTime(dr["StartDate"]).ToShortDateString();
                            if (dr["EndDate"] != DBNull.Value)
                                endDate = Convert.ToDateTime(dr["EndDate"]).ToShortDateString();

                            if (litCourseMeta != null)
                            {
                                litCourseMeta.Text = $"Instructor ID: {instructorId} | Category: {category} | Level: {level} | Dates: {startDate} to {endDate} | Price: {price}";
                            }
                        }
                        else
                        {
                            if (litCourseTitle != null) litCourseTitle.Text = "Course not found.";
                        }
                    }
                }
            }
        }

        private void BindMaterials()
        {
            int courseId = GetCourseIdFromQuery();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "SELECT FileName, FilePath, UploadedAt FROM CourseMaterials WHERE CourseID = @CourseID ORDER BY UploadedAt DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseID", courseId);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(dr);
                        rptMaterials.DataSource = dt;
                        rptMaterials.DataBind();
                    }
                }
            }
        }

        protected void btnUploadMaterial_Click(object sender, EventArgs e)
        {
            lblUploadStatus.Text = "";
            if (!IsCurrentUserCourseInstructor())
            {
                lblUploadStatus.Text = "Only the instructor can upload materials for this course.";
                return;
            }
            if (fileUploadMaterial.HasFile)
            {
                int courseId = GetCourseIdFromQuery();
                string fileName = Path.GetFileName(fileUploadMaterial.FileName);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
                string relativePath = "~/UploadedMaterials/" + uniqueFileName;
                string savePath = Server.MapPath(relativePath);

                string folderPath = Server.MapPath("~/UploadedMaterials/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                fileUploadMaterial.SaveAs(savePath);

                using (SqlConnection con = new SqlConnection(ConnStr))
                {
                    string query = @"INSERT INTO CourseMaterials 
                    (CourseID, FileName, FilePath, UploadedAt)
                    VALUES (@CourseID, @FileName, @FilePath, GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CourseID", courseId);
                        cmd.Parameters.AddWithValue("@FileName", fileName);
                        cmd.Parameters.AddWithValue("@FilePath", relativePath);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblUploadStatus.Text = "File uploaded successfully.";
                BindMaterials();
            }
            else
            {
                lblUploadStatus.Text = "Please select a file to upload.";
            }
        }

        protected void btnDeleteCourse_Click(object sender, EventArgs e)
        {
            int courseId = GetCourseIdFromQuery();
            if (courseId == 0) return;

            DeleteCourseAndDependencies(courseId);

            Response.Redirect("~/Pages/InstructorDashboard.aspx");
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

        private int GetCourseIdFromQuery()
        {
            int courseId = 0;
            int.TryParse(Request.QueryString["courseId"], out courseId);
            return courseId;
        }

        private int GetCurrentUserId()
        {
            return (Session["UserId"] != null) ? Convert.ToInt32(Session["UserId"]) : 0;
        }

        private bool IsCurrentUserCourseInstructor()
        {
            int courseId = GetCourseIdFromQuery();
            int currentUserId = GetCurrentUserId();
            bool isInstructor = false;

            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "SELECT InstructorID FROM Courses WHERE CourseID = @CourseID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseID", courseId);
                    con.Open();
                    object instructorIdObj = cmd.ExecuteScalar();
                    if (instructorIdObj != null && instructorIdObj != DBNull.Value)
                    {
                        int instructorId = Convert.ToInt32(instructorIdObj);
                        isInstructor = (instructorId == currentUserId);
                    }
                }
            }
            return isInstructor;
        }

        private bool IsCurrentUserStudent()
        {
            return (Session["Role"] != null && Session["Role"].ToString().ToLower() == "student");
        }

        private bool IsCurrentUserEnrolled()
        {
            int courseId = GetCourseIdFromQuery();
            int userId = GetCurrentUserId();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "SELECT COUNT(*) FROM Enrollments WHERE UserID = @UserID AND CourseID = @CourseID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@CourseID", courseId);
                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            int courseId = GetCourseIdFromQuery();
            int userId = GetCurrentUserId();
            if (userId == 0 || courseId == 0)
            {
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = "INSERT INTO Enrollments (UserId, CourseId, EnrollDate) VALUES (@UserId, @CourseId, GETDATE())";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect(Request.RawUrl);
        }
    }
}
