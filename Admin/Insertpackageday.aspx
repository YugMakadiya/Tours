<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="Insertpackageday.aspx.cs" Inherits="Tours.Admin.Insertpackageday" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <% Response.Write(mydata); %>
    <div class="colspan 12">
    <div class="col-md-12 col_9">

        <div class="map_container">
            <div id="vmap">
                <center>
                     <form id="form1" runat="server">
                         

                    <br />
                    Enter Day : <asp:TextBox ID="pdday" runat="server" placeholder="Enter  Day" Width="190px" required="" />
                    <br />
                    <br />
                    Breakfast Place : <asp:TextBox ID="pdbreakfast" runat="server" placeholder="Breakfast" required=""/>
                    <br />
                    <br />
                    Lunch Place : <asp:TextBox ID="pdlunch" runat="server" placeholder="Lunch" required=""/>
                    <br />
                    <br />
                    Dinner Place : <asp:TextBox ID="pddinner" runat="server" placeholder="Dinner" required="" />
                    <br />
                    <br />
                    Night Stay : <asp:TextBox ID="pdnightstay" runat="server" placeholder="Night" required=""/>
                    <br />
                    <br />
                    Description : <asp:TextBox ID="pddescription" runat="server" placeholder="Description" required="" />
                    <br />
                    <br />    
                    <br />
                    <asp:Button ID="submit" runat="server" OnClick="insertdb" Text="Add" />
                    <br />
                    <br />
                    </form>
                </center>
            </div>
        </div>
    </div>

    <div class="clearfix"></div>
</div>

</asp:Content>
