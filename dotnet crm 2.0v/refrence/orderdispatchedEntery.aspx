<%@ Page Title="" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="OrderDispatchedEntry.aspx.cs" Inherits="SMRS.OrderDispatchedEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

<%--<script src="js/jquery-1.7.1.js" type="text/javascript"></script>
    <script src="js/chosen.jquery.js" type="text/javascript"></script>
    <link href="css/chosen.css" rel="stylesheet" type="text/css" />--%>
        <script src="js/chosen.jquery.js" type="text/javascript"></script>
    <link href="css/chosen.css" rel="stylesheet" type="text/css" />
<script type="text/javascript">



    $(function () {
        $("[id*=btnSave]").bind("click", function () {
            // alert("Enter Username Fields");
            var OrderDispatched = {};
            OrderDispatched.OrderId = $("[id*=ddlOrderNo]").val();
            OrderDispatched.Date = $("[id*=txtDate]").val();
            OrderDispatched.SendBy = $("[id*=ddlSendBy]").val();
            OrderDispatched.SenderName = $("[id*=txtSenderName]").val();
            OrderDispatched.Url = $("[id*=txtUrl]").val();
            OrderDispatched.Remark = $("[id*=txtRemark]").val();
            OrderDispatched.ConsignmentNo = $("[id*=txtConsignmentNo]").val();
           // alert("Select OrderNo Field");
            if ($("[id*=ddlOrderNo]").val() == "Select OrderNo") {
                alert("Select OrderNo Field");

                return false;
            }
            if (OrderDispatched.OrderId == '') {

                alert("select OrderId  Field");

                return false;

            }
            if (OrderDispatched.ConsignmentNo == '') {

                alert("EnterConsignmentNo Field");

                return false;

            }
            if (OrderDispatched.Date == '') {

                alert("Select Date ");

                return false;

            }
            if (OrderDispatched.SendBy == '') {

                alert("Enter SendBy Field");

                return false;

            }
            if (OrderDispatched.Url == '') {

                alert("Enter Url Field");

                return false;

            }
            if (OrderDispatched.SenderName == '') {

                alert("Enter SenderName Field");

                return false;

            }

            $.ajax({
                type: "POST",
                url: "OrderDispatchedEntry.aspx/OrderDispatchedCreation",
                data: '{OrderDispatched: ' + JSON.stringify(OrderDispatched) + '}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",


                success: function (response) {
                    if (response.d == "1") {
                        alert("Order Dispatched sucessfully");
                        window.location.reload();
                        return;
                    }
                    else if (response.d == "2") {
                        alert("OrderNo already exist..");
                        return;
                    }
                    else if (response.d == "3") {
                        alert("Bank  already exist..");
                        return;
                    }
                    else if (response.d == "-1") {
                        alert("Server Error..");
                        return;
                    }
                    //window.location.reload();
                },


                failure: function (response) {
                    alert(response.d);
                }


            });
            return false;
        });
    });
</script>


