using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Tours.Admin;

namespace Tours.User
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            General.Change_Title(this.Page, "Login");
        }

        protected void Login_Enable(object sender, EventArgs e)
        {
            Customer MasterPage = (Customer)this.Master;
            Literal Title = (Literal)MasterPage.FindControl("Title");
            Title.Text = Title.Text.Replace("Register", "Login");

            LoginButton.CssClass = "form-control active-panel";
            RegisterButton.CssClass = "form-control";
            LoginPanel.Visible = true;
            RegisterPanel.Visible = false;
        }
        
        protected void Register_Enable(object sender, EventArgs e)
        {
            Customer MasterPage = (Customer)this.Master;
            Literal Title = (Literal)MasterPage.FindControl("Title");
            Title.Text = Title.Text.Replace("Login", "Register");

            LoginButton.CssClass = "form-control";
            RegisterButton.CssClass = "form-control active-panel";
            RegisterPanel.Visible = true;
            LoginPanel.Visible = false;
        }

        protected void Login_User(object sender, EventArgs e)
        {
            string un = LoginUsername.Text.ToString();
            string pw = LoginPassword.Text.ToString();
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();

            string q = "select * from customer_info where customer_username='" + un + "' and customer_password='" + pw + "'";

            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                Session["customer_id"] = dr[0];
                Response.Redirect("Home.aspx");
            }
            else
            {
                Response.Write("<script>alert('Invalid username or password')</script>");
            }

            con.Close();
        }

        protected void Register_User(object sender, EventArgs e) 
        {
            string name, username, password,email, gender;
            long age, phno;
            name= RegisterFullName.Text.ToString();
            username= RegisterUsername.Text.ToString();
            password= RegisterPassword.Text.ToString();
            email= RegisterEmail.Text.ToString();
            gender= RegisterGender.SelectedValue.ToString();
            age = Convert.ToInt64(Registerage.Text);
            phno = Convert.ToInt64(RegisterPhNo.Text);
            SqlConnection con = new SqlConnection(Databasestring.constr);
            con.Open();
            string q = "Insert into customer_info values('" + name + "','" + username + "','" + password + "','" + phno + "','" + email + "','" + age + "','" + gender + "','0')";
            SqlCommand cmd = new SqlCommand(q, con);
            int dr = cmd.ExecuteNonQuery();
            if (dr > 0)
            {
                Response.Write("<script>alert('Registration Sucessfully')</script>");

            }
            else
            {
                Response.Write("<script>alert('Error')</script>");
            }
            con.Close();
        }
    }
}