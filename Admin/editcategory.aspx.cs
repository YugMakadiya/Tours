using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class editcategory : System.Web.UI.Page
    {

        public SqlConnection con = null;
        public string catId = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            catId = Request.QueryString["categoryid"];
            con = new SqlConnection(Databasestring.constr);
            con.Open();

            if (!IsPostBack)
            {
                string q = "select * from category where category_id='" + catId + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    editcat.Text = dr["category_name"].ToString();
                    imageupload.ImageUrl = "~/Uploaded_Images/Category/" + dr["category_image"] + "";
                    ViewState["imagename"] = dr["category_image"].ToString();
                }
            }
            con.Close();
        }
        protected void insertdb(object sender, EventArgs e)
        {
            string name, image;
            name = editcat.Text.ToString();
            if (editimage.FileName.ToString().Length==0)
            {
                image = ViewState["imagename"].ToString();
            }
            else
            {
                image = editimage.FileName.ToString();
                string folderpath = Server.MapPath("~/Uploaded_Images/Category/");
                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }
            }
            con.Open();
            string q = "update category SET category_name='" + name + "',category_image='" + image + "' where category_Id='" + catId + "'";
            SqlCommand cmd = new SqlCommand(q, con);
            int r = cmd.ExecuteNonQuery();
            if (r > 0)
            {
                Response.Write("<script>alert('Edit message sucessfully');</script>");
                Response.Redirect("Admin_category.aspx");
            }
            else
            {
                Response.Write("<script>alert('Error');</script>");
            }



            con.Close();


        }
    }
}