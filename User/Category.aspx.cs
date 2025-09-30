using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tours.Admin;

namespace Tours.User
{
    public partial class PackageDetails1 : System.Web.UI.Page
    {
        public string Printcategory;
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "select * from category where isDeleted = 0";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read()) 
            {
                    Printcategory += "<div class='col-lg-3 col-sm-6 py-3 grow-div'>" +
                        "<a href='Packages.aspx?C_Id=" + dr["category_id"] + "'>" +
                            "<div class=' position-relative ratio' style='--bs-aspect-ratio: 66.67%;'>" +
                                "<img src='../Uploaded_Images/Category/" + dr["category_image"] + "' class='object-fit-cover rounded-top-3 shadow' />" +
                            "</div>" +
                        "<div class='package-info rounded-bottom-3 shadow'>" +
                            "<h5 class='capitalize'>" + dr["category_name"] + "</h5>" +
                        "</div>" +
                        "</a>" +
                    "</div>";
                
            }
            con.Close();
        }
    }
}