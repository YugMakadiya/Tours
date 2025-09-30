using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class managecategory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
            string action = Request.QueryString["action"];
            string categoryid = Request.QueryString["categoryid"];
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q;
            if (action == "e")
            {

            }
            else if (action == "sd")
            {
                q = "update category set isDeleted = 1 where category_id='" + categoryid + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                q = "update package_info set isDeleted = 1 where category_id='" + categoryid + "'";
                SqlCommand cmd1 = new SqlCommand(q, con);
                cmd1.ExecuteNonQuery();
                Response.Redirect("Admin_category.aspx");
            }
            else if (action == "r")
            {
                q = "update category set isDeleted = 0 where category_id='" + categoryid + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                q = "update package_info set isDeleted = 0 where category_id='" + categoryid + "'";
                SqlCommand cmd1 = new SqlCommand(q, con);
                cmd1.ExecuteNonQuery();
                Response.Redirect("Admin_category.aspx");
            }
            else
            {

            }
            {
                q = "delete from category where category_id='" + categoryid + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                Response.Redirect("Admin_category.aspx");
            }


            con.Close();
    }
    }
}