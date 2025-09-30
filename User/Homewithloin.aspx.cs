using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tours.User
{
    public partial class Homewithloin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Panel NavbarBgPanel = (Panel)this.Master.FindControl("Panel_NavbarBg");
            NavbarBgPanel.Visible = false;

            General.Change_Title(this.Page, "Home");
        }
    }
}