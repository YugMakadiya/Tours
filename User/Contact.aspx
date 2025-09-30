<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="Tours.User.Contact" %>

<asp:Content ID="Contact_Head" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Contact_Body" ContentPlaceHolderID="body" runat="server">
    
    <!-- get in touch with us -->
    <section class="contact py-5">
        <div class="container py-lg-1 py-sm-3">
            <h2 class="heading text-capitalize text-center mb-sm-5 mb-4">Get In Touch with us</h2>  

            <div class="contact-grids mt-5">
                <div class="row">
                    <div class="col-lg-6 col-md-6 contact-left-form">
                        <form action="#" method="post">
                            <div class=" form-group contact-forms">
                                <input type="text" class="form-control" placeholder="Name" required="">
                            </div>
                            <div class="form-group contact-forms">
                                <input type="email" class="form-control" placeholder="Email" required="">
                            </div>
                            <div class="form-group contact-forms">
                                <input type="text" class="form-control" placeholder="Phone" required="">
                            </div>
                            <div class="form-group contact-forms">
                                <textarea class="form-control" placeholder="Message" rows="3" required=""></textarea>
                            </div>
                            <button class="btn btn-block sent-butnn">Send</button>
                        </form>
                    </div>
                    <div class="col-lg-6 col-md-6 contact-right pl-lg-5">
                        <h4>Do you have any questions about us? write to us.</h4>
                        <p class="mt-md-4 mt-2">
                            If you have any questions or need further information, please feel free to reach out to us. Our team is here to assist you with any inquiries you may have. We are dedicated to providing prompt and helpful responses to ensure you have all the information you need. Your satisfaction is our priority, and we look forward to hearing from you.
                        </p>
                        <h5 class="mt-lg-5 mt-3">Office Hours</h5>
                        <p class="mt-3">Monday to Friday : 09 am to 06 pm</p>
                        <p>Closed on Saturdays and Sundays</p>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!-- // get in touch with us -->

    

</asp:Content>
