using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Tours.Admin
{
    public partial class addcategory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void insertdb(object sender, EventArgs e)
        {
            string name = pname.Text.ToString();
            string image = img.FileName.ToString();
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "insert into category values('"+name+"','"+image+"','0')";
            SqlCommand cmd = new SqlCommand(q, con);
            int dr = cmd.ExecuteNonQuery();
            if (dr > 0)
            {
                String folderpath = Server.MapPath("~/Uploaded_Images/Category/");
                img.SaveAs(folderpath + image);
                Response.Redirect("Admin_category.aspx");

            }
            else
            {
                Response.Write("<script>alert('Error')");
            }
            con.Close();
        }
    }
}