using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class ManageQuizQuestions : System.Web.UI.Page
    {
        protected int QuizId => int.TryParse(Request.QueryString["quizId"], out var id) ? id : 0;
        private string ConnStr => ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;

        [Serializable]
        public class TempQuestion
        {
            public string Question { get; set; }
            public string Option1 { get; set; }
            public string Option2 { get; set; }
            public string Option3 { get; set; }
            public string Option4 { get; set; }
            public string CorrectOption { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (QuizId == 0)
                {
                    lblQuestionMsg.Text = "Quiz not specified!";
                    pnlAddQuestion.Visible = false;
                    return;
                }
                LoadQuizTitle();
                BindQuestions();
                BindTempQuestions();
            }
        }

        private void LoadQuizTitle()
        {
            using (var con = new SqlConnection(ConnStr))
            {
                var cmd = new SqlCommand("SELECT QuizTitle FROM Quizzes WHERE QuizId = @QuizId", con);
                cmd.Parameters.AddWithValue("@QuizId", QuizId);
                con.Open();
                var title = cmd.ExecuteScalar();
                lblQuizTitle.Text = title != null ? $"Quiz: {title}" : "(Quiz Not Found)";
            }
        }

        // Bind DB-saved questions (already committed)
        private void BindQuestions()
        {
            using (var con = new SqlConnection(ConnStr))
            {
                var cmd = new SqlCommand(
                    @"SELECT QuestionId, Question AS QuestionText, Option1, Option2, Option3, Option4, CorrectOption 
                      FROM QuizQuestions WHERE QuizId = @QuizId ORDER BY QuestionId ASC", con);
                cmd.Parameters.AddWithValue("@QuizId", QuizId);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                rptQuestions.DataSource = dt;
                rptQuestions.DataBind();
            }
        }

        // Show session-based (unsaved) questions
        private void BindTempQuestions()
        {
            var tempQuestions = Session["TempQuestions"] as List<TempQuestion> ?? new List<TempQuestion>();
            gvTempQuestions.DataSource = tempQuestions;
            gvTempQuestions.DataBind();
            btnSubmitAll.Visible = tempQuestions.Count > 0;
            pnlTempQuestions.Visible = tempQuestions.Count > 0;
        }

        protected void btnAddQuestion_Click(object sender, EventArgs e)
        {
            string qText = txtQuestionText.Text.Trim();
            string opt1 = txtOption1.Text.Trim();
            string opt2 = txtOption2.Text.Trim();
            string opt3 = txtOption3.Text.Trim();
            string opt4 = txtOption4.Text.Trim();
            string correct = "";

            if (ddlCorrectOption.SelectedValue == "1")
                correct = opt1;
            else if (ddlCorrectOption.SelectedValue == "2")
                correct = opt2;
            else if (ddlCorrectOption.SelectedValue == "3")
                correct = opt3;
            else if (ddlCorrectOption.SelectedValue == "4")
                correct = opt4;

            if (string.IsNullOrWhiteSpace(qText) || string.IsNullOrWhiteSpace(opt1) || string.IsNullOrWhiteSpace(opt2)
                || string.IsNullOrWhiteSpace(opt3) || string.IsNullOrWhiteSpace(opt4))
            {
                lblQuestionMsg.Text = "Please fill in all fields.";
                return;
            }

            // Add to session
            var tempQuestions = Session["TempQuestions"] as List<TempQuestion> ?? new List<TempQuestion>();
            tempQuestions.Add(new TempQuestion
            {
                Question = qText,
                Option1 = opt1,
                Option2 = opt2,
                Option3 = opt3,
                Option4 = opt4,
                CorrectOption = correct
            });
            Session["TempQuestions"] = tempQuestions;

            txtQuestionText.Text = "";
            txtOption1.Text = "";
            txtOption2.Text = "";
            txtOption3.Text = "";
            txtOption4.Text = "";
            ddlCorrectOption.SelectedIndex = 0;

            lblQuestionMsg.Text = "Question added!";
            BindTempQuestions();
        }

        // Remove a temp question before submit
        protected void gvTempQuestions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveTemp")
            {
                // Find row index
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                var tempQuestions = Session["TempQuestions"] as List<TempQuestion> ?? new List<TempQuestion>();
                if (rowIndex >= 0 && rowIndex < tempQuestions.Count)
                    tempQuestions.RemoveAt(rowIndex);
                Session["TempQuestions"] = tempQuestions;
                BindTempQuestions();
            }
        }

        // Final submit - commit all session questions to DB
        protected void btnSubmitAll_Click(object sender, EventArgs e)
        {
            var tempQuestions = Session["TempQuestions"] as List<TempQuestion>;
            if (tempQuestions == null || tempQuestions.Count == 0)
            {
                lblQuestionMsg.Text = "No questions to submit.";
                return;
            }
            int courseId = GetCourseIdForQuiz(QuizId);
            int quizNumber = GetQuizNumberForQuiz(QuizId);
            if (courseId == 0 || quizNumber == 0)
            {
                lblQuestionMsg.Text = "Could not find CourseID or QuizNumber for this Quiz.";
                return;
            }

            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();
                foreach (var q in tempQuestions)
                {
                    var cmd = new SqlCommand(
                        @"INSERT INTO QuizQuestions (CourseID, QuizId, QuizNumber, Question, Option1, Option2, Option3, Option4, CorrectOption)
                          VALUES (@CourseID, @QuizId, @QuizNumber, @Question, @O1, @O2, @O3, @O4, @Correct)", con);

                    cmd.Parameters.AddWithValue("@CourseID", courseId);
                    cmd.Parameters.AddWithValue("@QuizId", QuizId);
                    cmd.Parameters.AddWithValue("@QuizNumber", quizNumber);
                    cmd.Parameters.AddWithValue("@Question", q.Question);
                    cmd.Parameters.AddWithValue("@O1", q.Option1);
                    cmd.Parameters.AddWithValue("@O2", q.Option2);
                    cmd.Parameters.AddWithValue("@O3", q.Option3);
                    cmd.Parameters.AddWithValue("@O4", q.Option4);
                    cmd.Parameters.AddWithValue("@Correct", q.CorrectOption);

                    cmd.ExecuteNonQuery();
                }
            }
            // Clear temp
            Session["TempQuestions"] = null;
            BindTempQuestions(); // Hide table
            BindQuestions(); // Refresh DB-saved questions

            // Show success modal
            ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal", "$('#quizAddedModal').modal('show');", true);
        }

        // DB helpers
        private int GetCourseIdForQuiz(int quizId)
        {
            using (var con = new SqlConnection(ConnStr))
            {
                var cmd = new SqlCommand("SELECT CourseId FROM Quizzes WHERE QuizId = @QuizId", con);
                cmd.Parameters.AddWithValue("@QuizId", quizId);
                con.Open();
                var obj = cmd.ExecuteScalar();
                return obj != null ? Convert.ToInt32(obj) : 0;
            }
        }
        private int GetQuizNumberForQuiz(int quizId)
        {
            using (var con = new SqlConnection(ConnStr))
            {
                var cmd = new SqlCommand("SELECT QuizNumber FROM Quizzes WHERE QuizId = @QuizId", con);
                cmd.Parameters.AddWithValue("@QuizId", quizId);
                con.Open();
                var obj = cmd.ExecuteScalar();
                return obj != null ? Convert.ToInt32(obj) : 0;
            }
        }

        // Delete already-saved questions
        protected void rptQuestions_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteQuestion")
            {
                int questionId = Convert.ToInt32(e.CommandArgument);
                using (var con = new SqlConnection(ConnStr))
                {
                    var cmd = new SqlCommand("DELETE FROM QuizQuestions WHERE QuestionId = @QuestionId", con);
                    cmd.Parameters.AddWithValue("@QuestionId", questionId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                lblQuestionMsg.Text = "Question deleted.";
                BindQuestions();
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            rptQuestions.ItemCommand += rptQuestions_ItemCommand;
            gvTempQuestions.RowCommand += gvTempQuestions_RowCommand;
        }

        // This is for the modal's back-to-course button
        protected void btnBackToCourse_Click(object sender, EventArgs e)
        {
            int courseId = GetCourseIdForQuiz(QuizId);
            Response.Redirect("~/Pages/CourseDetails.aspx?courseId=" + courseId);
        }
    }
}
