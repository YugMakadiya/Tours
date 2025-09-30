<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeBehind="Booking.aspx.cs" Inherits="Tours.User.Booking" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">

    

        <section class="contact py-5">
    <div class="container py-lg-5 py-sm-4">
        <h2 class="heading text-capitalize text-center mb-lg-5 mb-4">Book Your Tour</h2>
        <div class="contact-grids">
            <div class="row">
                <div class="col-lg-7 contact-left-form">
                    <form action="#" method="post" class="row" runat="server">
                        <div class="col-sm-6 form-group contact-forms">
                            <asp:TextBox ID="name" runat="server" class="form-control" placeholder="Name" required=""/>
                        </div>
                        <div class="col-sm-6 form-group contact-forms">
                            <asp:TextBox ID="email" runat="server" class="form-control" placeholder="Email" required=""/>
                        </div>
                        <div class="col-sm-6 form-group contact-forms">
                            <asp:TextBox ID="phone" runat="server" class="form-control" placeholder="Phone" required=""/>
                        </div>
                        <div class="col-sm-6 form-group contact-forms">
                            <asp:TextBox ID="startdate" runat="server" class="form-control" placeholder="startDate" required="" disabled="disabled"/>
                        </div>
                        <div class="col-sm-6 form-group contact-forms">
                            <asp:TextBox ID="enddate" runat="server" class="form-control" placeholder="endDate" required="" disabled="disabled"/>
                        </div>
                        <div class="col-sm-6 form-group contact-forms">
                            <asp:TextBox ID="members" runat="server" class="form-control" placeholder="Members" required=""/>
                        </div>
                       
                        <div class="col-md-12 form-group contact-forms">
                             <asp:TextBox ID="spnote" runat="server" class="form-control" placeholder="Message"/>
                        </div>
                        <div class="col-md-12 booking-button">
                            <asp:Button ID="booksubmit" runat="server" CssClass="btn btn-block sent-butnn" Text="Book Now" OnClick="insertorder"/>
                        </div>
                    </form>
                </div>
                

                   <%Response.Write(tourdescription); %>

                
            </div>
        </div>
    </div>
</section>


</asp:Content>

