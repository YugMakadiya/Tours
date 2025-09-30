<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="editcategory.aspx.cs" Inherits="Tours.Admin.editcategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="colspan 12">
        <div class="col-md-12 col_9">


            <div class="map_container">
                <div id="vmap">
                    <center>
                        <form id="form1" runat="server">

                            <asp:TextBox ID="editcat" runat="server" Width="190px" />
                            <br />
                            <br />
                            <asp:FileUpload ID="editimage" runat="server" />
                            <br />
                            <asp:Image ID="imageupload" runat="server" Height="200px" Width="200px" />
                            <br />
                            <br />
                            <br />
                            <asp:Button ID="submit" runat="server" OnClick="insertdb" Text="Update Category" />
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
