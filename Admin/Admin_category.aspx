<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="Admin_category.aspx.cs" Inherits="Tours.Admin.Admin_category" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="colspan 12">
        <div class="col-md-12 col_9">

            <div class="map_container">
                <div id="vmap">
                    <asp:HyperLink ID="addcategory" runat="server" NavigateUrl="addcategory.aspx" Text="Add Category" Style="float:right;" /><br /> <br />
                    <asp:HyperLink ID="viewdeletedcategory" runat="server" NavigateUrl="deletedcategory.aspx" Text="Deleted Category" style="float:right" /> 
                    <%Response.Write(mydata); %>
                    


                </div>
            </div>
        </div>

        <div class="clearfix"></div>
    </div>
</asp:Content>
