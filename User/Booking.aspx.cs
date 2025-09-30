using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tours.Admin;

namespace Tours.User
{
    public partial class Booking : System.Web.UI.Page
    {
        public string bookpackage = "" , tourdescription="";
        string sdata, edata, customerid , PackageId;
        int price;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["customer_id"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            customerid = Session["customer_id"].ToString();
            PackageId = Request.QueryString["P_Id"];
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q1 = "SELECT* FROM package_info WHERE package_id =" + PackageId;

            SqlCommand cmd1 = new SqlCommand(q1, con);
            SqlDataReader dr1 = cmd1.ExecuteReader();

            while (dr1.Read())
            {
                tourdescription += "<div class=col-lg-5 contact-right pl-lg-5'>";
                tourdescription += "<div class='image-tour position-relative'>";
                tourdescription += "<img src='../Uploaded_Images/Packages/" + dr1[9] + "' height=500%' width='450%'/>";
                tourdescription += "<p><span class='fa fa-tags'></span><span>" + dr1[7] + "</span></p>";
                tourdescription += "</div>";
                tourdescription += "<h4>Tour Description</h4>";
                tourdescription += "<p class='mt-3'>" + dr1[8] + "</p>";
                tourdescription += "</div>";
                sdata = dr1[3].ToString();
                edata = dr1[4].ToString();
                price = Convert.ToInt32(dr1[7]);
            }
            con.Close();
            con.Open();
            string q2 = "select * from customer_info where customer_id =" + customerid;

            SqlCommand cmd2 = new SqlCommand(q2, con);
            SqlDataReader dr2 = cmd2.ExecuteReader();
            while (dr2.Read())
            {
                name.Text = dr2["customer_name"].ToString();
                email.Text = dr2["customer_email"].ToString();
                phone.Text = dr2["customer_ph_no"].ToString();
                startdate.Text = sdata.ToString();
                enddate.Text = edata.ToString();

            }
            
            con.Close();
        }
        protected void insertorder(object sender, EventArgs e)
        {
            string note,cid, masterid="";
            cid = Session["customer_id"].ToString();
            string cdate = DateTime.Today.ToString();
            int totalmemder, totalprice;
            totalmemder = Convert.ToInt32(members.Text);
            totalprice = (totalmemder * price);
            note=spnote.Text.ToString();
            Response.Write("<script>alert('"+cdate+"')</script>");
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q1 = "insert into order_master values ('"+cid+"','"+totalmemder+"','"+PackageId+"','"+totalprice+"','"+cdate+"','"+note+ "','pending')";
            SqlCommand cmd = new SqlCommand(q1, con);
            int dr = cmd.ExecuteNonQuery();
            string q2 ="select * from order_master where customer_id='"+cid+"' AND ordered_date='"+cdate+"'";
            SqlCommand cmd2 = new SqlCommand(q2, con);
            SqlDataReader dr2 = cmd2.ExecuteReader();
            

            while (dr2.Read())
            {
                masterid=dr2[0].ToString();
            }

            if (dr > 0) 
            {
                Response.Redirect("Groupcustomerdetail.aspx");
            }
            else
            {
                Response.Write("<script>alert('Something went wrong')</script>");
            }
            con.Close();
        }
    }
}