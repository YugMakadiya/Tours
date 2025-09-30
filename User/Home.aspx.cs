using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tours.Admin;

namespace Tours.User
{
    public partial class Home : System.Web.UI.Page
    {
        public string totalcustomer;
        public string totalpackage;
        public string totaldestination;
        public string completedtrips;
        protected void Page_Load(object sender, EventArgs e)
        {
            
            Panel NavbarBgPanel = (Panel)this.Master.FindControl("Panel_NavbarBg");
            NavbarBgPanel.Visible = false;

            General.Change_Title(this.Page, "Home");

            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "select COUNT(*) from customer_info";
            SqlCommand cmd = new SqlCommand(q, con);
            totalcustomer += cmd.ExecuteScalar().ToString();

            string q2 = "select COUNT(*) from category where isDeleted = 0";
            SqlCommand cmd2 = new SqlCommand(q2, con);
            totaldestination += cmd2.ExecuteScalar().ToString();


            string q3 = "select COUNT(*) from order_master where status = 'complete'";
            SqlCommand cmd3 = new SqlCommand(q3, con);
            completedtrips += cmd3.ExecuteScalar().ToString();

            string q4 = "select COUNT(*) from package_info";
            SqlCommand cmd4 = new SqlCommand(q4, con);
            totalpackage += cmd4.ExecuteScalar().ToString();
        }
    }
}