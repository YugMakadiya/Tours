<%@ Page Title="" Language="C#" MasterPageFile="~/User/Customer.Master" AutoEventWireup="true" CodeBehind="Groupcustomerdetail.aspx.cs" Inherits="Tours.User.Groupcustomerdetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">

    <% int i = 1;
        while (i <= members)
        {
           
           %>
            <center>
            <div class='formdetailcss'>
            <form >
            <h4>Member</h4>
            Name<input type="text" name="name"  data-id="'+<%i %>+'"   runat="server" id="name" /><br/><br/>
            Pho no<input type="text" name="phno"  data-id="'+<%i %>+'"  runat ="server" id="phno" /><br/><br/>
            Email<input type="text" name="email"  data-id="'+<%i %>+'" runat="server" id="email" /><br/><br/>
            Age<input type="text" name="age"  data-id="'+<%i %>+'"     runat="server" id="age" /><br/><br/>
            Gender<input type="text" name="gender"  data-id="'+<%i %>+'" runat="server" id="gender" /><br/><br/>
            </form>
            </div>
            </center>   
             <%
                i++;
                }
             %>

    <form id="groupdetail" runat="server">
        <center>
            <div class="col-md-3 booking-button">
                <asp:Button ID="booksubmit" runat="server" CssClass="btn btn-block sent-butnn" Text="Submit Details" OnClick="insertorder" /> <br /><br />
            </div>
        </center>
    </form>
</asp:Content>