<%-- for show data in modal form --%>

  <script type='text/javascript'>
      function openModal1() {
          $('[id*=editmodal]').modal('show');
          //          $('#myModal').modal('show')
      }

      function GetSelectedRow1(lnk) {
          //Reference the GridView Row.
          var row = lnk.parentNode.parentNode;

          //Determine the Row Index.
          var message = "Row Index: " + (row.rowIndex - 1);

          //Read values from Cells.
          message += "\nCustomer Id: " + row.cells[0].innerHTML;
          // alert(message);

          document.getElementById("idedit").value = row.cells[0].innerHTML;



          setDropDownList(document.getElementById('<%=ddlordernoedit.ClientID %>'), row.cells[1].innerHTML);


          
//          var val0nameedit = row.cells[2].innerHTML;
//          var val1nameedit = val0nameedit.replace(/[&]nbsp[;]/gi, " ");
//          document.getElementById("txtnameedit").value = val1nameedit;
          setDropDownList(document.getElementById('<%=ddlsendbyedit.ClientID %>'), row.cells[5].innerHTML);

//          var val0dateedit = row.cells[2].innerHTML;
//          var val1dateedit = val0dateedit.replace(/[&]nbsp[;]/gi, " ");
//          document.getElementById("txtdateedit").value = val1dateedit;



          var val0accountedit = row.cells[6].innerHTML;
          var val1accountedit = val0accountedit.replace(/[&]nbsp[;]/gi, " ");
          document.getElementById("txtsendernameedit").value = val1accountedit;

          var val0branchedit = row.cells[7].innerHTML;
          var val1branchedit = val0branchedit.replace(/[&]nbsp[;]/gi, " ");
          document.getElementById("txturledit").value = val1branchedit;

          var val0branchedit0 = row.cells[9].innerHTML;
          var val1branchedit0 = val0branchedit0.replace(/[&]nbsp[;]/gi, " ");
          document.getElementById("txtremarkedit").value = val1branchedit0;



          var val0branchedit00 = row.cells[8].innerHTML;
          var val1branchedit00 = val0branchedit00.replace(/[&]nbsp[;]/gi, " ");
          document.getElementById("txtconsignmentnoedit").value = val1branchedit00;

          var val0branchedit22 = row.cells[4].innerHTML;
         // var val1branchedit22 = Date.parse(val0branchedit22);
          var mydate = val0branchedit22; // "2014-02-09";// new Date(val0branchedit22);

         // var date_format = new Date(mydate).toDateString("yyyy-MM-dd");

        //  document.getElementById("ddate").innerHTML = "2014-02-09"; // date_format;
         // var date = new Date('2/20/2015');
          document.getElementById("ddate").value = mydate;  //"2014-02-09";

         // document.getElementById("ddate").value = "2014-02-09";

          // alert(message);
          return false;
      }





      function setDropDownList(elementRef, valueToSetTo) {
          var isFound = false;


          for (var i = 0; i < elementRef.options.length; i++) {
              //              if (elementRef.options[i].value == valueToSetTo) {
              if (elementRef.options[i].value == valueToSetTo) {
                  // alert("yes");
                  elementRef.options[i].selected = true;
                  isFound = true;
              }
          }


          if (isFound == false)
              elementRef.options[0].selected = true;
      }


         </script>


         <%-- for edit  --%>
<script type="text/javascript">



    $(function () {
        $("[id*=btnedit]").bind("click", function () {
            //alert("Enter Username Fields");
            var OrderDispatched = {};
           


            OrderDispatched.Id = $("[id*=idedit]").val();
            OrderDispatched.OrderId = $("[id*=ddlordernoedit]").val();
           
            OrderDispatched.SendBy = $("[id*=ddlsendbyedit]").val();
            OrderDispatched.SenderName = $("[id*=txtsendernameedit]").val();
            OrderDispatched.Url = $("[id*=txturledit]").val();
            OrderDispatched.Remark = $("[id*=txtremarkedit]").val();
            OrderDispatched.ConsignmentNo = $("[id*=txtconsignmentnoedit]").val();
            OrderDispatched.Date = $("[id*=ddate]").val();


            if (OrderDispatched.Date == "") {

                alert("Select Date Field");

                return false;

            }
            if (OrderDispatched.OrderId == 'Select OrderNo') {

                alert("Select OrderId Field");

                return false;

            }
            if (OrderDispatched.ConsignmentNo == '') {

                alert("Enter ConsignmentNo");

                return false;

            }
            else if (OrderDispatched.Id == '') {
                alert("Select Unit Field");

                return false;
            }
            else if (OrderDispatched.SendBy == 'Select') {
                alert("Select SendBy Field");

                return false;
            } else if (OrderDispatched.Url == '') {
                alert("Enter Url  Field");

                return false;
            } 



            $.ajax({
                type: "POST",
                url: " OrderDispatchedEntry.aspx/OrderDispatchedEdit",
                data: '{ OrderDispatched: ' + JSON.stringify(OrderDispatched) + '}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",


                success: function (response) {
                    if (response.d == "1") {
                        alert("Order Dispatched Updated sucessfully");
                        window.location.reload();
                        return;
                    }
                    else if (response.d == "2") {
                        alert("OrderNo  no already exist..");
                        return;
                    }
                    else if (response.d == "3") {
                        alert("OrderNo  already exist..");
                        return;
                    }
                    else if (response.d == "-1") {
                        alert("Server Error..");
                        return;
                    }
                    //window.location.reload();
                },


                failure: function (response) {
                    alert(response.d);
                }


            });
            return false;
        });
    });
