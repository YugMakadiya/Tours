using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.Admin
{
    public partial class Insertpackageday : System.Web.UI.Page
    {
        public string mydata = "";
        public string packageid = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            packageid = Request.QueryString["packageid"];
        }
        protected void insertdb(object sender, EventArgs e)
        {
            string day, breakfast, lunch, dinner, nightstay, description;

            day=pdday.Text.ToString();
            breakfast = pdbreakfast.Text.ToString();  
            lunch=pdlunch.Text.ToString();
            dinner = pddinner.Text.ToString();  
            nightstay = pdnightstay.Text.ToString();
            description = pddescription.Text.ToString();



            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "Insert into package_detail values ('"+packageid+"','"+day+"','"+breakfast+"','"+lunch+"','"+dinner+"','"+nightstay+"','"+description+"')";
            SqlCommand cmd = new SqlCommand(q, con);
            int dr = cmd.ExecuteNonQuery();
            if (dr > 0)
            {
                Response.Redirect("Admin_packages.aspx");
            }
            else
            {
                Response.Write("<script> alert('Errror');</script>");
            }
          

            con.Close();


        }

    }
}