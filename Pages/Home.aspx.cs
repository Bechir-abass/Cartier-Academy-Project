using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace CartierAcademy.WebForms.Pages
{
    public partial class Home : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindFeaturedCourses();
                pnlCallToAction.Visible = (Session["UserID"] == null);
            }
        }

        private void BindFeaturedCourses()
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                string query = @"SELECT CourseID, CourseName, StartDate, Category FROM Courses ORDER BY StartDate DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    rptFeaturedCourses.DataSource = dt;
                    rptFeaturedCourses.DataBind();
                }
            }
        }

        protected void btnCreateAccount_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Register.aspx");
        }

        protected void btnInstructorApply_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/ApplyInstructor.aspx");
        }


    }
}
