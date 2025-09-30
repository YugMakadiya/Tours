using System;
using System.Data.SqlClient;
using System.Web.UI;
using Tours.Admin;

namespace Tours.User
{
    public partial class Packages : System.Web.UI.Page
    {
        public String PackageInfo = "";
        public string bgimage = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            String CategoryId = Request.QueryString["C_Id"];
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();

            string q1 = "SELECT * FROM category WHERE isDeleted = 0 AND category_id = " + CategoryId;
            SqlCommand cmd1 = new SqlCommand(q1, con);
            SqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.Read())
            {
                bgimage = "<div class='banner-top d-flex align-items-center' style='background: url(" + ResolveUrl("~/Uploaded_Images/Category/" + dr1["category_image"]) + "); background-size:cover;'>" +
                            "<div class='container d-flex justify-content-center'>" +
                                "<div class='banner-info' style='padding:0'>" +
                                    "<h3 class='package-title'>" + dr1["category_name"] + "</h3>" +
                                "</div>" +
                            "</div>" +
                          "</div>";
            }
            con.Close();

            con.Open();
            string q2 = "SELECT * FROM package_info WHERE isDeleted = 0 AND category_id='" + CategoryId + "'";
            SqlCommand cmd2 = new SqlCommand(q2, con);
            SqlDataReader dr2 = cmd2.ExecuteReader();
            while (dr2.Read())
            {
                PackageInfo +=
                "<div class='col-lg-3 col-sm-6 mb-5'>" +
                    "<div class='image-tour position-relative'>" +
                        "<img src=\"" + ResolveUrl("~/Uploaded_Images/Packages/" + dr2["package_photo"]) + "\" alt='' class='img-fluid' style='height:200px; border-radius:10px'/>" +
                        "<p><span class='fa fa-tags'></span><span>" + dr2["package_price"] + "</span></p>" +
                    "</div>" +
                    "<div class='package-info'>" +
                        "<h5 class='my-2'>" + dr2["package_name"] + "</h5>" +
                        "<p class=''>" + dr2["package_description"] + "</p>" +
                        "<ul class='listing mt-3'>" +
                            "<li><span class='fa fa-clock-o mr-2'></span>Duration : <span>" + dr2["package_days"] + "<a href ='PackageDetail.aspx?P_Id=" + dr2["package_id"] + "' style='float:right'>Read More</a></span></li>" +
                        "</ul>" +
                    "</div>" +
                "</div>";
            }
            con.Close();
        }
    }
}
