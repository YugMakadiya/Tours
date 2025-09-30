using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Tours.User;

namespace Tours
{
    public class General
    {
    
        public static void Change_Title(Page CurrentPage, String NewTitle)
        {
            MasterPage MasterPageControl = CurrentPage.Master;
                    
            Literal OldTitle = (Literal)MasterPageControl.FindControl("Title");
            OldTitle.Text = NewTitle + " : Pro Travel Agency";
            
            HyperLink ActivePageLink = (HyperLink)MasterPageControl.FindControl(NewTitle.Replace(" ", String.Empty) + "Hyper");
            if (ActivePageLink != null)
            {
                ActivePageLink.CssClass = "packages-active";
            } 
            
        }

    }

    public class SQLCmd
    {
        public static String ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\admin\\Desktop\\EnS micro project\\inter-5 program\\Tours\\App_Data\\Main_Database.mdf\";Integrated Security=True";
        readonly static SqlConnection Conct = new SqlConnection(ConnectionString);
        
        public static SqlDataReader TableReader(String TableName)
        {
            Conct.Close();
            Conct.Open();

            SqlCommand Cmd = new SqlCommand("SELECT * FROM " + TableName + " WHERE isDeleted=0;", Conct);
            SqlDataReader ColumnData = Cmd.ExecuteReader();

            return ColumnData;
        }

        public static SqlDataReader ExecuteSelect(String Query)
        {
            Conct.Open();

            SqlCommand Cmd = new SqlCommand(Query, Conct);
            SqlDataReader ColumnData = Cmd.ExecuteReader();

            return ColumnData;
        }

        public static void CloseConnection()
        {
            Conct.Close();
        }
    }
}