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
    public partial class bookedstatus : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           /* string bookid = Request.QueryString["ordermasterid"];
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            if (!IsPostBack)
            {
                string q ="select * from order_master where='"+bookid+"'";
                SqlCommand cmd =new SqlCommand(q, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while(dr.Read())
                {
                    statuss.SelectedValue= dr[7].ToString();
                }
            }
            con.Close();*/
        }
        protected void statusinsert(object sender, EventArgs e)
        {
            string bookid = Request.QueryString["ordermasterid"];
            string stats = statuss.SelectedValue.ToString();
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "update order_master SET status ='"+stats+"' where order_master_id ='"+bookid+"'";
            SqlCommand cmd = new SqlCommand(q, con);
            int r = cmd.ExecuteNonQuery();
            if(r > 0)
            {
                Response.Redirect("Admin_booked_tours.aspx");
            }
            else
            {
                Response.Write("<script>alert('Error');</script>");
            }
            con.Close();
        }
    }
}