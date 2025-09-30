using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class add_packages : System.Web.UI.Page
    {
        public string mydata = "";
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void insertdb(object sender, EventArgs e)
        {
            string categoryid, name, stdate, endate, days, nights, price, desc, image;
            categoryid=catid.Text.ToString();
            name=pname.Text.ToString();
            stdate=sdate.Text.ToString();
            endate=edate.Text.ToString();
            days=pdays.Text.ToString();
            nights=pnights.Text.ToString();
            price=pprices.Text.ToString();
            desc=pdesc.Text.ToString();
            image=img.FileName.ToString();



            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "Insert into package_info values('"+categoryid+"','"+name+"','"+stdate+"','"+endate+"','"+days+"','"+nights+"','"+price+"','"+desc+"','"+image+"','0','0')";        
            SqlCommand cmd = new SqlCommand(q, con);
            int dr = cmd.ExecuteNonQuery();
            if (dr>0)
            {
                String folderpath = Server.MapPath("~/Uploaded_Images/Packages/");
                img.SaveAs(folderpath+image);
                Response.Redirect("Admin_packages.aspx");

            }
            else
            {
                Response.Write("<script>alert('Error')");
            }
            con.Close();



        }
    }
}