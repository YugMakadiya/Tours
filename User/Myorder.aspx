<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeFile="Myorder.aspx.cs" Inherits="Tours.User.Myorder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <div class="colspan 12">
        <div class="col-md-12 col_9">

            <div class="map_container">
                <div id="vmap">
                    <center>
                        <% Response.Write(mydata); %>
                        <%Response.Write(mydata2); %>
                    </center>
                </div>
            </div>
        </div>

        <div class="clearfix"></div>
    </div>
</asp:Content>
