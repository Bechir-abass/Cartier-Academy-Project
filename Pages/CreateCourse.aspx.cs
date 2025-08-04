using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace CartierAcademy.WebForms.Pages
{
    public partial class CreateCourse : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Name"] != null)
                    txtInstructor.Text = Session["Name"].ToString();
                txtInstructor.ReadOnly = true;
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            try
            {
                int instructorId = Convert.ToInt32(Session["UserID"]);
                string connStr = ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;

                // Parse values from input fields
                string courseName = txtTitle.Text.Trim();
                string description = txtDescription.Text.Trim();
                string category = ddlCategory.SelectedValue;
                string level = ddlLevel.SelectedValue;
                DateTime startDate = DateTime.Parse(txtStartDate.Text.Trim());
                DateTime endDate = DateTime.Parse(txtEndDate.Text.Trim());
                decimal price = 0;
                Decimal.TryParse(txtPrice.Text.Trim(), out price);

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = @"INSERT INTO Courses 
                        (CourseName, Description, InstructorID, Category, Level, StartDate, EndDate, Price)
                        VALUES
                        (@CourseName, @Description, @InstructorID, @Category, @Level, @StartDate, @EndDate, @Price)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CourseName", courseName);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@InstructorID", instructorId);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Level", level);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    cmd.Parameters.AddWithValue("@Price", price);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                Response.Redirect("~/Pages/InstructorDashboard.aspx");
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + Server.HtmlEncode(ex.Message);
                lblError.Visible = true;
            }
        }
    }
}
