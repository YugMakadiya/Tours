using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class editpackagedetail : System.Web.UI.Page
    {
        string pacdetid, dayno;
        protected void Page_Load(object sender, EventArgs e)
        {
            pacdetid = Request.QueryString["packagedetailid"];
            dayno = Request.QueryString["day"];


            if (!IsPostBack)
            { 
                SqlConnection con = new SqlConnection(Databasestring.constr);
                con.Open();
                string q = "select * from package_detail where package_detail_id='" + pacdetid + "' AND day='"+dayno+"'";
                SqlCommand cmd = new SqlCommand(q, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    day.Text = dr["day"].ToString();
                    Breackfast.Text = dr["breakfast"].ToString();
                    Lunch.Text = dr["lunch"].ToString();
                    Dinner.Text = dr["dinner"].ToString();
                    Night_Stay.Text = dr["night_stay"].ToString();
                    Description.Text = dr["description"].ToString();
                }
                con.Close();
            }
        }
        protected void insertdb(object sender, EventArgs e)
        {
            string dayy, fast, lunchh, dinnerr, night, description;
            dayy = day.Text.ToString();
            fast = Breackfast.Text.ToString();
            lunchh = Lunch.Text.ToString();
            dinnerr= Dinner.Text.ToString();
            night = Night_Stay.Text.ToString();
            description = Description.Text.ToString();


            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "update package_detail SET day='" + dayy + "',breakfast='" + fast + "',lunch='" + lunchh + "',dinner='" + dinnerr + "',night_stay='" + night + "',description='" + description + "' where package_detail_Id='" + pacdetid +"'";
            SqlCommand cmd = new SqlCommand(q, con); 
            int r = cmd.ExecuteNonQuery();
            if (r > 0)
            {
                Response.Redirect("Admin_packages.aspx");
            }
            else
            {
                Response.Write("<script>alert('Error');</script>");
            }
            
            Response.Write(q);
            con.Close();
            
        } 

       
    }
}