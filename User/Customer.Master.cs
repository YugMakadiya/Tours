using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.User
{
    public partial class Customer : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["customer_id"]== null)
            {
                nologin.Visible = true;
            }
            else
            {
                withlogin.Visible = true;
                nologin.Visible = false;
            }
        }
    }
}