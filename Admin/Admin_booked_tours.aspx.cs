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
    public partial class Admin_booked_tours : System.Web.UI.Page
    {
        public string mydata;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin_id"] == null)
            {
                Response.Redirect("Admin_Login.aspx");
            }
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "select * from order_master ";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();
            mydata += " <table id='tablestyle'> " +
                "<tr> " +
                "<th>Package Name</th> " +
                "<th>Order Master ID</th> " +
                "<th>Customer Id</th> " +
                "<th>Total Members</th> " +
                "<th>Total Amount</th> " +
                "<th>Order Date</th> " +
                "<th>Special Note</th> " +
                "<th>Action</th> " +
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
                }
                dr1.Close();
                mydata += "<td>" + dr[0] + "</td >";
                mydata += "<td>" + dr[1] + "</td >";
                mydata += "<td>" + dr[2] + "</td >";
                mydata += "<td>" + dr[4] + "</td >";
                mydata += "<td>" + dr[5] + "</td >";
                mydata += "<td>" + dr[6] + "</td >";
                mydata += "<td><a href='bookedstatus.aspx?ordermasterid="+dr[0]+"'>Status</a> </td >";
                mydata += "</tr>";

            }
            mydata += "</table>";
            con.Close();
        }
    }
}