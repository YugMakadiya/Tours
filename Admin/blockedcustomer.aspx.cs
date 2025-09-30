using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class blockedcustomer : System.Web.UI.Page
    {
        public string mydata = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "select * from customer_info where customer_status = 1";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();
            mydata += " <table id='tablestyle'> " +
            "<tr> " +
                "<th>customer id</th> " +
                "<th>customer username</th> " +
                "<th>customer password</th> " +
                "<th>customer ph no</th> " +
                "<th>customer email</th> " +
                "<th>customer age</th> " +
                "<th>customer gender</th> " +
                "<th>Action</th> " +
                "</tr>";
            while (dr.Read())
            {
                mydata += "<tr>";
                mydata += "<td>" + dr[0] + "</td >";
                mydata += "<td>" + dr[1] + "</td >";
                mydata += "<td>" + dr[2] + "</td >";
                mydata += "<td>" + dr[3] + "</td >";
                mydata += "<td>" + dr[4] + "</td >";
                mydata += "<td>" + dr[7] + "</td >";
                mydata += "<td>" + dr[8] + "</td >";
                mydata += "<td></a> &nbsp;<a href='action_customer.aspx?customerid=" + dr[0] + "&action=r'>Recover</a>&nbsp;</a> &nbsp;<a onclick=\"return confirm('Are you sure you want to delete customer');\" href='action_customer.aspx?customerid=" + dr[0] + "&action=d'><i class='fa fa-trash-can' style='color:red'></i></a></td>";

                mydata += "</tr>";

            }
            mydata += "</table>";
            con.Close();
        }
    }
}