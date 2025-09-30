<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="Tours.User.Home" %>

<asp:Content ID="Home_Head" ContentPlaceHolderID="head" runat="server">
    <link href="css/css_slider.css" type="text/css" rel="stylesheet" media="all">
</asp:Content>


<asp:Content ID="Home_Body" ContentPlaceHolderID="body" runat="server">

    <!-- main image slides -->
    <section class="banner-spvt" id="home">
        <div class="csslider infinity" id="slider1">
            <input type="radio" name="slides" checked="checked" id="slides_1" />
            <input type="radio" name="slides" id="slides_2" />
            <input type="radio" name="slides" id="slides_3" />
            <input type="radio" name="slides" id="slides_4" />
            <ul>
                <li>
                    <div class="banner-top">
                        <div class="overlay">
                            <div class="container">
                                <div class="banner-info">
                                    <h3 class="text-wh">Never let your memories be greater than your dreams.</h3>
                                </div>
                            </div>
                        </div>
                    </div>
                </li>
                <li>
                    <div class="banner-top1">
                        <div class="overlay">
                            <div class="container">
                                <div class="banner-info">
                                    <h3 class="text-wh">It is better to travel than to arrive. Let's Be Adventurers.</h3>
                                </div>
                            </div>
                        </div>
                    </div>
                </li>
                <li>
                    <div class="banner-top2">
                        <div class="overlay">
                            <div class="container">
                                <div class="banner-info">
                                    <h3 class="text-wh">Never let your memories be greater than your dreams.</h3>
                                </div>
                            </div>
                        </div>
                    </div>
                </li>
                <li>
                    <div class="banner-top3">
                        <div class="overlay	">
                            <div class="container">
                                <div class="banner-info">
                                    <h3 class="text-wh">It is better to travel than to arrive. Let's Be Adventurers.</h3>
                                </div>
                            </div>
                        </div>
                    </div>
                </li>
            </ul>
            <div class="arrows">
                <label for="slides_1"></label>
                <label for="slides_2"></label>
                <label for="slides_3"></label>
                <label for="slides_4"></label>
            </div>
        </div>
    </section>
    <!-- // main image slides s-->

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
                        <div class="timer count-title count-number"><asp:Literal runat="server" ID="NoOfCustomers"/><%Response.Write(totalcustomer); %></div>
                        <p class="count-text text-uppercase">happy customers</p>
                    </div>
                </div>

                <div class="col-lg-3 col-6">
                    <div class="counter">
                        <span class="fa fa-users"></span>
                        <!-- add dynamic counter -->
                        <div class="timer count-title count-number"><asp:Literal runat="server" ID="NoOfOrders"/><%Response.Write(completedtrips); %></div>
                        <p class="count-text text-uppercase">Tours till now </p>
                    </div>
                </div>

                <div class="col-lg-3 col-6 mt-lg-0 mt-5">
                    <div class="counter">
                        <span class="fa fa-ship"></span>
                        <!-- add dynamic counter -->
                        <div class="timer count-title count-number"><asp:Literal runat="server" ID="NoOfDestinations"/><%Response.Write(totaldestination); %></div>
                        <p class="count-text text-uppercase">destinations</p>
                    </div>
                </div>

                <div class="col-lg-3 col-6 mt-lg-0 mt-5">
                    <div class="counter">
                        <span class="fa fa-users"></span>
                        <!-- add dynamic counter -->
                        <div class="timer count-title count-number">
                            <asp:Literal runat="server" ID="NoOfPackages"/><%Response.Write(totalpackage);%></div>
                        <p class="count-text text-uppercase">available packages</p>
                    </div>
                </div>

            </div>
        </div>
    </section>
    <!-- // explore w/us and stats -->

    <!-- how to plan -->
    <section class="book py-5">
        <div class="container py-lg-5 py-sm-3">
            <h2 class="heading text-capitalize text-center">How To Plan Your Trip</h2>
            <div class="row mt-5 text-center">
                <div class="col-lg-4 col-sm-6">
                    <div class="grid-info">
                        <div class="icon">
                            <span class="fa fa-map-signs"></span>
                        </div>
                        <h4>Pick Destination</h4>
                        <p class="mt-3">Start by choosing your dream destination to set the stage for your adventure.</p>
                    </div>
                </div>
                <div class="col-lg-4 col-sm-6 mt-sm-0 mt-5">
                    <div class="grid-info">
                        <div class="icon">
                            <span class="fa fa-calendar"></span>
                        </div>
                        <h4>Select Date</h4>
                        <p class="mt-3">Pick the travel dates that suit your schedule, and then immerse yourself in the experience.</p>
                    </div>
                </div>
                <div class="col-lg-4 col-sm-6 mt-lg-0 mt-5">
                    <div class="grid-info">
                        <div class="icon">
                            <span class="fa fa-gift"></span>
                        </div>
                        <h4>Enjoy the Trip</h4>
                        <p class="mt-3">Enjoy each moment of your journey,and then sit back and enjoy a well-organized, memorable trip.</p>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!-- // how to plan -->

    <!-- hot selling packages -->
    <section class="packages py-5">
        <div class="container py-lg-4 py-sm-3">
            <h3 class="heading text-capitalize text-center">Hot Selling Packages</h3>
            <p class="text mt-2 mb-5 text-center">Explore top picks to find the perfect trip that combines convenience and excitement,ensuring a memorable journey at an attractive price.</p>
            <div class="row">

                <div class="col-lg-3 col-sm-6 py-3">
                    <div class="image-tour position-relative">
                        <img src="images/p2.jpg" alt="" class="img-fluid" />
                        <p><span class="fa fa-tags"></span><span>20$</span></p>
                    </div>
                    <div class="package-info">
                        <h6 class="mt-1"><span class="fa fa-map-marker mr-2"></span>Los Angles, USA.</h6>
                        <h5 class="my-2">Sodales vel mauris</h5>
                        <p class="">Vestibulum tellus neque, et velit mauris at, augue.</p>
                        <ul class="listing mt-3">
                            <li><span class="fa fa-clock-o mr-2"></span>Duration : <span>10 Days</span></li>
                        </ul>
                    </div>
                </div>
            
            </div>
            <div class="view-package text-center mt-4">
                <a href="packages.html">View All Packages</a>
            </div>
        </div>
    </section>
    <!-- // hot selling packages -->

    <!-- enjoy the trip -->
    <section class="text-content">
        <div class="overlay-inner py-5">
            <div class="container py-md-3">
                <div class="test-info">
                    <h4 class="tittle">Enjoy The Trip</h4>
                    <p class="mt-3">
                        Planning your trip is just the beginning—once you're on your journey, embrace every moment with excitement and curiosity. Take time to immerse yourself in new cultures, savor local flavors, and explore unique attractions.
                    </p>
                    <div class="text-left mt-4">
                        <a href="booking.html">Book Now</a>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!-- // enjoy the trip -->

</asp:Content>