</script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<!--payment heading-->
                                                            <div class="breadcome-area ">
                <div class="container-fluid">
                    <div class="row">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                            <div class="breadcome-list single-page-breadcome">
                                <div class="row">
                                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                        <div class="breadcome-heading">
                                       
                                         <center> <h1 style="text-shadow: 0 0 2px #FF0000;">Dispatch Details Entry</h1></center> 
                                       <%--<center>  <h5 style="color:Red"> Note !! <b> Note !! <b>Before adding Customer , please make sure that you have added the required Route for new customer in Route Master. </b></h5></center>--%>
                                        </div>
                                    </div>
                                  
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
<!--payment heading-->
<%--<hr />
<h3 align="center" style="font-family: Georgia; color: #800080">USER MASTER</h3>
<hr />--%>
<div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="sparkline12-list">
                            <div class="sparkline12-hd">
                                <div class="main-sparkline12-hd">
                                  <%--  <h1>Choose Your Delivery Party</h1>--%>
                                </div>
                            </div>
                            <div class="sparkline12-graph">
                                <div class="basic-login-form-ad">
                                    <div class="row">
                                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                            <div class="all-form-element-inner">
                                            <%--    <form action="#">--%>
                                                  <div class="form-group-inner">
                                                        <div class="row">
                                                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                              <h4>Customer Type</h4>
                                                            <asp:DropDownList ID="ddlUserType2" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlUserType2_change" AutoPostBack="true" >  
                                                            <asp:ListItem Value="0">Select User Type</asp:ListItem>
                                                            <asp:ListItem Value="1">Patient</asp:ListItem>
                                                            <asp:ListItem Value="2">Distributor</asp:ListItem>
                                                            <asp:ListItem Value="3">Customer</asp:ListItem>
                                                          
                                                            </asp:DropDownList>
                                                             </div>
                                                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                  <%-- <script src="js/jquery-1.7.1.js" type="text/javascript"></script>--%>

                                                            <h4>Name(DIstributor / Customer / Patient)</h4>
                                                                <asp:DropDownList ID="ddlUName2" runat="server" class="chosen-select" OnSelectedIndexChanged="ddlUName2_change" AutoPostBack="true" Height="100%" Width="100%" >
<%--                                                                <asp:ListItem>Select One</asp:ListItem>
                                                                <asp:ListItem>Debasis</asp:ListItem>
                                                                <asp:ListItem>Sandeep</asp:ListItem>
                                                                <asp:ListItem>Padma</asp:ListItem>--%>
                                                                </asp:DropDownList>
                                                            </div>
<script type="text/javascript">
var config = {
'.chosen-select': {},
}
for (var selector in config) {
$(selector).chosen(config[selector]);
}
</script>
                                                           <%-- <div class="col-lg-9 col-md-9 col-sm-9 col-xs-12">--%>
                                                               <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                            <h4>Order No</h4>
                                                                <asp:DropDownList ID="ddlOrderNo" runat="server" Class="chosen-select" Width="100%">
                                                                </asp:DropDownList>
                                                            </div>
                                                                                                                        <script type="text/javascript">
