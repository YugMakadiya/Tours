using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class managepackage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            string action = Request.QueryString["action"];
            string packageid = Request.QueryString["packageid"];
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q;
            if (action == "e")
            {

            }
            else if (action == "sd")
            {
                q = "update package_info set isDeleted = 1 where package_id='" +packageid+"'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                Response.Redirect("Admin_packages.aspx");
            }
            else if(action == "r")
            {
                q = "update package_info set isDeleted = 0 where package_id='" + packageid + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                Response.Redirect("Admin_packages.aspx");
            }
            else
            {
                q = "delete from package_info  where package_id='" + packageid + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                Response.Redirect("Admin_packages.aspx");
            }


            con.Close();

        }
    }
}