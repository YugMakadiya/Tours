using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class deletedpackages : System.Web.UI.Page
    {
        public string mydata = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "select * from package_info where isDeleted = 1 AND category_id IN(select category_id from category where isDeleted = 0 )";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();
            mydata += " <table id='tablestyle'> " +
                "<tr> " +
                "<th>category name</th> " +
                "<th>Package id</th> " +
                "<th>Package name</th> " +
                "<th>Package starting</th> " +
                "<th>Package ending</th> " +
                "<th>Package days</th> " +
                "<th>Package nights</th> " +
                "<th>Package price</th> " +
                "<th>Package description</th> " +
                "<th>Package photo</th> " +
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
                mydata += "<td>" + dr[5] + "</td >";
                mydata += "<td>" + dr[6] + "</td >";
                mydata += "<td>" + dr[7] + "</td >";
                mydata += "<td>" + dr[8] + "</td >";
                mydata += "<td>  <img src='../Uploaded_Images/Packages/" + dr[9] + "' height='60px' width='60px'/> </td >";
                mydata += "<td><a href='managepackage.aspx?packageid=" + dr[1] + "&action=r'>Recover</a> &nbsp;<a onclick=\"return confirm('Are you sure you want to delete');\" href='managepackage.aspx?packageid=" + dr[1] + "&action=hd'><i class='fa fa-trash-can' style='color:red'></i></a></td>";
                mydata += "</tr>";

            }
            mydata += "</table>";
            con.Close();
        }
    }
}