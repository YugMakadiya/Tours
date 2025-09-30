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
    public partial class Myorder : System.Web.UI.Page
    {
        public string mydata = "" , mydata2="";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["customer_id"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            string cid = Session["customer_id"].ToString();
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "SELECT * FROM order_master WHERE customer_id ='" + cid+ "'AND status='complete'";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();
            mydata += "</br><h2>Your Completed Trips Till Now</h2> <table id='packagedetailtable' > " +
            "<tr> " +
            "<th>Package Name</th> " +
            "<th>Image</th> " +
            "<th>Members</th> " +
            "</tr>";
            while (dr.Read())
            {
                mydata += "<tr>";
                string packid = dr[3].ToString();
                string q1 = "select * from package_info where package_id='" + packid + "'";
                SqlCommand cmd1 = new SqlCommand(q1, con);
                SqlDataReader dr1 = cmd1.ExecuteReader();
                while (dr1.Read())
                {
                    mydata += "<td>" + dr1[2] + "</td >";
                    mydata += "<td><img src='../Uploaded_Images/Packages/" + dr1[9] + "' height='80px' width='80px'/></td >";
                }
               
                mydata += "<td>" + dr[2] + "</td >";
                mydata += "</tr>";
                
            }
            mydata += "</table>";

            con.Close();



            con.Open();

            string q2 = "SELECT * FROM order_master WHERE customer_id ='" + cid + "' AND status !='complete'";
            SqlCommand cmd2 = new SqlCommand(q2, con);
            SqlDataReader dr2 = cmd2.ExecuteReader();
            mydata2 += "</br><h2>Your Current Orders</h2> <table id='packagedetailtable' > " +
            "<tr> " +
            "<th>Package Name</th> " +
            "<th>Image</th> " +
            "<th>Members</th> " +
            "<th>Status</th> " +
            "</tr>";
            while (dr2.Read())
            {
                mydata2 += "<tr>";
                string packid = dr2[3].ToString();
                string q1 = "select * from package_info where package_id='" + packid + "'";
                SqlCommand cmd1 = new SqlCommand(q1, con);
                SqlDataReader dr1 = cmd1.ExecuteReader();
                while (dr1.Read())
                {
                    mydata2 += "<td>" + dr1[2] + "</td >";
                    mydata2 += "<td><img src='../Uploaded_Images/Packages/" + dr1[9] + "' height='80px' width='80px'/></td >";
                }

                mydata2 += "<td>" + dr2[2] + "</td >";
                mydata2 += "<td>" + dr2[7] + "</td >";
                mydata2 += "</tr>";

            }
            mydata2 += "</table>";






            con.Close();

        }
    }
}