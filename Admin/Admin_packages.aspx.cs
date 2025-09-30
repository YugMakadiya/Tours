using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class admin_packages : System.Web.UI.Page
    {
        public string mydata = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin_id"] == null)
            {
                Response.Redirect("Admin_Login.aspx");
            }
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "select * from package_info where isDeleted = 0";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();
            mydata += " <table id='tablestyle'> " +
                "<tr> " +
                "<th>category name</th> " +
                "<th>Package id</th> " +
                "<th>Package name</th> " +
                "<th>Package starting</th> " +
                "<th>Package ending</th> " +
                "<th>Package price</th> " +
                "<th>Package photo</th> " +
                "<th>Action</th> " +
                "</tr>";
            while (dr.Read())
            {
                mydata += "<tr>";
                string catid = dr[0].ToString();
                string q1 = "select * from category where category_id='" + catid + "'";
                SqlCommand cmd1 = new SqlCommand(q1, con);
                SqlDataReader dr1 = cmd1.ExecuteReader();
                while (dr1.Read())
                {
                    mydata += "<td>" + dr1[1] + "</td >";
                }
                mydata += "<td>" + dr[1] + "</td >";
                mydata += "<td>" + dr[2] + "</td >";
                mydata += "<td>" + dr[3] + "</td >";
                mydata += "<td>" + dr[4] + "</td >";
                mydata += "<td>" + dr[7] + "</td >";
                mydata += "<td>  <img src='../Uploaded_Images/Packages/" + dr[9] + "' height='60px' width='60px'/> </td >";
                mydata += "<td><a href='editpackage.aspx?packageid=" + dr[1] + "'><i class='fa fa-pen-to-square'></i></a> &nbsp;<a onclick=\"return confirm('Are you sure you want to delete');\" href='managepackage.aspx?packageid=" + dr[1] + "&action=sd'><i class='fa fa-trash-can' style='color:red'></i></a>&nbsp;<a href='Admin_packagedaydetail.aspx?packageid=" + dr[1] + "'>Detail</a></td>";
                mydata += "</tr>";

            }
            mydata += "</table>";
            con.Close();
        }
    }
}