var config = {
'.chosen-select': {},
}
for (var selector in config) {
$(selector).chosen(config[selector]);
}
</script>

                                                                     <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                            <h4>Date</h4>
                                                               <asp:TextBox ID="txtDate" runat="server" Text="" CssClass="form-control"  TextMode="Date" MaxLength="100"></asp:TextBox>
                                                            </div>
                                                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                            <h4>Send By</h4>
                                                             
                                                                <asp:DropDownList ID="ddlSendBy" runat="server" CssClass="form-control">
                                                                <asp:ListItem>Select</asp:ListItem>
                                                                <asp:ListItem>Postal</asp:ListItem>
                                                                <asp:ListItem>Courior</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                                <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                            <h4>Postal/courier Name</h4>
                                                                <asp:TextBox ID="txtSenderName" runat="server" Text="" CssClass="form-control" placeholder="Enter Sender Name Here" MaxLength="100"></asp:TextBox>
                                                            </div>
                                                                 <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                            <h4>consignment No</h4>
                                                                <asp:TextBox ID="txtConsignmentNo" runat="server" Text="" CssClass="form-control" placeholder="Enter Consignment Here" MaxLength="100"></asp:TextBox>
                                                            </div>
                                                                <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                            <h4>Url</h4>
                                                                <asp:TextBox ID="txtUrl" runat="server" Text="" CssClass="form-control" placeholder="Enter url Here" MaxLength="100"></asp:TextBox>
                                                            </div>
                                                                <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                            <h4>Remark </h4>
                                                                <asp:TextBox ID="txtRemark" runat="server" Text="" CssClass="form-control" placeholder="Enter Remark Here" MaxLength="100"></asp:TextBox>
                                                            </div>
                                                               
                                                         <%--   <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                                                            <h4>Phone No </h4>
                                                            
                                                           <asp:TextBox ID="txtPhone" runat="server" Text="" CssClass="form-control" placeholder="Enter Phone No " MaxLength="10" onkeypress="return /\d/.test(String.fromCharCode(event.keyCode || event.which))"    ></asp:TextBox>
                                                            
                                                            </div>--%>
                                                         
                                                        </div>
                                                    </div>
                             
                                            </div>
                                        </div>

                                     
                                                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-6 login-horizental cancel-wp pull-left form-bc-ele">
                                                           
                                                                       
                                                                        
                                                                         <asp:Button ID="btnSave" Text="Submit" runat="server"   CssClass="btn btn-sm btn-primary login-submit-cs"  />
                                                                          <%-- <asp:Button ID="btnCancel" Text="Reset" runat="server"    CssClass="btn btn-sm btn-primary " style="background-color:Red;" />--%>
                                                                      
                                                                <input id="btnCancel" type="button" value="Reset"  CssClass="btn btn-sm btn-primary login-submit-cs"  style="background-color:Red;padding: 10px 12px;"  />
                                                            </div>
                                                         
                                                        </div>
                                                    </div>
                                            </div>
                                        </div>
                                    </div>
                                   
                               <%-- </div>
                            </div>

                             
                        </div>
                    </div>--%>

                    <div class="container-fluid">



                     <div class="form-group-inner">
                                                        <div class="row">
                                                    
                                                          

                       <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12">
                                                            <h4>Customer Type</h4>
                                                            <asp:DropDownList ID="ddlUserType" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlUserType_change" AutoPostBack="true" >  
                                                            <asp:ListItem Value="0">Select User Type</asp:ListItem>
                                                            <asp:ListItem Value="1">Patient</asp:ListItem>
                                                            <asp:ListItem Value="2">Distributor</asp:ListItem>
                                                            <asp:ListItem Value="3">Customer</asp:ListItem>
                                                          
                                                            </asp:DropDownList>
                                                            </div>
                                                           <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12">
                                                            <h4>Name(DIstributor / Customer / Patient)</h4>
                                                                <asp:DropDownList ID="ddlUName" runat="server" Class="chosen-select" OnSelectedIndexChanged="ddlUName_change" AutoPostBack="true" >
<%--                                                                <asp:ListItem>Select One</asp:ListItem>
                                                                <asp:ListItem>Debasis</asp:ListItem>
                                                                <asp:ListItem>Sandeep</asp:ListItem>
                                                                <asp:ListItem>Padma</asp:ListItem>--%>
                                                                </asp:DropDownList>
                                                            </div>
                                                                                                                     <script type="text/javascript">
