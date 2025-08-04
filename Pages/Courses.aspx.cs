using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms.Pages
{
    public partial class Courses : Page
    {
        private string SearchTerm => txtSearch.Text.Trim();
        private string SelectedCategory => ddlCategory.SelectedValue;
        private string SelectedSort => ddlSort.SelectedValue;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (var con = new System.Data.SqlClient.SqlConnection(connStr))
            {
                string query = "SELECT CourseID, CourseName, Description, Category, StartDate FROM Courses WHERE 1=1";

                if (!string.IsNullOrEmpty(SearchTerm))
                    query += " AND (CourseName LIKE @Search OR Description LIKE @Search)";

                if (!string.IsNullOrEmpty(SelectedCategory))
                    query += " AND Category = @Category";

                switch (SelectedSort)
                {
                    case "NameDesc": query += " ORDER BY CourseName DESC"; break;
                    case "DateAsc": query += " ORDER BY StartDate ASC"; break;
                    case "DateDesc": query += " ORDER BY StartDate DESC"; break;
                    default: query += " ORDER BY CourseName ASC"; break;
                }

                using (var cmd = new System.Data.SqlClient.SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(SearchTerm))
                        cmd.Parameters.AddWithValue("@Search", "%" + SearchTerm + "%");
                    if (!string.IsNullOrEmpty(SelectedCategory))
                        cmd.Parameters.AddWithValue("@Category", SelectedCategory);

                    con.Open();
                    var rdr = cmd.ExecuteReader();
                    var dt = new System.Data.DataTable();
                    dt.Load(rdr);
                    rptAllCourses.DataSource = dt;
                    rptAllCourses.DataBind();
                    con.Close();
                }
            }
        }


        private void LoadCategories()
        {
            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("All Categories", ""));
            string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["CartierDB"].ConnectionString;
            using (var con = new System.Data.SqlClient.SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT Category FROM Courses WHERE Category IS NOT NULL AND Category <> ''";
                using (var cmd = new System.Data.SqlClient.SqlCommand(query, con))
                {
                    con.Open();
                    var rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        ddlCategory.Items.Add(new ListItem(rdr["Category"].ToString()));
                    }
                    con.Close();
                }
            }
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            LoadCourses();
        }




    }
}