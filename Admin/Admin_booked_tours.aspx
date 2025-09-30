<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="Admin_booked_tours.aspx.cs" Inherits="Tours.Admin.Admin_booked_tours" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="colspan 12">
        <div class="col-md-12 col_9">

            <div class="map_container">
                <div id="vmap">
                    <center>
                        <br>

                       <%Response.Write(mydata); %>
                    
                    </center>
                </div>
            </div>
        </div>

        <div class="clearfix"></div>
    </div>
</asp:Content>
