<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="addcategory.aspx.cs" Inherits="Tours.Admin.addcategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="colspan 12">
        <div class="col-md-12 col_9">


            <div class="map_container">
                <div id="vmap">
                    <center>
                        <form id="form1" runat="server">


                            <asp:TextBox ID="pname" runat="server" placeholder="Enter name" Width="190px" required="" />
                            <br />
                            <br />
                            <asp:FileUpload ID="img" runat="server" required="" />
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
