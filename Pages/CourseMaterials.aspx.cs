using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class CourseMaterials : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCourses();
                if (ddlCourses.Items.Count > 0)
                    LoadMaterials();
            }
        }

        private void LoadCourses()
        {
            string connStr = ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT CourseID, CourseName FROM Courses";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                ddlCourses.DataSource = cmd.ExecuteReader();
                ddlCourses.DataTextField = "CourseName";
                ddlCourses.DataValueField = "CourseID";
                ddlCourses.DataBind();
            }
        }

        protected void ddlCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            int courseId = Convert.ToInt32(ddlCourses.SelectedValue);
            string connStr = ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT FileName, FilePath, UploadedAt FROM CourseMaterials WHERE CourseID = @CourseID ORDER BY UploadedAt DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CourseID", courseId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvMaterials.DataSource = dt;
                gvMaterials.DataBind();
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (ddlCourses.SelectedIndex < 0)
            {
                lblMessage.Text = "Select a course.";
                return;
            }

            if (!fuMaterial.HasFile)
            {
                lblMessage.Text = "Please select a file to upload.";
                return;
            }

            string fileName = Path.GetFileName(fuMaterial.FileName);
            string folderPath = "~/Materials/";
            string savePath = Server.MapPath(folderPath);
            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            string filePath = folderPath + fileName;
            string fullPath = savePath + fileName;

            fuMaterial.SaveAs(fullPath);

            // Save to database
            string connStr = ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO CourseMaterials (CourseID, FileName, FilePath) 
                                 VALUES (@CourseID, @FileName, @FilePath)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CourseID", Convert.ToInt32(ddlCourses.SelectedValue));
                cmd.Parameters.AddWithValue("@FileName", fileName);
                cmd.Parameters.AddWithValue("@FilePath", filePath);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblMessage.Text = "File uploaded successfully!";
            LoadMaterials();
        }
    }
}