var config = {
'.chosen-select': {},
}
for (var selector in config) {
$(selector).chosen(config[selector]);
}
</script>

                                            </div>
                                        </div>

                                        <div class="form-group-inner">
                                                        <div class="row">
                                            <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12">
                                                            <h4>Consignment No</h4>
                                                                 <asp:TextBox ID="txtOrderNo" runat="server"  CssClass="form-control"></asp:TextBox>
                                                            </div>

                                                             <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12">
                                                             <p>Search by Phone</p>
                                                                <asp:TextBox ID="txtPhone" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                                                             <asp:HiddenField ID="HiddenFieldPhone" runat="server" />
                                                             </div>
                                                             <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12">
                                                             <h4>&nbsp</h4>
                                             <asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_click" CssClass="btn btn-sm btn-primary login-submit-cs"  />
                                               
                                                                             </div>
                                                             </div>
                                        </div>





    
   

                <div class="row">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="product-status-wrap drp-lst">
                          <%-- <h4>Grid View 1</h4>--%>
                            <div class="asset-inner">
                            <asp:GridView ID="gdvUnit" runat="server" 
                 CssClass="table  table-bordered table-hover"
                CellPadding="6" 
                CellSpacing="5" HorizontalAlign="Center" 

               ShowHeaderWhenEmpty="true" AutoGenerateColumns="false"  
                    ShowHeader="true" 
                    Font-Size="Small" 
               >
            <HeaderStyle BorderStyle="Solid" />
                     <Columns>
            <asp:BoundField ItemStyle-Width="150px" DataField="D_Id" HeaderText="Id" />
        <asp:BoundField ItemStyle-Width="150px" DataField="Order_Id" HeaderText="Order_Id" />
         <asp:BoundField ItemStyle-Width="150px" DataField="CustomerType" HeaderText="CustomerType" />
          <asp:BoundField ItemStyle-Width="150px" DataField="Name" HeaderText="Name" />

          <asp:BoundField ItemStyle-Width="150px" DataField="D_Date" HeaderText="Date" DataFormatString = "{0:yyyy/MM/dd}" />
        <asp:BoundField ItemStyle-Width="150px" DataField="Send_By" HeaderText="Send_By" />
         <asp:BoundField ItemStyle-Width="150px" DataField="Sender_Name" HeaderText="Postal/courier Name" />
        <%--  <asp:BoundField ItemStyle-Width="150px" DataField="Sender_Url" HeaderText="Url" />
--%>
<%--DataNavigateUrlFormatString='Sender_Url'--%>
           <asp:hyperlinkfield headertext="Sender_Url"
      datatextfield="Sender_Url"
      datanavigateurlfields="Sender_Url" 
      datanavigateurlformatstring="http://{0}" Target="_blank" />

          <asp:BoundField ItemStyle-Width="150px" DataField="consignment_No" HeaderText="Consignment_No" />
         
          <asp:BoundField ItemStyle-Width="150px" DataField="Remark" HeaderText="Remark" />
           

   <asp:TemplateField HeaderText="Edit">
            <ItemTemplate>
            <a href="#" id="myButtonedit" class="btn btn-primary"   onclick="openModal1();return GetSelectedRow1(this);True " >Edit</a>
                <%-- <asp:Button ID="Button1" runat="server" Text="Delete"     onclientclick="openModal();return " />--%>
            </ItemTemplate>
         
        </asp:TemplateField>  

                                                     <%--         <asp:TemplateField HeaderText="Action">
                                                              
                                                            <ItemStyle Width="120" />
                                                                <ItemTemplate >
                                                                <asp:LinkButton ID="lnkEdit" runat="server"  CommandArgument=' <%# Eval("SlNo")%>' CommandName="Select" OnClientClick="if(!confirm('Are you sure to want Edit')) return false;" ToolTip="Edit" CssClass="btn btn-primary btn-xs" style="    font-size: 11px;  padding: 3px 8px; background-color: #188ae2 !important;border: 1px solid #188ae2 !important;color: #fff !important;transition: box-shadow .28s cubic-bezier(.4, 0, .2, 1);"><i class="fa fa-pencil"></i>
                                                                    </asp:LinkButton>
                                                              
                                                                    <asp:LinkButton ID="lnkDelete" runat="server"  CommandArgument=' <%# Eval("SlNo")%>' OnClientClick="if (!confirm('Are you sure to want delete?')) return false;" CommandName="Delete" ToolTip="Remove" CssClass="btn btn-danger btn-xs" style="    font-size: 11px;  padding: 3px 8px; background-color: #FF0000 !important;border: 1px solid #FF0000 !important;color: #fff !important;transition: box-shadow .28s cubic-bezier(.4, 0, .2, 1);margin-top:5px;"><i class="fa fa-trash-o "></i>
                                                                    </asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>--%>
                                                            </Columns>
</asp:GridView>

                            </div>
                
                        </div>
                    </div>
                </div>
            </div>









