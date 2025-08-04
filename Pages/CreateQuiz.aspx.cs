using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace CartierAcademy.WebForms.Pages
{
    public class QuizQuestionDraft
    {
        public string Question { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectOption { get; set; }
    }

    public partial class CreateQuiz : System.Web.UI.Page
    {
        protected int CourseID
        {
            get
            {
                int id;
                int.TryParse(Request.QueryString["courseId"], out id);
                return id;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (CourseID == 0)
                {
                    lblMessage.Text = "Invalid Course!";
                    btnAddQuestion.Enabled = false;
                    btnSubmitAll.Enabled = false;
                    return;
                }
                LoadCourseTitle();
                BindDraftQuestions();
                lblQuizCreated.Text = ""; // Reset modal trigger on initial load
            }
        }

        private void ClearForm()
        {
            txtQuestion.Text = "";
            txtOptionA.Text = "";
            txtOptionB.Text = "";
            txtOptionC.Text = "";
            txtOptionD.Text = "";
            ddlCorrect.SelectedIndex = 0;
        }

        private void LoadCourseTitle()
        {
            string connStr = WebConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (var con = new SqlConnection(connStr))
            {
                string query = "SELECT CourseName FROM Courses WHERE CourseID = @CourseID";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CourseID", CourseID);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    lblCourseTitle.Text = result != null ? "Course: " + result.ToString() : "Unknown Course";
                }
            }
        }

        protected void btnAddQuestion_Click(object sender, EventArgs e)
        {
            List<QuizQuestionDraft> questionList;
            if (Session["DraftQuestions"] == null)
                questionList = new List<QuizQuestionDraft>();
            else
                questionList = (List<QuizQuestionDraft>)Session["DraftQuestions"];

            // Find the actual correct answer text based on selection
            string correctOptionValue = ddlCorrect.SelectedValue;
            string correctOptionText = "";

            switch (correctOptionValue)
            {
                case "1": correctOptionText = txtOptionA.Text; break;
                case "2": correctOptionText = txtOptionB.Text; break;
                case "3": correctOptionText = txtOptionC.Text; break;
                case "4": correctOptionText = txtOptionD.Text; break;
            }

            // Editing an existing draft
            if (ViewState["EditDraftIndex"] != null)
            {
                int editIndex = (int)ViewState["EditDraftIndex"];
                questionList[editIndex] = new QuizQuestionDraft
                {
                    Question = txtQuestion.Text,
                    OptionA = txtOptionA.Text,
                    OptionB = txtOptionB.Text,
                    OptionC = txtOptionC.Text,
                    OptionD = txtOptionD.Text,
                    CorrectOption = correctOptionText
                };
                ViewState["EditDraftIndex"] = null;
                lblMessage.Text = "Draft question updated!";
            }
            else
            {
                // Add new
                var q = new QuizQuestionDraft
                {
                    Question = txtQuestion.Text,
                    OptionA = txtOptionA.Text,
                    OptionB = txtOptionB.Text,
                    OptionC = txtOptionC.Text,
                    OptionD = txtOptionD.Text,
                    CorrectOption = correctOptionText
                };
                questionList.Add(q);
                lblMessage.Text = "Draft question added!";
            }

            Session["DraftQuestions"] = questionList;
            BindDraftQuestions();
            ClearForm();
        }


        private void BindDraftQuestions()
        {
            var draftList = Session["DraftQuestions"] as List<QuizQuestionDraft>;
            rptQuestions.DataSource = draftList;
            rptQuestions.DataBind();
        }

        protected void rptQuestions_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            var draftList = Session["DraftQuestions"] as List<QuizQuestionDraft>;
            if (draftList == null) return;
            int index = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditDraft")
            {
                // Fill fields for editing
                var q = draftList[index];
                txtQuestion.Text = q.Question;
                txtOptionA.Text = q.OptionA;
                txtOptionB.Text = q.OptionB;
                txtOptionC.Text = q.OptionC;
                txtOptionD.Text = q.OptionD;
                ddlCorrect.SelectedValue = q.CorrectOption;
                ViewState["EditDraftIndex"] = index;
            }
            else if (e.CommandName == "DeleteDraft")
            {
                draftList.RemoveAt(index);
                Session["DraftQuestions"] = draftList;
                lblMessage.Text = "Draft question removed!";
                BindDraftQuestions();
                ClearForm();
            }
        }

        protected void btnSubmitAll_Click(object sender, EventArgs e)
        {
            var draftList = Session["DraftQuestions"] as List<QuizQuestionDraft>;
            if (draftList == null || draftList.Count == 0)
            {
                lblMessage.Text = "No questions to submit!";
                lblQuizCreated.Text = ""; // Do not trigger modal
                return;
            }

            int quizNumber = GetQuizNumber();
            if (quizNumber == 0)
            {
                lblMessage.Text = "Please enter a valid Quiz Number.";
                lblQuizCreated.Text = "";
                return;
            }

            string quizTitle = "Quiz " + quizNumber; // Optionally: ask for title separately

            string connStr = WebConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            int newQuizId = 0;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                // 1. Insert new quiz into Quizzes table
                string quizSql = @"INSERT INTO Quizzes (CourseId, QuizNumber, QuizTitle, CreatedAt)
                                   OUTPUT INSERTED.QuizId
                                   VALUES (@CourseId, @QuizNumber, @QuizTitle, GETDATE())";
                using (SqlCommand cmd = new SqlCommand(quizSql, con))
                {
                    cmd.Parameters.AddWithValue("@CourseId", CourseID);
                    cmd.Parameters.AddWithValue("@QuizNumber", quizNumber);
                    cmd.Parameters.AddWithValue("@QuizTitle", quizTitle);
                    newQuizId = (int)cmd.ExecuteScalar();
                }
                // 2. Insert each question into QuizQuestions table
                foreach (var q in draftList)
                {
                    var cmd = new SqlCommand(
    @"INSERT INTO QuizQuestions (QuizId, CourseID, QuizNumber, Question, Option1, Option2, Option3, Option4, CorrectOption)
      VALUES (@QuizId, @CourseID, @QuizNumber, @Question, @Option1, @Option2, @Option3, @Option4, @CorrectOption)", con);
                    cmd.Parameters.AddWithValue("@QuizId", newQuizId);
                    cmd.Parameters.AddWithValue("@CourseID", CourseID);
                    cmd.Parameters.AddWithValue("@QuizNumber", quizNumber);
                    cmd.Parameters.AddWithValue("@Question", q.Question);
                    cmd.Parameters.AddWithValue("@Option1", q.OptionA);
                    cmd.Parameters.AddWithValue("@Option2", q.OptionB);
                    cmd.Parameters.AddWithValue("@Option3", q.OptionC);
                    cmd.Parameters.AddWithValue("@Option4", q.OptionD);
                    cmd.Parameters.AddWithValue("@CorrectOption", q.CorrectOption);
                    cmd.ExecuteNonQuery();

                }
            }

            Session["DraftQuestions"] = null;
            BindDraftQuestions();
            ClearForm();
            lblMessage.Text = "";
            lblQuizCreated.Text = "1"; // Show modal!
        }

        private int GetQuizNumber()
        {
            int quizNumber;
            if (int.TryParse(txtQuizNumber.Text.Trim(), out quizNumber))
                return quizNumber;
            else
                return 0;
        }

        protected void btnBackToCourse_Click(object sender, EventArgs e)
        {
            // Redirect back to course details
            Response.Redirect("~/Pages/CourseDetails.aspx?courseId=" + CourseID);
        }
    }
}
