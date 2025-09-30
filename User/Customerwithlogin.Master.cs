using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.User
{
    public partial class Customerwithlogin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["customer_id"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
}