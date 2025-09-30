using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Tours.Admin;

namespace Tours.User
{
    public partial class Groupcustomerdetail : System.Web.UI.Page
    {
        public string mydata = "", orderid;
        public int members = 0,i=0;
        protected void Page_Load(object sender, EventArgs e)
        {
            int i = 1;

            if (Session["customer_id"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            string Customerid = Session["customer_id"].ToString();
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q1 = "Select * from order_master where customer_id='" + Customerid + "' AND status= 'pending'";
            SqlCommand cmd1 = new SqlCommand(q1, con);
            SqlDataReader dr1 = cmd1.ExecuteReader();
            while (dr1.Read())
            {
                members = Convert.ToInt32(dr1["total_members"].ToString());
                orderid = dr1[0].ToString();
            }
            /*while (i <= members)
            {
                mydata += "<center>";
                mydata += "<div class='formdetailcss'>";
                mydata += "<form >";
                mydata += "<h4>Member" + i + "</h4>";
                mydata += "Name <input type='text' name='name'  data-id='" + i + "' runat='server' id='name' /><br/><br/>";
                mydata += "Phno <input type='text' name='phno'  data-id='" + i + "' runat='server' id='phno' /><br/><br/>";
                mydata += "Email <input type='text' name='email'  data-id='" + i + "' runat='server' id='email' /><br/><br/>";
                mydata += "Age <input type='text' name='age'  data-id='" + i + "' runat='server' id='age' /><br/><br/>";
                mydata += "Gender <input type='text' name='gender'  data-id='" + i + "' runat='server' id='gender' /><br/><br/>";
                mydata += "</form>";
                mydata += "</div>";
                mydata += "</center>";
                i++;
            }*/
        }
        protected void insertorder(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string namee, ph, emaill, agee, genderr;
            int j = 1;
            int dr = 0;
            while (j <= members)
            {
                namee = name.Attributes["data-id"].ToString();
                ph = phno.Attributes["data-id"].ToString();
                emaill = email.Attributes["data-id"].ToString();
                agee = age.Attributes["data-id"].ToString();
                genderr = gender.Attributes["data-id"].ToString();
                string q = "Insert into customer_group_info values('" + orderid + "','" + namee + "','" + ph + "','" + emaill + "','" + agee + "','" + genderr + "')";
                SqlCommand cmd1 = new SqlCommand(q, con);
                dr = cmd1.ExecuteNonQuery();
                j++;
            }
            if (dr > 0)
            {
                Response.Redirect("Home.aspx");

            }
            else
            {
                Response.Write("<script>alert('Error')</script>");
            }
        }
    }
}