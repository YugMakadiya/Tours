using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class Admin_Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void check(object sender, EventArgs e)
        {
            string un = txtun.Text.ToString();
            string pw = txtpwd.Text.ToString();
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();

            string q = "select * from master_login where username='"+un+"' and password='"+pw+"'";

            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                Session["admin_id"] = dr[0];
                Response.Redirect("Admin_home.aspx");
            }
            else
            {
                Response.Write("<script>alert('Invalid username or password')</script>");
            }

            con.Close();
        }
    }
}