<%@ Page Title="Home Page" Language="VB" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="Timesheet_2._0._Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
      <meta name="viewport" content="width=device-width, initial-scale=1">
  <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
  <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquerymin.js"></script>
  <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
<title>Mr. Packager</title>
<link rel="stylesheet" href="Site.css" />
<style>
    body
    {
        background-color:#222 !important;
    }
    h2, .h2 {
    font-size: 36px !important;
    transform: rotate(-35deg) !important;
    position: relative !important;
    top: -80px !important;
    color: #e91111 !important;
    left: -90px !important;
}
    
                .flex1 {
            float: left;
            width: 33.33%;
            padding: 10px;
            box-sizing: border-box;
         }
         .flex::after {
            content: "";
            clear: both;
            display: table;
         }
    
</style>
</head>
    <layouttemplate>
        <div class="box">
                            <h2>Timesheet 2.0</h2>
        <asp:Image ID="imgTCSlogo" runat="server" ImageUrl="~/Images/tcs.png" 
               style="/* height: 151px; *//* width: 100px; *//* margin-top: 50%; */display: block;margin-left: auto;margin-right: auto;width: 80%;padding-top: 50px"/>
            <div class="content">
                    <form id="form1" runat="server">
                        <div class="flex">
                            <div class="flex1">
                            <asp:dropdownlist class="btn btn-primary dropdown-toggle" runat="server" type="button" id ="combobox1" data-toggle="dropdown">
    </asp:dropdownlist>
                              </div>   <div class="flex1">
                         <asp:dropdownlist class="btn btn-primary dropdown-toggle" runat="server" type="button" id ="combobox2" data-toggle="dropdown">
    </asp:dropdownlist> </div>   <div class="flex1">
                         <asp:dropdownlist class="btn btn-primary dropdown-toggle" runat="server" type="button" id ="combobox3" data-toggle="dropdown">
    </asp:dropdownlist> </div>  
                            </div>
                <asp:button class="btn" id="LoginButton" runat="server" commandname="Login"  text="Proceed" validationgroup="Login1"></asp:button>
                <br>

                <asp:literal id="FailureText2" runat="server" enableviewstate="False"></asp:literal>
                <center>
 <%--   <asp:Button ID="btnShowPopup" runat="server" Text="Show Popup" OnClick="ShowPopup"
        CssClass="btn btn-info btn-lg" />--%>
</center>
<!-- Bootstrap -->
<script type="text/javascript" src='https://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.8.3.min.js'></script>
<script type="text/javascript" src='https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/3.0.3/js/bootstrap.min.js'></script>
<link rel="stylesheet" href='https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/3.0.3/css/bootstrap.min.css'
    media="screen" />
<!-- Bootstrap -->
<!-- Modal Popup -->
<div id="MyPopup" class="modal fade" role="dialog">
    <div class="modal-dialog">
        <!-- Modal content-->
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">
                    &times;</button>
                <h4 class="modal-title">
                </h4>
            </div>
            <div class="modal-body">
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-danger" data-dismiss="modal">
                    Close</button>
            </div>
        </div>
    </div>
</div></div>
        <script>
            function ShowPopup(title, body) {
                $("#MyPopup .modal-title").html(title);
                $("#MyPopup .modal-body").html(body);
                $("#MyPopup").modal("show");
            }
        </script>
</form>
        </div>
    </layouttemplate>
</html>
