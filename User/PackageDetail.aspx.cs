using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Tours.Admin;
using static System.Collections.Specialized.BitVector32;

namespace Tours.User
{
    public partial class PackageDetail : System.Web.UI.Page
    {
        public string mydata = "";
        public int packageid ;

        protected void Page_Load(object sender, EventArgs e)
        {
            String PackageId = Request.QueryString["P_Id"];
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "SELECT* FROM package_detail WHERE package_id ="+PackageId;

            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();
            mydata += " <table id='packagedetailtable'> " +
            "<tr> " +       
            "<th>Day</th> " +
            "<th>Breackfast</th> " +
            "<th>Lunch</th> " +
            "<th>Dinner</th> " +
            "<th>Night Stay</th> " +
            "<th>Description</th> " +
            "</tr>";
            while (dr.Read())
            {
                mydata += "<tr>";
                mydata += "<td>" + dr[2] + "</td >";
                mydata += "<td>" + dr[3] + "</td >";
                mydata += "<td>" + dr[4] + "</td >";
                mydata += "<td>" + dr[5] + "</td >";
                mydata += "<td>" + dr[6] + "</td >";
                mydata += "<td>" + dr[7] + "</td >";
                mydata += "</tr>";
            }
            mydata += "</table>";

            mydata += "<br/><center><a href ='Booking.aspx?P_Id=" + PackageId + "'><button Class='bookbutton'>Book-now</button></a></center><br/><br/>";
            
    }
    }
}