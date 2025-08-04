using System;
using System.Web.UI;

namespace CartierAcademy.WebForms.Pages
{
    public partial class EditCourse : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Get CourseID from query string (should be "courseId")
                string courseIdStr = Request.QueryString["courseId"];
                if (!string.IsNullOrEmpty(courseIdStr))
                {
                    int courseId = Convert.ToInt32(courseIdStr);
                    string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
                    using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(connStr))
                    {
                        string query = "SELECT * FROM Courses WHERE CourseID = @CourseID";
                        using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@CourseID", courseId);
                            con.Open();
                            var rdr = cmd.ExecuteReader();
                            if (rdr.Read())
                            {
                                txtTitle.Text = rdr["CourseName"].ToString();
                                txtDescription.Text = rdr["Description"].ToString();

                                // Safely set dropdown value if it exists in the list
                                string category = rdr["Category"].ToString();
                                if (ddlCategory.Items.FindByValue(category) != null)
                                    ddlCategory.SelectedValue = category;

                                string level = rdr["Level"].ToString();
                                if (ddlLevel.Items.FindByValue(level) != null)
                                    ddlLevel.SelectedValue = level;

                                if (rdr["StartDate"] != DBNull.Value)
                                    txtStartDate.Text = Convert.ToDateTime(rdr["StartDate"]).ToString("yyyy-MM-dd");
                                if (rdr["EndDate"] != DBNull.Value)
                                    txtEndDate.Text = Convert.ToDateTime(rdr["EndDate"]).ToString("yyyy-MM-dd");

                                txtPrice.Text = rdr["Price"].ToString();

                                // Set instructor name if you want
                                txtInstructor.Text = rdr["InstructorID"].ToString();
                                txtInstructor.ReadOnly = true;
                            }
                            con.Close();
                        }
                    }
                }
                else
                {
                    Response.Write("<h3>Error: Course ID missing from query string.</h3>");
                    Response.End();
                    return;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string courseIdStr = Request.QueryString["courseId"];
            if (!string.IsNullOrEmpty(courseIdStr))
            {
                int courseId = Convert.ToInt32(courseIdStr);
                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
                using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    string query = @"UPDATE Courses SET
                                     CourseName = @CourseName,
                                     Description = @Description,
                                     Category = @Category,
                                     Level = @Level,
                                     StartDate = @StartDate,
                                     EndDate = @EndDate,
                                     Price = @Price
                                     WHERE CourseID = @CourseID";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CourseName", txtTitle.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", ddlCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@Level", ddlLevel.SelectedValue);

                        // Handle date parsing safely
                        DateTime startDate, endDate;
                        if (!DateTime.TryParse(txtStartDate.Text, out startDate))
                            startDate = DateTime.MinValue;
                        if (!DateTime.TryParse(txtEndDate.Text, out endDate))
                            endDate = DateTime.MinValue;
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);

                        decimal price = 0;
                        Decimal.TryParse(txtPrice.Text, out price);
                        cmd.Parameters.AddWithValue("@Price", price);

                        cmd.Parameters.AddWithValue("@CourseID", courseId);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                // Redirect to view course after save
                Response.Redirect("~/Pages/CourseDetails.aspx?courseId=" + courseId);
            }
        }
    }
}
