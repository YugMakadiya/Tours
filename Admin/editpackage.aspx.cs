using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Tours.Admin
{
    public partial class editpackage : System.Web.UI.Page
    {
        public SqlConnection con = null;
        public string pacId = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            pacId = Request.QueryString["packageid"];
            con = new SqlConnection(Databasestring.constr);
            con.Open();

            if (!IsPostBack)
            {
                string q = "select * from package_info where package_id='" + pacId + "'";
                SqlCommand cmd = new SqlCommand(q, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string cat_id = dr[0].ToString();
                    string q1 = "select * from category";
                    SqlCommand cmd1 = new SqlCommand(q1, con);
                    SqlDataReader dr1 = cmd1.ExecuteReader();
                    int i = 0;
                    catid.DataBind();
                    while(dr1.Read())
                    {
                        if (dr1[0].ToString()==cat_id)
                        {
                            catid.Items[i].Selected=true;
                        }
                        i++;
                    }

                    pname.Text = dr["package_name"].ToString();
                    sdate.Text = dr["package_starting_date"].ToString();
                    edate.Text = dr["package_ending_date"].ToString();
                    pdays.Text = dr["package_days"].ToString();
                    pnights.Text = dr["package_nights"].ToString();
                    pprices.Text = dr["package_price"].ToString();
                    pdesc.Text = dr["package_description"].ToString();
                    imageupload.ImageUrl = "~/Uploaded_Images/Packages/" + dr["package_photo"] + "";
                    ViewState["imagename"] = dr["package_photo"].ToString();
                }
            }
            con.Close();
        }
        protected void insertdb(object sender, EventArgs e)
        {
            string name, image, startdate, enddate,day,night,price, desc ,cat;
            
            name = pname.Text.ToString();
            startdate = sdate.Text.ToString();
            enddate = edate.Text.ToString();
            day = pdays.Text.ToString();
            night = pnights.Text.ToString();
            price = pprices.Text.ToString();
            desc = pdesc.Text.ToString();
            cat=catid.SelectedValue.ToString();
            if (editimage.FileName.ToString().Length == 0)
            {
                image = ViewState["imagename"].ToString();
            }
            else
            {
                image = editimage.FileName.ToString();
                string folderpath = Server.MapPath("~/Uploaded_Images/Packages/");
                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }
            }
            con.Open();
            string q = "update package_info SET category_id='"+cat+"',package_name='" + name + "',package_starting_date='" + startdate + "',package_ending_date='" + enddate + "',package_days='" + day + "',package_nights='" + night + "',package_price='" + price + "',package_description='" + desc + "',package_photo ='" + image + "'  where package_id='" + pacId + "'";
            SqlCommand cmd = new SqlCommand(q, con);
            int r = cmd.ExecuteNonQuery();
            if (r > 0)
            {
                Response.Write("<script>alert('Edit message sucessfully');</script>");
                Response.Redirect("Admin_packages.aspx");
            }
            else
            {
                Response.Write("<script>alert('Error');</script>");
            }



            con.Close();


        }
    }
}