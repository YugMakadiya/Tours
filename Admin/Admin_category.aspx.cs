using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class Admin_category : System.Web.UI.Page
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
            string q = "select * from category where isDeleted = 0";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();
            mydata += " <table id='tablestyle'> " +
                "<tr> " +
                "<th>category ID</th> " +
                "<th>Category Name</th> " +
                "<th>Category Image</th> " +
                "<th>Action</th> " +
                "</tr>";
            while (dr.Read())
            {
                mydata += "<tr>";
                mydata += "<td>" + dr[0] + "</td >";
                mydata += "<td>" + dr[1] + "</td >";
                mydata += "<td>  <img src='../Uploaded_Images/Category/" + dr[2] + "' height='60px' width='60px'/> </td >";
                mydata += "<td><a href='editcategory.aspx?categoryid="+dr[0]+ "'><i class='fa fa-pen-to-square'></i></a> &nbsp;<a onclick=\"return confirm('Are you sure you want to delete');\"  href='managecategory.aspx?categoryid=" + dr[0]+"&action=sd'><i class='fa fa-trash-can' style='color:red'></i></a></td>";
                mydata += "</tr>";

            }
            mydata += "</table>";
            con.Close();
        }
    }
    
}
