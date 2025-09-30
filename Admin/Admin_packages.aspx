<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="Admin_packages.aspx.cs" Inherits="Tours.Admin.admin_packages" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="colspan 12">
        <div class="col-md-12 col_9">

            <div class="map_container">
                <div id="vmap" >
                    <asp:HyperLink ID="addpackage" runat="server" NavigateUrl="addpackage.aspx" Text="Add Package" style="float:right;" /> <br /><br />                   
                    <asp:HyperLink ID="viewdeletedpackage" runat="server" NavigateUrl="deletedpackages.aspx" Text="Deleted Packages" style="float:right" /> 
                    <% Response.Write(mydata); %>
                    
                
                </div>
            </div>
        </div>

        <div class="clearfix"></div>
    </div>
</asp:Content>