<%--
               <div class="modal fade" id="editmodal" role="dialog">
            <div class="modal-dialog" >
                <!-- Modal content-->
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">
                            &times;</button>
                        <h4 class="modal-title">
                             Details</h4>
                    </div>
                    <div  >
                      &nbsp;
                      <br />


                                          

                      


                    
                             
                                </div>
                              
                           
                         




                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="btnedit" runat="server" Text="Update"   CssClass="btn btn-info" />
                           
                        <button type="button" class="btn btn-info" data-dismiss="modal">
                            Close</button>
                    </div>
                </div>
            </div>--%>














            
               <div class="modal fade" id="editmodal" role="dialog">
            <div class="modal-dialog" >
                <!-- Modal content-->
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">
                            &times;</button>
                        <h4 class="modal-title">
                             Details</h4>
                    </div>


                    <div  >
                      &nbsp;
                      <br />
                     

                        <div class="col-md-12" >
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Id:</h4>
                                </div>
                                <div class="col-md-4">
                                 <input id="idedit" type="text" name="id_edit" readonly="true" size="50" />
                                 </div>
                             
                                </div>

                            <%--        <div class="col-md-12">
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Reg.No:</h4>
                                </div>
                                <div class="col-md-4">
                                <input id="txtregnoedit" type="text" name="regno_edit" readonly="true" size="50" />
                                 </div>
                             
                                </div>--%>
                      

                    
                      <div class="col-md-12" style =" display:none">
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Order No:</h4>
                                </div>
                                <div class="col-md-4">
                              <asp:DropDownList ID="ddlordernoedit" runat="server" CssClass="form-control">
                                                                </asp:DropDownList>
                                 </div>
                             
                                </div>
                    
                                        <%-- <div class="col-md-12">
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Date:</h4>
                                </div>
                                <div class="col-md-4">
                   
                              <asp:TextBox  id="txtdateedit" name="txtdate_edit" runat="server" Text="" CssClass="form-control"  TextMode="Date" MaxLength="100"></asp:TextBox>
                                 </div>
                             
                                </div>--%>

                                    <div class="col-md-12">
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Send By</h4>
                                </div>
                                <div class="col-md-4">
                             <%-- <input id="txtsendbyedit" name="txtsendby_edit" type="text" size="50" maxlength="100" />--%>
                          <%--        <asp:DropDownList ID="ddlsendbyedit" runat="server" CssClass="form-control">
                                                                </asp:DropDownList>--%>

                                                                <asp:DropDownList ID="ddlsendbyedit" runat="server" CssClass="form-control">
                                                                <asp:ListItem>Select</asp:ListItem>
                                                                <asp:ListItem>Postal</asp:ListItem>
                                                                <asp:ListItem>Courior</asp:ListItem>
                                                                </asp:DropDownList>
                                 </div>
                             
                                </div>

                                 <div class="col-md-12">
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Postal/courier Name:</h4>
                                </div>
                                <div class="col-md-4">
                              <input id="txtsendernameedit" name="txtsendername_edit" type="text" size="50" maxlength="100" />
                                 </div>
                             
                                </div>
                                 <div class="col-md-12">
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>URL:</h4>
                                </div>
                                <div class="col-md-4">
                              <input id="txturledit" name="txturl_edit" type="text" size="50" maxlength="100" />
                                 </div>
                             
                                </div>
                                 <div class="col-md-12">
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Consignment No:</h4>
                                </div>
                                <div class="col-md-4">
                              <input id="txtconsignmentnoedit" name="txtconsignmentno_edit" type="text" size="50" maxlength="100" />
                                 </div>
                             
                                </div>
                                <div class="col-md-12" >
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Dispatch Date:</h4>
                                </div>
                                <div class="col-md-4">
                                <input type="date" id="ddate" name="birthday">
                                 </div>
                             
                                </div>
                                  <div class="col-md-12">
                                <div class="col-md-2" style="width: 20.666667%;">
                                <h4>Remark:</h4>
                                </div>
                                <div class="col-md-4">
                              <input id="txtremarkedit" name="txtremark_edit" type="text" size="50" maxlength="100" />
                                 </div>
                             
                                </div>
                       

                  
                              
                           
                         




                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="btnedit" runat="server" Text="Update"   CssClass="btn btn-info" />
                           
                        <button type="button" class="btn btn-info" data-dismiss="modal">
                            Close</button>
                    </div>
                </div>
            </div>
           
        </div>





</asp:Content>
