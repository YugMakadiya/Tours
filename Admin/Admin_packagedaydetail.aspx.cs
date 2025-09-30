using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class Admin_packagedaydetail : System.Web.UI.Page
    {
        public string mydata = "", packageid, hyperlink;
        protected void Page_Load(object sender, EventArgs e)
        {
            packageid = Request.QueryString["packageid"];
            string q = "select * from package_detail where package_id ='"+packageid+"'";
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            SqlCommand cmd = new SqlCommand(q,con);
            SqlDataReader dr = cmd.ExecuteReader();

            hyperlink += "<a style='float:right;' href='Insertpackageday.aspx?packageid=" + packageid+"'>Add Day</a><br/><br/>";



            mydata += " <table id='tablestyle'> " +
               "<tr> " +
               "<th>Package id</th> " +
               "<th>Day</th> " +
               "<th>Breakfast</th> " +
               "<th>Lunch</th> " +
               "<th>Dinner</th> " +
               "<th>Night Stay</th> " +
               "<th>Description</th> " +
               "<th>Action</th> " +
               "</tr>";
            while (dr.Read()) 
            {
                mydata += "<tr>";
                mydata += "<td>" + dr[1] + "</td >";
                mydata += "<td>" + dr[2] + "</td >";
                mydata += "<td>" + dr[3] + "</td >";
                mydata += "<td>" + dr[4] + "</td >";
                mydata += "<td>" + dr[5] + "</td >";
                mydata += "<td>" + dr[6] + "</td >";
                mydata += "<td>" + dr[7] + "</td >";
                mydata += "<td><a href='editpackagedetail.aspx?packagedetailid=" + dr[0] + "&day=" + dr[2] + "'><i class='fa fa-pen-to-square'></i></a> &nbsp;<a onclick=\"return confirm('Are you sure you want to delete');\" href='deletedaydetail.aspx?packagedetailid=" + dr[1] + "&day=" + dr[2] + "'><i class='fa fa-trash-can' style='color:red'></i></a></td>";
                mydata += "</tr>";
            }
            mydata += "</table>";
            con.Close();
        }

    }
}