<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin_Page.Master" AutoEventWireup="true" CodeBehind="editpackage.aspx.cs" Inherits="Tours.Admin.editpackage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="colspan 12">
    <div class="col-md-12 col_9">

        <div class="map_container">
            <div id="vmap">
                <center>
                     <form id="form1" runat="server">
                         
                        
                    
                    <asp:DropDownList ID="catid" runat="server" DataSourceID="SqlDataSource1" DataTextField="category_name" DataValueField="category_id">
                        <asp:ListItem>Enter Catery_Name</asp:ListItem>

                    </asp:DropDownList>
                    <br />
                    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT [category_id], [category_name] FROM [category]" ProviderName="<%$ ConnectionStrings:ConnectionString.ProviderName %>"></asp:SqlDataSource>
                    <br />
                    <asp:TextBox ID="pname" runat="server" Width="190px" required="" />
                    <br />
                    <br />
                    <asp:TextBox ID="sdate" runat="server" required=""/>
                    <br />
                    <br />
                    <asp:TextBox ID="edate" runat="server" required=""/>
                    <br />
                    <br />
                    <asp:TextBox ID="pdays" runat="server" required="" />
                    <br />
                    <br />
                    <asp:TextBox ID="pnights" runat="server" required=""/>
                    <br />
                    <br />
                    <asp:TextBox ID="pprices" runat="server" required="" />
                    <br />
                    <br />
                    <asp:TextBox ID="pdesc" runat="server" required="" />
                    <br />
                    <br />
                    <asp:FileUpload ID="editimage" runat="server" />
                    <br />
                    <br />
                    <asp:Image ID="imageupload" runat="server" Height="200px" Width="200px" />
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
