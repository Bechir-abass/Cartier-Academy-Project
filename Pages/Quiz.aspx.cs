using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class Quiz : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;

        protected int CourseId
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
                LoadQuiz();
            }
        }

        private void LoadQuiz()
        {
            int quizId = GetQuizId();
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                // Fetch quiz info (title only)
                using (SqlCommand cmd = new SqlCommand("SELECT QuizTitle, CourseId FROM Quizzes WHERE QuizId = @QuizId", con))
                {
                    cmd.Parameters.AddWithValue("@QuizId", quizId);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            lblQuizTitle.Text = dr["QuizTitle"].ToString();
                            // Save courseId for redirect
                            ViewState["CourseId"] = dr["CourseId"];
                        }
                    }
                    con.Close();
                }

                // Fetch questions
                string sql = @"SELECT QuestionID, Question, Option1, Option2, Option3, Option4, CorrectOption FROM QuizQuestions WHERE QuizId = @QuizId ORDER BY QuestionID";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@QuizId", quizId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    rptQuestions.DataSource = dt;
                    rptQuestions.DataBind();
                }
            }
        }

        protected void rptQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var data = (System.Data.DataRowView)e.Item.DataItem;
                var rbl = (RadioButtonList)e.Item.FindControl("rblOptions");
                var lblCorrect = (Label)e.Item.FindControl("lblCorrectAnswer");
                if (rbl != null && data != null)
                {
                    rbl.Items.Clear();
                    // Value is the answer text, to match DB
                    rbl.Items.Add(new ListItem(data["Option1"].ToString(), data["Option1"].ToString()));
                    rbl.Items.Add(new ListItem(data["Option2"].ToString(), data["Option2"].ToString()));
                    rbl.Items.Add(new ListItem(data["Option3"].ToString(), data["Option3"].ToString()));
                    rbl.Items.Add(new ListItem(data["Option4"].ToString(), data["Option4"].ToString()));
                }
                // Hide correct answer label by default
                if (lblCorrect != null)
                    lblCorrect.Visible = false;
            }
        }

        private int GetQuizId()
        {
            int id;
            int.TryParse(Request.QueryString["quizId"], out id);
            return id;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int totalQuestions = rptQuestions.Items.Count;
            int correctAnswers = 0;

            for (int i = 0; i < rptQuestions.Items.Count; i++)
            {
                RepeaterItem item = rptQuestions.Items[i];
                var rbl = (RadioButtonList)item.FindControl("rblOptions");
                var hfCorrect = (HiddenField)item.FindControl("hfCorrectOption");
                var lblCorrect = (Label)item.FindControl("lblCorrectAnswer");

                string correct = hfCorrect?.Value?.Trim();
                string selected = rbl?.SelectedValue?.Trim();

                // Show correct answer after submit with color logic
                if (lblCorrect != null)
                {
                    lblCorrect.Visible = true;

                    if (!string.IsNullOrEmpty(selected))
                    {
                        if (selected == correct)
                        {
                            lblCorrect.Text = "<span style='color:#397c2b;'>Correct Answer: <b>" + Server.HtmlEncode(correct) + "</b></span>";
                            correctAnswers++;
                        }
                        else
                        {
                            lblCorrect.Text = "<span style='color:#b62222;'>Correct Answer: <b>" + Server.HtmlEncode(correct) + "</b></span>";
                        }
                    }
                    else
                    {
                        // Not answered is considered wrong
                        lblCorrect.Text = "<span style='color:#b62222;'>Correct Answer: <b>" + Server.HtmlEncode(correct) + "</b></span>";
                    }
                }
            }

            lblResult.Text = $"Your Score: {correctAnswers} out of {totalQuestions}";
            btnSubmit.Enabled = false;
            btnBackToCourse.Visible = true;
        }

        protected void btnBackToCourse_Click(object sender, EventArgs e)
        {
            // Prefer ViewState (set during LoadQuiz), fallback to QueryString
            int courseId = 0;
            if (ViewState["CourseId"] != null)
                int.TryParse(ViewState["CourseId"].ToString(), out courseId);

            if (courseId == 0)
                courseId = CourseId;

            // Redirect to course details page
            Response.Redirect($"CourseDetails.aspx?courseId={courseId}");
        }
    }
}
