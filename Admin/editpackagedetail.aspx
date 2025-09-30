<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="editpackagedetail.aspx.cs" Inherits="Tours.Admin.editpackagedetail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="colspan 12">
    <div class="col-md-12 col_9">


        <div class="map_container">
            <div id="vmap">
                <center>
                    <form id="form1" runat="server">
                        <h4>Day</h4>
                        <asp:TextBox ID="day" runat="server" Width="190px" />
                        <br />
                        <br />
                        <h4>Breakfast</h4>
                        <asp:TextBox ID="Breackfast" runat="server" Width="190px" />
                        <br />
                        <br />
                        <h4>Lunch</h4>
                        <asp:TextBox ID="Lunch" runat="server" Width="190px" />
                        <br />
                        <br />
                        <h4>Dinner</h4>
                        <asp:TextBox ID="Dinner" runat="server" Width="190px" />
                        <br />
                        <br />
                        <h4>Night Stay</h4>
                        <asp:TextBox ID="Night_Stay" runat="server" Width="190px" />
                        <br />
                        <br />
                        <h4>Itinerary</h4>
                        <asp:TextBox ID="Description" placeholder="desc" runat="server" Width="190px" />
                        <br />
                        <br />
                        <asp:Button ID="submit" runat="server" OnClick="insertdb" Text="UpdateDetail" />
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
