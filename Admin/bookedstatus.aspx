<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="bookedstatus.aspx.cs" Inherits="Tours.Admin.bookedstatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="colspan 12">
        <div class="col-md-12 col_9">

            <div class="map_container">
                <div id="vmap">
                    <center>
                    <form id="form1" runat="server">
                        <br />
                        <asp:DropDownList ID="statuss" runat="server">
                            <asp:ListItem>approved</asp:ListItem>
                            <asp:ListItem>complete</asp:ListItem>
                            <asp:ListItem>reject</asp:ListItem>
                        </asp:DropDownList>
                        <br />
                        <br />
                        <asp:Button ID="submit" runat="server" Text="Submit" OnClick="statusinsert" />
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
