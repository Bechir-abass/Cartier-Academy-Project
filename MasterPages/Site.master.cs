using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CartierAcademy.WebForms
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Show all public links
                navHome.Visible = true;
                navCourses.Visible = true;
                navLogin.Visible = true;
                navRegister.Visible = true;

                // Hide role-based links by default
                navDashboard.Visible = false;
                navAdmin.Visible = false;
                navInstructor.Visible = false;

                // If someone is logged in
                if (Session["Role"] != null)
                {
                    navLogin.Visible = false;
                    navRegister.Visible = false;

                    string role = Session["Role"].ToString();

                    if (role == "Student")
                        navDashboard.Visible = true;
                    else if (role == "Admin")
                        navAdmin.Visible = true;
                    else if (role == "Instructor")
                        navInstructor.Visible = true;
                }

                // Profile & Welcome Label logic
                if (Session["Name"] != null && Session["Role"] != null)
                {
                    string name = Session["Name"].ToString();
                    string role = Session["Role"].ToString();
                    lblWelcome.Text = $"👤 Welcome, {name} ({role})";
                    pnlProfile.Visible = true;
                }
                else
                {
                    lblWelcome.Text = "";
                    pnlProfile.Visible = false;
                }
            }
        }


    }
}