<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Tours.User.Login" %>

<asp:Content ID="LoginHead" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="LoginBody" ContentPlaceHolderID="body" runat="server">

    <section class="py-5">
        <div class="container py-lg-1 py-sm-3">
            
            <form runat="server" id="LoginForm">
                <div class="row justify-content-center">
                    <div class="col-lg-6 col-md-6">

                        <div class="row">
                            <div class="form-group contact-forms col-lg-6 col-md-6 login-button">
                                <asp:Button runat="server" ID="LoginButton" CssClass="form-control active-panel" OnClick="Login_Enable" Text="Login" />
                            </div>
                            <div class="form-group contact-forms col-lg-6 col-md-6 register-button">
                                <asp:Button runat="server" ID="RegisterButton" CssClass="form-control" OnClick="Register_Enable" Text="Register" />
                            </div>
                        </div>

                        <asp:Panel runat="server" ID="LoginPanel" Visible="true">
                            <div class="form-group contact-forms">
                                <asp:TextBox runat="server" ID="LoginUsername" CssClass="form-control" placeholder="Username" />
                            </div>
                            <div class="form-group contact-forms">
                                <asp:TextBox runat="server" ID="LoginPassword" CssClass="form-control" placeholder="Password" TextMode="Password" />
                            </div>
                            <asp:Button runat="server" ID="LoginSubmit" Text="Submit" CssClass="btn btn-block sent-butnn" OnClick="Login_User" />
                        </asp:Panel>

                        <asp:Panel runat="server" ID="RegisterPanel" Visible="false">
                            <div class="form-group contact-forms">
                                <asp:TextBox runat="server" ID="RegisterFullName" CssClass="form-control" placeholder="Full Name" />
                            </div>

                            <div class="form-group contact-forms">
                                <asp:TextBox runat="server" ID="RegisterEmail" CssClass="form-control" placeholder="Email" TextMode="Email" />
                            </div>

                            <div class="form-group contact-forms">
                                <asp:TextBox runat="server" ID="RegisterPhNo" CssClass="form-control" placeholder="Phone Number" TextMode="Number" />
                            </div>
                            <div class="form-group contact-forms">
                                <asp:TextBox runat="server" ID="Registerage" CssClass="form-control" placeholder="Age" TextMode="Number" />
                            </div>

                            <div class="form-group contact-forms">
                                <asp:DropDownList runat="server" ID="RegisterGender" CssClass="col-12" >
                                    <asp:ListItem>Select Gender</asp:ListItem>
                                    <asp:ListItem>Male</asp:ListItem>
                                    <asp:ListItem>Female</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="form-group contact-forms">
                                <asp:TextBox runat="server" ID="RegisterUsername" CssClass="form-control" placeholder="Username" />
                            </div>

                            <div class="form-group contact-forms">
                                <asp:TextBox runat="server" ID="RegisterPassword" CssClass="form-control" placeholder="Password" />
                            </div>
                            <asp:Button runat="server" ID="RegisterSubmit" Text="Submit" CssClass="btn btn-block sent-butnn" OnClick="Register_User" />
                        </asp:Panel>

                    </div>
                </div>
            </form>
        
        </div>
    </section>

</asp:Content>
