using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tours.Admin;

namespace Tours
{
    public partial class Admin_Page : System.Web.UI.MasterPage
    {
        public string totalcustomer;
        public string pendingorder;
        public string totaldestination;
        public string completedtrips;
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "select COUNT(*) from customer_info";
            SqlCommand cmd = new SqlCommand(q, con);
        
            totalcustomer += "<div class=\"r3_counter_box\"/>";
            totalcustomer += "<i class=\"pull-left fa fa-users icon-rounded\"></i>";
            totalcustomer += "<div class=\"stats\">";
            totalcustomer += "<h5><strong>" + cmd.ExecuteScalar().ToString() + "</strong></h5>";
            totalcustomer += "<span style = \"font-size: 14px; color: #2c3e50; font-weight: 600; background-color: #ecf0f1; padding: 4px 8px; border-radius: 6px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);\" > Total Customer</span>";
            totalcustomer += " </div>";
            totalcustomer += "</div>";



            string q1 = "select COUNT(*) from order_master where status = 'pending'";
            SqlCommand cmd1 = new SqlCommand(q1, con);
            pendingorder += "<div class=\"r3_counter_box\"/>";
            pendingorder += "<i class=\"pull-left fa fa-users icon-rounded\"></i>";
            pendingorder += "<div class=\"stats\">";
            pendingorder += "<h5><strong>" + cmd1.ExecuteScalar().ToString() + "</strong></h5>";
            pendingorder += "<span style = \"font-size: 14px; color: #2c3e50; font-weight: 600; background-color: #ecf0f1; padding: 4px 8px; border-radius: 6px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);\" > Pending Order</span>";
            pendingorder += " </div>";
            pendingorder += "</div>";


            string q2 = "select COUNT(*) from category where isDeleted = 0";
            SqlCommand cmd2 =new SqlCommand(q2, con);
            totaldestination += "<div class=\"r3_counter_box\">";
            totaldestination += "<i class=\"pull-left fa fa-map-marker-alt icon-rounded\"></i>";
            totaldestination += "<div class=\"stats\">";
            totaldestination += "<h5><strong>" + cmd2.ExecuteScalar().ToString() + "</strong></h5>";
            totaldestination += "<span style=\"font-size: 14px; color: #2c3e50; font-weight: 600; background-color: #ecf0f1; padding: 4px 8px; border-radius: 6px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);\">Total Destination</span>";
            totaldestination += " </div>";
            totaldestination += "</div>";
            
            
            string q3 = "select COUNT(*) from order_master where status = 'complete'";
            SqlCommand cmd3 =new SqlCommand(q3, con);
            completedtrips += "<div class=\"r3_counter_box\">";
            completedtrips += "<i class=\"pull-left fa fa-map-marker-alt icon-rounded\"></i>";
            completedtrips   += "<div class=\"stats\">";
            completedtrips += "<h5><strong>" + cmd3.ExecuteScalar().ToString() + "</strong></h5>";
            completedtrips += "<span style=\"font-size: 14px; color: #2c3e50; font-weight: 600; background-color: #ecf0f1; padding: 4px 8px; border-radius: 6px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);\">Completed Trips</span>";
            completedtrips += " </div>";
            completedtrips += "</div>";





            con.Close();
        }
    }
}