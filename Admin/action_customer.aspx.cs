using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tours.User;

namespace Tours.Admin
{
    public partial class action_customer : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            string action = Request.QueryString["action"];
            string customerid = Request.QueryString["customerid"];
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q;
            if (action == "b")
            {
                q = "update customer_info set customer_status = 1 where customer_id='" + customerid + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                Response.Redirect("Admin_customer_profile.aspx");

            }
            else if (action == "d")
            {
                q = "delete from customer_info where customer_id='" + customerid + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                Response.Redirect("Admin_customer_profile.aspx");
            }
            else
            {
                q = "update customer_info set customer_status = 0 where customer_id='" + customerid + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
                Response.Redirect("Admin_customer_profile.aspx");
            }
        }
    }
}