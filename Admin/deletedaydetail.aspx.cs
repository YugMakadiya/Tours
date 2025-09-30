using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tours.User;

namespace Tours.Admin
{
    public partial class deletedaydetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string packageid, dayno;
            packageid = Request.QueryString["packagedetailid"];
            dayno = Request.QueryString["day"];
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q;
            q = "delete from package_detail where package_id='"+packageid+"' AND day='"+dayno+"'";
            SqlCommand cmd = new SqlCommand(q, con);
            int r = cmd.ExecuteNonQuery();
            if(r>0)
            {
                Response.Redirect("Admin_packages.aspx");
            }
            else
            {
                Response.Write("<script>alert('Error');</script>");
            }
            con.Close();
        }
    }
}