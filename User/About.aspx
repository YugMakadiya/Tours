<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="Tours.User.About" %>

<asp:Content ID="About_Head" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="About_Body" ContentPlaceHolderID="body" runat="server">
    
    <!-- explore w/us and stats -->
    <section class="about py-5">
        <div class="container py-lg-5 py-sm-4">
            <div class="row">
                <div class="col-lg-6 about-left">
                    <h3 class="mt-lg-3">We will take you to the Top destination in the world, <strong>Explore with us!</strong></h3>
                    <p class="mt-4">
                        At our tours agency, we are dedicated to providing exceptional travel experiences tailored to your unique preferences. 
                    With a passion for exploring new destinations and a commitment to outstanding customer service, our expert team ensures every trip is carefully crafted to meet your needs and exceed your expectations. 
                    Whether you’re seeking an adventurous getaway, a relaxing retreat, or a cultural exploration, we are here to make your travel dreams come true.
                    </p>
                </div>
                <div class="col-lg-6 about-right text-lg-right mt-lg-0 mt-5">
                    <img src="images/about.jpg" alt="" class="img-fluid abt-image" />
                </div>
            </div>
            <div class="row mt-5 text-center">
                <div class="col-lg-3 col-6">
                    <div class="counter">
                        <span class="fa fa-smile-o"></span>
                        <!-- add dynamic counter -->
                        <div class="timer count-title count-number">
                            <asp:Literal runat="server" ID="NoOfCustomers"/><%Response.Write(totalcustomer); %></div>
                        <p class="count-text text-uppercase">happy customers</p>
                    </div>
                </div>

                <div class="col-lg-3 col-6">
                    <div class="counter">
                        <span class="fa fa-users"></span>
                        <!-- add dynamic counter -->
                        <div class="timer count-title count-number">
                            <asp:Literal runat="server" ID="NoOfOrders"/><%Response.Write(completedtrips); %></div>
                        <p class="count-text text-uppercase">Tours till now </p>
                    </div>
                </div>

                <div class="col-lg-3 col-6 mt-lg-0 mt-5">
                    <div class="counter">
                        <span class="fa fa-ship"></span>
                        <!-- add dynamic counter -->
                        <div class="timer count-title count-number">
                            <asp:Literal runat="server" ID="NoOfDestinations"/><%Response.Write(totaldestination); %></div>
                        <p class="count-text text-uppercase">destinations</p>
                    </div>
                </div>

                <div class="col-lg-3 col-6 mt-lg-0 mt-5">
                    <div class="counter">
                        <span class="fa fa-users"></span>
                        <!-- add dynamic counter -->
                        <div class="timer count-title count-number">
                            <asp:Literal runat="server" ID="NoOfPackages"/><%Response.Write(totalpackage); %></div>
                        <p class="count-text text-uppercase">available packages</p>
                    </div>
                </div>

            </div>
        </div>
    </section>
    <!-- // explore w/us and stats -->

    <!-- why choose us -->
    <section class="choose" id="choose">
        <div class="overlay-all py-5">
            <div class="container py-lg-5 py-sm-4">
                <h2 class="heading text-capitalize text-center mb-lg-5 mb-4">Why Choose Us</h2>
                <div class="edu-exp-grids">
                    <div class="row text-center">
                        <div class="col-lg-4 inner-pvt-wrap">
                            <div class="inner-sec-grid">
                                <span class="fa fa-gift"></span>
                                <h4 class="mt-md-4 mt-2">Extraordinary</h4>
                                <p class="mt-3">Experience the Extraordinary with us. Choose our agency for personalized, insider tours that turn travel dreams into reality. Our expert guides and exceptional service ensure unforgettable adventures tailored just for you.</p>
                            </div>
                        </div>
                        <div class="col-lg-4 inner-pvt-wrap">
                            <div class="inner-sec-grid">
                                <span class="fa fa-gift"></span>
                                <h4 class="mt-md-4 mt-2">Accomodation</h4>
                                <p class="mt-3">At Pro Tours Agency, we provide top-notch accommodations that blend comfort, convenience, and charm. From luxurious hotels to cozy bed-and-breakfasts, our options suit every preference and budget.</p>
                            </div>
                        </div>
                        <div class="col-lg-4 inner-pvt-wrap">
                            <div class="inner-sec-grid">
                                <span class="fa fa-gift"></span>
                                <h4 class="mt-md-4 mt-2">Expert Agents</h4>
                                <p class="mt-3">Our seasoned travel agents offer unparalleled expertise to craft your ideal itinerary. With their extensive experience, meticulous attention to detail and personalized service, you will have a seamless and unforgettable travel experience.</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!-- // why choose us -->

</asp:Content>
