<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeBehind="Packages.aspx.cs" Inherits="Tours.User.Packages" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
    <%Response.Write(bgimage); %>
    <section class="packages pt-5">
        <div class="container py-lg-4 py-sm-3">
		<h2 class="heading text-capitalize text-center"> Discover our tour packages</h2>
            <br /><br />
		<div class="row">
    <%Response.Write(PackageInfo); %>
            </div>
            </div>
        </section>
</asp:Content>
