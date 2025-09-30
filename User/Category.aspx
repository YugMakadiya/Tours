<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeBehind="Category.aspx.cs" Inherits="Tours.User.PackageDetails1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">

    <form runat="server">
        <section class="packages py-5">
            <div class="container py-lg-4 py-sm-3">
                <h3 class="heading text-capitalize text-center">Discover our tour packages</h3>
                <p class="text mt-2 mb-5 text-center">Explore our diverse range of tour packages. From adventure-filled excursions to relaxing retreats, discover the perfect itinerary for your next journey.</p>
                <div class="row">

                    <% Response.Write(Printcategory); %>
                </div>
            </div>
        </section>
    </form>
</asp:Content>
