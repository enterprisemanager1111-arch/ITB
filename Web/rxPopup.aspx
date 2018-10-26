<%@ Page Language="C#" EnableEventValidation="false" ValidateRequest="false" AutoEventWireup="true" CodeFile="RxPopup.aspx.cs" CodeBehind="RxPopup.aspx.cs" Inherits="AspDotNetStorefront.RxPopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <title>Pharmacy
    </title>
    <meta name="robots" content="noindex, nofollow" />
    <meta name="googlebot" content="noindex, nofollow" />

    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE8" />
    <meta http-equiv="content-language" content="en-us" />
    <script type="text/javascript" src="/rxPopup_files/external/jquery.js"></script>
    <script type="text/javascript" src="/rxPopup_files/placeholders.min.js"></script>
    <!--<script type="text/javascript" src="/rxPopup_files/jquery.reveal.js"></script>-->
    <script type="text/javascript" src="/rxPopup_files/jquery-ui.js"></script>
    <link rel="stylesheet" href="/rxPopup_files/c_reveal.css" type="text/css" media="screen" />
    <link href="/rxPopup_files/jquery-ui.css" rel="stylesheet" />
    <link href="/rxPopup_files/lightbox.css" type="text/css" rel="Stylesheet" />
    <link href="/rxPopup_files/lightbox2.css" type="text/css" rel="Stylesheet" />

    <style type="text/css">
        @charset "utf-8";

        @font-face {
            font-family: 'gothic';
            src: url('/rxPopup_files/gothic.eot');
            src: local('/rxPopup_files/gothic'), url('/rxPopup_files/gothic.woff') format('woff'), url('/rxPopup_files/gothic.ttf') format('truetype');
        }

        @media (max-width: 660px) {
            .row1, .row2 {
                width: 100%;
            }
        }

        @media (max-width: 980px) {
            .w50 {
                width: 100%;
            }

            .info-one, .info-two, .container {
                width: 100%;
            }

            .div-tab-container {
                width: 95%;
            }

            .vipps, .f17, .checkout-btn, #pVippsAgreement, .divAddress span {
                font-size: 20px;
            }

            #tblPartnerRxItems select {
                height: 40px;
                padding: 5px;
            }

            .checkout-btn, .add-pet-btn {
                padding: 10px;
                letter-spacing: -1px;
            }
        }

        @media (min-width: 661px) {
            .row1 {
                width: 39%;
                margin-right: 1%;
            }

            .row2 {
                width: 60%;
            }
        }

        @media (min-width: 981px) {
            .w50 {
                width: 285px;
            }

            .info-one, .info-two {
                width: 48%;
            }

            .container {
                width: 80%;
            }

            .div-tab-container {
                width: 94%;
            }

            .f17 {
                font-size: 15px;
            }

            .checkout-btn {
                font-size: 16px;
            }

            .divAddress span {
                font-size: 15px;
            }

            #tblPartnerRxItems select {
                height: 30px;
            }

            .checkout-btn {
                padding: 5px 15px;
            }

            .add-pet-btn {
                padding: 4px 8px;
            }
        }

        .vam {
            display: flex;
            align-items: center;
        }

        .divAddress {
            float: left;
            width: 170px;
        }

        .rx-buttons {
            float: left;
            width: 230px;
        }

        .autoship td a {
            color: #41bfd3;
            text-decoration: none;
        }

        ::-webkit-input-placeholder {
            color: #72706e;
            font-weight: 400;
        }

        body {
            font-size: 15px;
            background-color: #f3f2f0;
            color: #333;
            font-family: "gothic",Arial,Helvetica,sans-serif;
            margin: 0;
            padding: 0;
        }

        #rx-checkout-buttons {
            width: 80%;
            float: right;
        }

        .info {
            width: 100%;
        }

        #imgLogo {
            float: right;
            margin: 0 20px 12px;
            width: 170px;
        }

        #ibtnCheckout {
            margin: 15px 0 0;
            float: right;
        }

        .nb {
            font-weight: 400 !important;
        }

        .checkout-btn {
            background-color: #f84000;
            border: medium none;
            color: #fff;
            cursor: pointer;
            float: right;
            font-family: "gothic",Arial,Helvetica,sans-serif;
            font-weight: 700;
            margin: 13px 0 0;
            text-align: center;
            text-transform: uppercase;
        }

        .divRxExceeds {
            width: 100%;
        }

        .info-one, .info-two {
            float: left;
        }

        .info-one {
            margin-right: 4%;
        }

        .container {
            margin: auto;
        }

        #tblPartnerRxItems td {
            vertical-align: top;
        }

        .rxheader {
            padding-bottom: 20px !important;
            text-align: center;
        }

        .row1 {
            clear: both;
        }

        #header {
            margin: 0;
            padding: 0;
            width: 95%;
            overflow: hidden;
        }

        .logo {
            float: left;
            padding: 20px 0 15px 15px;
            width: 440px;
        }

        #tblPartnerRxItems select {
            font-family: 'gothic';
        }

        #tblPartnerRxItems .pimg {
            width: 120px;
            float: left;
            margin-right: 10px;
        }

        #tblPartnerRxItems .rimg {
            float: left;
            margin-left: 10px;
            margin-top: 50px;
        }

        #tblPartnerRxItems b, .divReqField b {
            color: red;
        }

        .divReqField {
            border-top: 4px solid silver;
            font-weight: 700;
            margin-top: 20px;
            padding: 20px 0 0;
            width: 100%;
        }

        .pb-10 {
            padding: 0 0 10px !important;
        }

        .div-tab-container {
            background-color: #fff;
            border-radius: 10px;
            box-shadow: 0 0 8px #777;
            margin: 20px;
            clear: both;
            float: left;
        }

            .div-tab-container .panel-container {
                background-color: #fff;
                border: 1px solid #e0e0e0;
                padding: 10px;
                overflow: hidden;
            }

        .objError {
            box-shadow: 0 0 8px #ff6d00;
        }

        .div-rx-items-container {
            padding: 20px;
            margin: auto;
        }

        .div-tab-header, .divVIPPSAgreementTitle h2 {
            font-weight: 700;
            font-size: 23px;
            background: #f84000 none repeat scroll 0 0;
            color: white;
            height: 50px;
            padding: 15px 5px 0 20px;
            border-radius: 6px 6px 0 0;
            text-align: left;
        }

        .vipps, .pharmacyContact {
            color: #333;
            font-weight: 700;
        }

        #btnContinueShopping {
            float: right;
        }

        .DivTopBar {
            background: #e9c020 !important;
            height: 5px;
            width: 100%;
        }

        .pharmacyContact > strong {
            float: left;
        }

        .add-pet-btn {
            background-color: #ebebeb;
            border: medium none;
            color: #747474;
            cursor: pointer;
            float: left;
            font-family: "gothic",Arial,Helvetica,sans-serif;
            font-weight: 700;
            margin: 0 10px 0 0;
            text-align: center;
            width: 85px;
        }

        .cssPet, .cssVet, .cssRxDelivery {
            text-transform: capitalize;
            width: 270px;
            float: left;
            margin: 0 10px 5px 0;
        }

        .mb-30 {
            margin-bottom: 30px;
        }

        #divVIPPSAgreement {
            padding-top: 0 !important;
        }

        .divVIPPSAgreementText {
            float: left;
            text-align: left;
            padding: 10px;
        }

        .divVIPPSAgreementTitle {
            float: left;
            text-align: left;
        }

            .divVIPPSAgreementTitle h2 {
                width: 585px;
                margin-top: 0 !important;
            }

        .btn-close-reveal {
            background: #f7be24 none repeat scroll 0 0;
            border: medium none;
            border-radius: 5px;
            color: #fff;
            cursor: pointer;
            float: right;
            font-family: "gothic",Arial,Helvetica,sans-serif;
            font-size: 20px;
            font-weight: 700;
            margin: 0 10px;
            padding: 10px;
            text-align: center;
            width: 75px;
        }

        a {
            color: #41bfd3;
            font-weight: 700;
        }

        #VetVippsSection {
            bottom: 0;
            display: block;
            right: 0;
            position: fixed;
            z-index: 1000;
        }

        a.vipps2 {
            position: relative;
            text-decoration: none;
            z-index: 25;
        }

            a.vipps2 span {
                display: none;
                text-decoration: none;
            }

        .divAddress span {
            color: #333;
            font-weight: 700;
            text-transform: capitalize;
            float: left;
        }

        .divAddress label {
            color: #ff6d00 !important;
            font-size: 17px;
            font-weight: 700;
            padding: 0;
            text-transform: capitalize;
            float: left;
            clear: both;
        }

        .divRxCard {
            width: 270px;
            color: #747474;
            float: left;
            font-size: 14px;
            margin-bottom: 30px;
        }

            .divRxCard span {
                float: left;
                margin-right: 5px;
            }

            .divRxCard p, .divRxCard label, .divRxExceeds {
                float: left;
                text-transform: capitalize;
            }

            .divRxCard p, .divRxExceeds {
                color: #41bfd3;
                font-weight: 700;
                margin: 0;
            }

            .divRxCard table {
                border: 1px solid #ccc;
                text-align: center;
                width: 100%;
            }

                .divRxCard table th {
                    background: #ccc none repeat scroll 0 0;
                    border-bottom: 1px solid #e0e0e0;
                    color: #747474;
                    font-weight: 700;
                    padding: 2px !important;
                    text-transform: uppercase;
                    vertical-align: middle;
                }

                .divRxCard table td {
                    padding: 2px !important;
                    border-top: 1px solid #f6f6f6;
                    padding: 20px 10px;
                    vertical-align: top;
                }

        #lblMsgError {
            background-color: #f2dede;
            border: 1px solid #eed3d7;
            border-radius: 4px;
            color: #b94a48 !important;
            font-size: 15px !important;
            margin: 10px;
            padding: 10px;
            text-shadow: 0 1px 0 rgba(255,255,255,0.5);
        }

        .mt10 {
            margin-top: 10px;
        }

        .mt20 {
            margin-top: 20px;
        }

        .mtb40 {
            margin: 40px 0;
        }

        .fr {
            float: right;
        }

        .fl {
            float: left;
        }

        .cb {
            clear: both;
        }

        .tal {
            text-align: left;
        }

        .w80 {
            width: 50%;
        }
    </style>

    <!-- Popup Styles -->
    <style type="text/css">
        #gvVets {
            margin-top: 20px;
        }

        #lblAddNewVet {
            color: #23b4ca !important;
            font-size: 15px;
            font-weight: 700;
        }

        .btnClass {
            background: #41bfd3 none repeat scroll 0 0;
            border: medium none;
            color: #fff;
            cursor: pointer;
            font-size: 18px;
            padding: 5px 10px;
            text-align: center;
        }

        .myBtnSmall, .pagingcss a {
            border: none;
            background: #41bfd3;
            color: #FFFFFF;
            cursor: pointer;
            font-size: 12px;
            line-height: normal;
            padding: 4px !important;
        }

        .pagingcss a {
            text-decoration: none;
        }

        #GenericPopUpContainer {
            width: 99%;
            margin-right: auto;
            margin-left: auto;
            padding: 0;
            margin-top: 0;
            font-family: 'gothic',Arial,Helvetica,sans-serif;
            line-height: 22px;
            font-size: 13px;
        }

        .w80 {
            width: 80px;
            display: inline-block;
        }

        .w50p {
            width: 350px;
            margin-bottom: 2px;
        }

        .w40p {
            width: 250px;
            margin-bottom: 2px;
        }

        .w215 {
            width: 215px !important;
        }

        input[type="radio"], input[type="checkbox"] {
            border: none 0;
        }

        OPTION, SELECT, input[type="text"], TEXT, TEXTAREA, SUBMIT, SPAN, LABEL {
            color: #747474;
            font-family: 'gothic',Arial,Helvetica,sans-serif;
        }

        SPAN, input[type="text"], SELECT {
            padding: 4px 2px;
        }

        SELECT, input[type="text"], TEXT, TEXTAREA {
            border: solid 1px #e4e4e4;
            width: 203px;
        }

        .poperror {
            text-transform: capitalize;
            text-align: center;
            padding-top: 5px;
            padding-bottom: 5px;
            line-height: 20px;
            color: #D20030;
            font-weight: 700;
        }

        .fr {
            float: right;
        }

        .cb {
            clear: both;
        }

        .isrow {
            width: 100%;
            padding: 0;
            margin: 5px 0 0 10px;
            float: left;
            clear: both;
        }

        #gvVets td, #gvVets span {
            line-height: 13px;
        }

        SPAN {
            padding-right: 5px;
        }

        #lblSearchByCaption, #rblstSearchBy, #rblstSearchBy input, #rblstSearchBy label {
            float: left;
        }
    </style>

    <!--GB_Stuff start-->
    <script type="text/javascript">
        var GB_ROOT_DIR = "./rxPopup_files/";
    </script>
    <script async="" type="text/javascript" src="./rxPopup_files/c_greybox.js"></script>
    <link rel="stylesheet" href="./rxPopup_files/c_greybox.min.css" type="text/css" media="all" />
    <!--GB_Stuff end-->

</head>
<body>
    <form id="form1" runat="server">

        <asp:HiddenField ID="hdnPostbackType" runat="server" />
        <asp:HiddenField ID="hdnPostbackEditID" runat="server" />
        <asp:HiddenField ID="hdnPostbackRowNum" runat="server" />
        <asp:HiddenField ID="hdnPostbackCustomerID" runat="server" />
        <asp:HiddenField ID="hdnTotalLines" runat="server" />

        <asp:HiddenField ID="hdnVetName" runat="server" />
        <asp:HiddenField ID="hdnVetClinicName" runat="server" />
        <asp:HiddenField ID="hdnVetPhone" runat="server" />
        <asp:HiddenField ID="hdnVetFax" runat="server" />
        <asp:HiddenField ID="hdnVetStateCode" runat="server" />
        <asp:HiddenField ID="hdnVetPostalCode" runat="server" />

        <asp:HiddenField ID="hdnPetName" runat="server" />
        <asp:HiddenField ID="hdnPetOwner" runat="server" />
        <asp:HiddenField ID="hdnPetType" runat="server" />
        <asp:HiddenField ID="hdnPetBreed" runat="server" />
        <asp:HiddenField ID="hdnPetOtherType" runat="server" />
        <asp:HiddenField ID="hdnPetWeight" runat="server" />
        <asp:HiddenField ID="hdnDOBMonth" runat="server" />
        <asp:HiddenField ID="hdnDOBDay" runat="server" />
        <asp:HiddenField ID="hdnDOBYear" runat="server" />
        <asp:HiddenField ID="hdnPetMeds" runat="server" />
        <asp:HiddenField ID="hdnPetConditions" runat="server" />
        <asp:HiddenField ID="hdnPetAllergies" runat="server" />
        <asp:HiddenField ID="hdnPetGender" runat="server" />
        <asp:HiddenField ID="hdnPetPrego" runat="server" />

        <div class="DivTopBar">
        </div>
        <div class="container">
            <div id="header">
                <div class="headerin">
                    <div class="fl">
                    </div>
                    <input type="image" name="ibtnContinueShopping" id="ibtnContinueShopping" src="./rxPopup_files/continue.gif" style="display: none" />
                </div>
            </div>
            <div class="div-tab-container">
                <div class="div-tab-header">Your Pet &amp; Vet Info</div>
                <div class="div-rx-items-container">
                    <input type="hidden" name="hdnPreOrderID" id="hdnPreOrderID" value="ea8af1a8-7fd1-4884-90d2-1444184ef950" />
                    <input type="hidden" name="hdnToken" id="hdnToken" value="fce4a857-09c9-4359-a734-3297d5b6206f" />
                    <input type="hidden" name="hdnPartnerID" id="hdnPartnerID" value="VetDepot" />
                    <input type="hidden" name="hdnPartnerCustomerID" id="hdnPartnerCustomerID" value="DEPOT-74381" />
                    <table width="100%">
                        <tbody>
                            <tr>
                                <td align="center"></td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <div id="divPartnerRxItems">
                                        <table id="tblPartnerRxItems" width="100%" border="0" cellpadding="0" cellspacing="0">
                                            <tbody>
                                                <tr id="rxinforow">
                                                    <td>
                                                        <div id="ItemTemp1_divMain" class="ItemCont" runat="server" style="display: none;">
                                                            <div class="row1 fl">
                                                                <div class="fl vam">
                                                                    <asp:Image ID="ItemTemp1_litImage" CssClass="ItemImg pimg" ImageUrl="https://www.vetdepot.com/Shared/pageheader/images/vetdepot.gif" runat="server" />
                                                                    <asp:Literal ID="ItemTemp1_litQty" runat="server"></asp:Literal>
                                                                </div>
                                                                <asp:Literal ID="ItemTemp1_litName" runat="server"></asp:Literal>
                                                                <asp:HiddenField ID="ItemTemp1_hiddenItemCode" runat="server" />
                                                            </div>
                                                            <div class="row2 fl">
                                                                <div id="ItemTemp1_divPetVetInfo" class="fl">
                                                                    <div id="ItemTemp1_divPetInfo" class="fl w50 mt10 h90">
                                                                        <div class="fl w50 f17">
                                                                            <strong>Pet Info</strong>
                                                                            <b>*</b>
                                                                        </div>
                                                                        <asp:DropDownList ID="ItemTemp1_drpPet" runat="server" CssClass="cssPet f17">
                                                                            <asp:ListItem Value="0" Text="Choose a Pet" />
                                                                        </asp:DropDownList>
                                                                        <div class="rx-buttons">
                                                                            <asp:Button ID="ItemTemp1_btnAddPet" runat="server" Text="Add Pet" CssClass="add-pet-btn f17" />
                                                                            <asp:Button ID="ItemTemp1_btnEditPet" runat="server" Text="Edit Pet" CssClass="add-pet-btn f17" />
                                                                        </div>
                                                                    </div>
                                                                    <div id="ItemTemp1_divVetInfo" class="fl w50 mt10 h90">
                                                                        <div class="fl w50 f17">
                                                                            <strong>Vet Clinic Info</strong>
                                                                            <b>*</b>
                                                                        </div>
                                                                        <asp:DropDownList ID="ItemTemp1_drpVet" runat="server" CssClass="cssVet f17">
                                                                            <asp:ListItem Value="0" Text="Choose a Vet" />
                                                                        </asp:DropDownList>
                                                                        <br />
                                                                        <asp:Button ID="ItemTemp1_btnAddVet" runat="server" Text="Add Vet" CssClass="add-pet-btn f17" />
                                                                        <asp:Button ID="ItemTemp1_btnEditVet" runat="server" Text="Edit Vet" CssClass="add-pet-btn f17" />
                                                                    </div>
                                                                    <div id="ItemTemp1_divRxDelivery" class="h90 fl w50 mt10">
                                                                        <div class="fl w50 f17">
                                                                            <strong>Rx Delivery</strong>
                                                                            <b>*</b>
                                                                        </div>
                                                                        <asp:DropDownList ID="ItemTemp1_drpRxDelivery" runat="server" CssClass="cssRxDelivery f17">
                                                                            <asp:ListItem Value="Pharmacy Contacts Vet" Text="Pharmacy Contacts Vet" Selected="True" />
                                                                            <asp:ListItem Value="I have prescription on file" Text="I have prescription on file" />
                                                                            <asp:ListItem Value="I will mail my Prescription" Text="I will mail my Prescription" />
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                                <div id="ItemTemp1_divAddress" class="divAddress mt10 h90" style="display: none">
                                                                    <span>Mail to</span>
                                                                    <label>
                                                                        HL<br />
                                                                        HL address</label>
                                                                </div>
                                                                <div id="ItemTemp1_divRxCardContainer" class="fl w50 mt10" runat="server"></div>
                                                            </div>

                                                        </div>








                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td id="tblSubmitButton">
                                    <div class="divReqField f17">
                                        <div class="fr tar">
                                            <div class="f17">
                                                <b>*</b> Indicates a required field
                                            </div>
                                        </div>
                                        <div class="fl tal">
                                            <div class="f17" id="pVippsAgreement">
                                                <input id="chkVippsAgreement" type="checkbox" checked="checked" />
                                                I agree to the
                                                <a href="javascript:void(1);" data-reveal-id="divVIPPSAgreement" data-animation="fade">pharmacy terms and conditions</a>.
                                            </div>
                                        </div>
                                    </div>
                                    <div class="fl cb">
                                        <input type="submit" name="btnContinueShopping" value="BACK" id="btnContinueShopping" class="checkout-btn" />
                                    </div>
                                    <div class="fr">
                                        <input type="submit" name="btnCheckout" value="Save and Complete" onclick="javascript: return validateRxFields();" id="btnCheckout" class="checkout-btn" />
                                        <input type="image" name="ibtnCheckout" id="ibtnCheckout" src="./rxPopup_files/checkout.gif" style="display: none" />
                                    </div>
                                    <div class="fr">
                                        <img id="imgLogo" src="./rxPopup_files/logo.gif" />
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div id="divRxDeliveryMail_lineNum">
                                        <span style="color: black; font-weight: bold;">If selecting Mail in Rx, send to:</span><br />
                                        <span style="color: red; font-weight: bold;">Vetdepot</span><br />
                                        <span style="color: red; font-weight: bold;">401 W 33rd St</span><br />
                                        <span style="color: red; font-weight: bold;">Hastings, NE 68901, USA</span><br />
                                        <span style="color: black; font-style: italic;">(please add order number to prescription)</span>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div class="fl f17 mt20">
                                        <div class="info-one">
                                            <b class="cb f17 fl">You have added prescription items to your cart.</b>
                                            <b class="cb f17 fl nb mt10">Just assign a Pet and Vet to each medication and we will take care of the rest! You're almost done!</b>
                                            <b class="cb f17 fl mt20">Refills</b>
                                            <b class="cb f17 fl nb mt10">We will let you know how many refills your Vet has allocated. We'll even remind you when it's time for your next refill. Your Vet sets the final medication quantity and number of refills. </b>


                                        </div>
                                        <div class="info-two">
                                            <b class="cb f17 fl">How It Works</b>
                                            <b class="cb f17 fl nb mt10">We will either contact your Vet about your prescription request or you may mail in an original hard copy prescription.  Once prescription information is received it is forwarded to our Pharmacists and your order is filled. Specify above if you'll be sending us the prescription or we will be contacting your vet on your behalf. If we are already aware your Vet requires a written prescription for Home Delivery orders that will be your only option of prescription delivery above.</b>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <div id="pnlBotPages"></div>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <input type="submit" name="btnSaveRefresh" value="Save&amp;Refresh" id="btnSaveRefresh" style="display: none;" />
                </div>
            </div>
        </div>

        <div id="divVIPPSAgreement" class="reveal-modal large">
            <div class="divVIPPSAgreementTitle">
                <h2>Client Attestation</h2>
                <img id="imgCloseVIPPSAgreement" src="./rxPopup_files/close-btn.png" class="close-reveal-modal" alt="Close" />
            </div>
            <div class="divVIPPSAgreementText">
                I agree that the person placing this order is a legal adult (18 years of age or older), is the legitimate and designated caregiver for this pet and prescription, and is authorized to submit this order request. I understand that prescription items may only be sold based on a valid-veterinarian-pet owner-pet patient relationship.
            </div>
            <input class="btn-close-reveal" value="OK" onclick="javascript: $('#imgCloseVIPPSAgreement').click();" />
        </div>

        <div id="vetPopup" title="Vet Information">
            <div id="GenericPopUpContainer">
                <div class="poperror">
                </div>
                <div id="pnlEdit">

                    <span id="Span2" class="fr">
                        <span id="lblReq2"></span>Required fields<b class='red'>*</b>
                    </span>

                    <div class="isrow">
                        <div class="w50p fl">
                            <span id="lblVetName" class="fl w80">Vet Name<b class='red'>*</b></span>
                            <asp:TextBox ID="txtVetName" runat="server" MaxLength="100" CssClass="f1"></asp:TextBox>
                        </div>
                        <div class="w50p fl">
                            <span id="lblClinic" class="fl w80">Clinic</span>
                            <asp:TextBox ID="txtClinicName" runat="server" MaxLength="100" CssClass="f1"></asp:TextBox>
                        </div>
                    </div>
                    <div class="isrow">
                        <div class="w50p fl">
                            <span id="lblState" class="fl w80">State</span>
                            <asp:DropDownList ID="drpState" CssClass="fl w215" runat="server">
                                <asp:ListItem Value="" Text="Select" Selected="True" />
                                <asp:ListItem Value="AA" Text="AA-Armed Forces Americas" />
                                <asp:ListItem Value="AE" Text="AE-Armed Forces Europe" />
                                <asp:ListItem Value="AK" Text="AK-Alaska" />
                                <asp:ListItem Value="AL" Text="AL-Alabama" />
                                <asp:ListItem Value="AP" Text="AP-Armed Forces Pacific" />
                                <asp:ListItem Value="AR" Text="AR-Arkansas" />
                                <asp:ListItem Value="AS" Text="AS-American Samoa" />
                                <asp:ListItem Value="AZ" Text="AZ-Arizona" />
                                <asp:ListItem Value="CA" Text="CA-California" />
                                <asp:ListItem Value="CO" Text="CO-Colorado" />
                                <asp:ListItem Value="CT" Text="CT-Connecticut" />
                                <asp:ListItem Value="DC" Text="DC-District of Columbia" />
                                <asp:ListItem Value="DE" Text="DE-Delaware" />
                                <asp:ListItem Value="FL" Text="FL-Florida" />
                                <asp:ListItem Value="FM" Text="FM-Federated States of Micronesia" />
                                <asp:ListItem Value="GA" Text="GA-Georgia" />
                                <asp:ListItem Value="GU" Text="GU-Guam" />
                                <asp:ListItem Value="HI" Text="HI-Hawaii" />
                                <asp:ListItem Value="IA" Text="IA-Iowa" />
                                <asp:ListItem Value="ID" Text="ID-Idaho" />
                                <asp:ListItem Value="IL" Text="IL-Illinois" />
                                <asp:ListItem Value="IN" Text="IN-Indiana" />
                                <asp:ListItem Value="KS" Text="KS-Kansas" />
                                <asp:ListItem Value="KY" Text="KY-Kentucky" />
                                <asp:ListItem Value="LA" Text="LA-Louisiana" />
                                <asp:ListItem Value="MA" Text="MA-Massachusetts" />
                                <asp:ListItem Value="MD" Text="MD-Maryland" />
                                <asp:ListItem Value="ME" Text="ME-Maine" />
                                <asp:ListItem Value="MH" Text="MH-Marshall Islands" />
                                <asp:ListItem Value="MI" Text="MI-Michigan" />
                                <asp:ListItem Value="MN" Text="MN-Minnesota" />
                                <asp:ListItem Value="MO" Text="MO-Missouri" />
                                <asp:ListItem Value="MP" Text="MP-Northern Mariana Islands" />
                                <asp:ListItem Value="MS" Text="MS-Mississippi" />
                                <asp:ListItem Value="MT" Text="MT-Montana" />
                                <asp:ListItem Value="NC" Text="NC-North Carolina" />
                                <asp:ListItem Value="ND" Text="ND-North Dakota" />
                                <asp:ListItem Value="NE" Text="NE-Nebraska" />
                                <asp:ListItem Value="NH" Text="NH-New Hampshire" />
                                <asp:ListItem Value="NJ" Text="NJ-New Jersey" />
                                <asp:ListItem Value="NM" Text="NM-New Mexico" />
                                <asp:ListItem Value="NV" Text="NV-Nevada" />
                                <asp:ListItem Value="NY" Text="NY-New York" />
                                <asp:ListItem Value="OH" Text="OH-Ohio" />
                                <asp:ListItem Value="OK" Text="OK-Oklahoma" />
                                <asp:ListItem Value="OR" Text="OR-Oregon" />
                                <asp:ListItem Value="PA" Text="PA-Pennsylvania" />
                                <asp:ListItem Value="PR" Text="PR-Puerto Rico" />
                                <asp:ListItem Value="PW" Text="PW-Palau" />
                                <asp:ListItem Value="RI" Text="RI-Rhode Island" />
                                <asp:ListItem Value="SC" Text="SC-South Carolina" />
                                <asp:ListItem Value="SD" Text="SD-South Dakota" />
                                <asp:ListItem Value="TN" Text="TN-Tennessee" />
                                <asp:ListItem Value="TX" Text="TX-Texas" />
                                <asp:ListItem Value="UT" Text="UT-Utah" />
                                <asp:ListItem Value="VA" Text="VA-Virginia" />
                                <asp:ListItem Value="VI" Text="VI-Virgin Islands" />
                                <asp:ListItem Value="VT" Text="VT-Vermont" />
                                <asp:ListItem Value="WA" Text="WA-Washington" />
                                <asp:ListItem Value="WI" Text="WI-Wisconsin" />
                                <asp:ListItem Value="WV" Text="WV-West Virginia" />
                                <asp:ListItem Value="WY" Text="WY-Wyoming" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="isrow">
                        <div class="w50p fl">
                            <span id="Label5" class="fl w80">Phone<b class='red'>*</b></span>
                            <table cellpadding="0" cellspacing="0" class="fl">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtPhone" runat="server" MaxLength="50" CssClass="f1"></asp:TextBox>
                                    </td>
                                    <td></td>
                                </tr>
                            </table>
                        </div>
                        <div class="w50p fl">
                            <span id="lblPostCode" class="fl w80">Zip Code</span>
                            <asp:TextBox ID="txtPostCode" runat="server" MaxLength="15" CssClass="f1"></asp:TextBox>
                        </div>
                    </div>

                    <div class="isrow">
                        <div class="w50p fl">
                            <span id="Label1" class="fl w80">Fax<b class='red'>*</b></span>

                            <table cellpadding="0" cellspacing="0" class="fl">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtFax" runat="server" MaxLength="50" CssClass="f1"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div class="isrow">
                        <div class="w100p fl">
                            <span class="f1" style="color: red; font-weight: bold;">ATTENTION: An incorrect fax number for your vet will drastically slow down order processing.</span>
                        </div>
                    </div>

                    <div id="divLookup" class="isrow" style="width: 100%;">
                    </div>

                    <div class="isrow" style="display: none">
                        <div class="w50p fl">
                            <span id="Label2" class="fl">How do we comunicate with your Vet?</span>
                        </div>
                        <div class="w50p fl">
                            <table id="chklstComunicateVet" class="fl">
                                <tr>
                                    <td>
                                        <input id="chklstComunicateVet_0" type="checkbox" name="chklstComunicateVet$0" checked="checked" tabindex="99" value="OK to Call" /><label for="chklstComunicateVet_0">OK to Call</label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <input id="chklstComunicateVet_1" type="checkbox" name="chklstComunicateVet$1" tabindex="99" value="OK to Fax" /><label for="chklstComunicateVet_1">OK to Fax</label></td>
                                </tr>
                            </table>
                        </div>
                    </div>

                </div>

                <div class="isrow" style="clear: both; float: left; width: 100%; text-align: center;">
                    <input type="button" name="btnLookup" value="Lookup.." id="btnLookup" tabindex="2" class="btnClass mrt8" onclick="LookupVet(); return false;" />
                    <asp:Button ID="btnAddNewVet1" runat="server" Text="Save" CssClass="btnClass mrt8" OnClientClick="javascript: return SaveVet();" />
                    <input type="button" name="btnCancel" value="Cancel" id="btnCancel" tabindex="3" class="btnClass mrt8" onclick="javascript: $('#vetPopup').dialog('close');" />
                </div>

            </div>
        </div>

        <div id="petPopup" title="Pet Information">

            <div id="GenericPopUpContainerPet">
                <div class="poperror">
                </div>
                <div id="pnlEditPet">

                    <span id="Span22" class="fr">
                        <span id="lblReq22"></span>Required fields<b class='red'>*</b>
                    </span>

                    <div class="isrow">
                        <div class="w50p fl">
                            <span id="lblPN" class="fl w80">Pet Name<b class='red'>*</b></span>
                            <asp:TextBox ID="txtPetName" runat="server" MaxLength="100" CssClass="f1"></asp:TextBox>
                        </div>
                        <div class="w50p fl">
                            <span id="Label12" class="fl w80">Owner's<br />
                                name<b class='red'>*</b></span>
                            <table cellspacing="0" cellpadding="0">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtPetOwner" runat="server" MaxLength="60" CssClass="f1"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <b class="red fs12">Owner's name on Vet's file</b>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div class="isrow">
                        <div class="w50p fl">
                            <span id="lblS" class="fl w80">Type<b class='red'>*</b></span>
                            <asp:DropDownList ID="drpPetType" runat="server" CssClass="f1">
                                <asp:ListItem Value="Pet Type" Text="Pet Type" />
                                <asp:ListItem Value="Dog" Text="Dog" />
                                <asp:ListItem Value="Cat" Text="Cat" />
                                <asp:ListItem Value="Horse" Text="Horse" />
                                <asp:ListItem Value="Bird" Text="Bird" />
                                <asp:ListItem Value="Camel" Text="Camel" />
                                <asp:ListItem Value="Ferret" Text="Ferret" />
                                <asp:ListItem Value="Fish" Text="Fish" />
                                <asp:ListItem Value="Goat" Text="Goat" />
                                <asp:ListItem Value="Pig" Text="Pig" />
                                <asp:ListItem Value="Hamster" Text="Hamster" />
                                <asp:ListItem Value="Iguana" Text="Iguana" />
                                <asp:ListItem Value="Rabbit" Text="Rabbit" />
                                <asp:ListItem Value="Rat" Text="Rat" />
                                <asp:ListItem Value="Snake" Text="Snake" />
                                <asp:ListItem Value="Turtle" Text="Turtle" />
                                <asp:ListItem Value="Cattle" Text="Cattle" />
                                <asp:ListItem Value="Chicken" Text="Chicken" />
                                <asp:ListItem Value="Guinea Pig" Text="Guinea Pig" />
                                <asp:ListItem Value="Llama" Text="Llama" />
                                <asp:ListItem Value="Primate" Text="Primate" />
                                <asp:ListItem Value="Reptiles" Text="Reptiles" />
                                <asp:ListItem Value="Rodent" Text="Rodent" />
                                <asp:ListItem Value="Ruminant" Text="Ruminant" />
                                <asp:ListItem Value="Sheep" Text="Sheep" />
                                <asp:ListItem Value="Swine" Text="Swine" />
                                <asp:ListItem Value="Turkey" Text="Turkey" />
                                <asp:ListItem Value="Other" Text="Other" />
                            </asp:DropDownList>
                        </div>
                        <div class="w50p fl">
                            <span id="lblBreed" class="fl w80">Breed</span>
                            <asp:DropDownList ID="drpBreed" runat="server" CssClass="f1">
                            </asp:DropDownList>
                            <asp:TextBox ID="txtOtherPetType" MaxLength="30" runat="server" CssClass="f1"></asp:TextBox>
                        </div>
                    </div>

                    <div class="isrow">
                        <div class="w50p fl">
                            <span id="Label3" class="fl w80">Gender</span>
                            <asp:RadioButtonList ID="rdlGender" CssClass="f1" RepeatDirection="Horizontal" runat="server">
                                <asp:ListItem Selected="True" Value="m" Text="Male" />
                                <asp:ListItem Value="f" Text="Female" />
                            </asp:RadioButtonList>
                        </div>
                        <div class="w50p fl">
                            <span id="lblPrego" class="fl">Is Pregnant?</span>&nbsp;<asp:CheckBox ID="chkIsPregnant" runat="server" />
                        </div>
                    </div>

                    <div class="isrow">
                        <div class="w50p fl">
                            <span id="Label52" class="fl w80">Weight</span>
                            <table class="fl w25p" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="left">
                                        <asp:TextBox ID="txtWeight" MaxLength="30" Text="0" Width="60px" runat="server"></asp:TextBox>
                                    </td>
                                    <td align="right">
                                        <span id="Label6">lbs</span>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div class="w50p fl">
                            <span id="Label124" class="fl w80">Birthday<b class='red'>*</b></span>
                            <table class="fl" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="drpBDayMonth" runat="server" CssClass="f1`" Width="85px">
                                            <asp:ListItem Selected="True" Value="" Text="" />
                                            <asp:ListItem Value="0" Text="Jan" />
                                            <asp:ListItem Value="1" Text="Feb" />
                                            <asp:ListItem Value="2" Text="Mar" />
                                            <asp:ListItem Value="3" Text="Apr" />
                                            <asp:ListItem Value="4" Text="May" />
                                            <asp:ListItem Value="5" Text="June" />
                                            <asp:ListItem Value="6" Text="July" />
                                            <asp:ListItem Value="7" Text="Aug" />
                                            <asp:ListItem Value="8" Text="Sept" />
                                            <asp:ListItem Value="9" Text="Oct" />
                                            <asp:ListItem Value="10" Text="Nov" />
                                            <asp:ListItem Value="11" Text="Dec" />
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpBDayDay" runat="server" CssClass="f1" Width="50px">
                                            <asp:ListItem Selected="True" Value="" Text="" />
                                            <asp:ListItem Value="1" Text="1" />
                                            <asp:ListItem Value="2" Text="2" />
                                            <asp:ListItem Value="3" Text="3" />
                                            <asp:ListItem Value="4" Text="4" />
                                            <asp:ListItem Value="5" Text="5" />
                                            <asp:ListItem Value="6" Text="6" />
                                            <asp:ListItem Value="7" Text="7" />
                                            <asp:ListItem Value="8" Text="8" />
                                            <asp:ListItem Value="9" Text="9" />
                                            <asp:ListItem Value="10" Text="10" />
                                            <asp:ListItem Value="11" Text="11" />
                                            <asp:ListItem Value="12" Text="12" />
                                            <asp:ListItem Value="13" Text="13" />
                                            <asp:ListItem Value="14" Text="14" />
                                            <asp:ListItem Value="15" Text="15" />
                                            <asp:ListItem Value="16" Text="16" />
                                            <asp:ListItem Value="17" Text="17" />
                                            <asp:ListItem Value="18" Text="18" />
                                            <asp:ListItem Value="19" Text="19" />
                                            <asp:ListItem Value="20" Text="20" />
                                            <asp:ListItem Value="21" Text="21" />
                                            <asp:ListItem Value="22" Text="22" />
                                            <asp:ListItem Value="23" Text="23" />
                                            <asp:ListItem Value="24" Text="24" />
                                            <asp:ListItem Value="25" Text="25" />
                                            <asp:ListItem Value="26" Text="26" />
                                            <asp:ListItem Value="27" Text="27" />
                                            <asp:ListItem Value="28" Text="28" />
                                            <asp:ListItem Value="29" Text="29" />
                                            <asp:ListItem Value="30" Text="30" />
                                            <asp:ListItem Value="31" Text="31" />
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpBDayYear" runat="server" CssClass="f1" Width="90px">
                                            <asp:ListItem Selected="True" Value="" Text="" />
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div class="isrow">
                        <div class="w50p fl">
                            <table id="tblMeds" cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td colspan="5">
                                        <span id="lblTakingMedications" class="fl">List all medications your pet is taken if any</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" colspan="5">
                                        <asp:TextBox ID="txtTakingMedications" runat="server" CssClass="f1"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div class="w50p fl">
                            <table id="tblMeds2" cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td colspan="5">
                                        <span id="lblConditions" class="fl">List all medical conditions if any</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" colspan="5">
                                        <asp:TextBox ID="txtConditions" runat="server" CssClass="f1"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div class="isrow">
                        <div class="w50p fl">
                            <table id="tblMeds3" cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td colspan="5">
                                        <span id="lblAllergies" class="fl">List all medications which your pet is allergic to if any</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" colspan="5">
                                        <asp:TextBox ID="txtAllergies" runat="server" CssClass="f1"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>

                </div>
            </div>

            <table style="width: 100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSavePet" runat="server" Text="Save" CssClass="btnClass mrt8" OnClientClick="javascript: return SavePet();" />
                        <input type="button" name="btnCancel" value="Cancel" id="btnCancelPet" tabindex="3" class="btnClass mrt8" onclick="javascript: $('#petPopup').dialog('close');" />
                    </td>
                </tr>
            </table>
            <select name="lstDogsBreed" id="lstDogsBreed" style="display: none">
                <option value="Affenpinscher Dog">Affenpinscher Dog</option>
                <option value="Afghan Hound Dog">Afghan Hound Dog</option>
                <option value="Airedale Terrier Dog">Airedale Terrier Dog</option>
                <option value="Akbash Dog">Akbash Dog</option>
                <option value="Akita Dog">Akita Dog</option>
                <option value="Alaskan Klee Kai Dog">Alaskan Klee Kai Dog</option>
                <option value="American Eskimo Dog">American Eskimo Dog</option>
                <option value="American Foxhound Dog">American Foxhound Dog</option>
                <option value="American Staffordshire Terrier">American Staffordshire Terrier</option>
                <option value="American Water Spaniel Dog">American Water Spaniel Dog</option>
                <option value="Anatolian Shepherd Dog">Anatolian Shepherd Dog</option>
                <option value="Australian Cattle Dog">Australian Cattle Dog</option>
                <option value="Australian Shepherd Dog">Australian Shepherd Dog</option>
                <option value="Australian Shepherd Mix Dog">Australian Shepherd Mix Dog</option>
                <option value="Australian Terrier Dog">Australian Terrier Dog</option>
                <option value="Basenji Dog">Basenji Dog</option>
                <option value="Basset Hound Dog">Basset Hound Dog</option>
                <option value="Beagle Dog">Beagle Dog</option>
                <option value="Beagle Mix Dog">Beagle Mix Dog</option>
                <option value="Bearded Collie Dog">Bearded Collie Dog</option>
                <option value="Beauceron Dog">Beauceron Dog</option>
                <option value="Bedlington Terrier Dog">Bedlington Terrier Dog</option>
                <option value="Belgian Malinois Dog">Belgian Malinois Dog</option>
                <option value="Belgian Sheepdog">Belgian Sheepdog</option>
                <option value="Belgian Tervuren Dog">Belgian Tervuren Dog</option>
                <option value="Bernese Mountain Dog">Bernese Mountain Dog</option>
                <option value="Bichon Frise Dog">Bichon Frise Dog</option>
                <option value="Black Labrador Dog">Black Labrador Dog</option>
                <option value="Black Russian Terrier Dog">Black Russian Terrier Dog</option>
                <option value="Bloodhound Dog">Bloodhound Dog</option>
                <option value="Blue Tick Beagle Dog">Blue Tick Beagle Dog</option>
                <option value="Boerboel Dog">Boerboel Dog</option>
                <option value="Bolognese Dog">Bolognese Dog</option>
                <option value="Border Collie Dog">Border Collie Dog</option>
                <option value="Border Collie Mix Dog">Border Collie Mix Dog</option>
                <option value="Border Terrier Dog">Border Terrier Dog</option>
                <option value="Borton Dog">Borton Dog</option>
                <option value="Borzoi Dog">Borzoi Dog</option>
                <option value="Boston Terrier Dog">Boston Terrier Dog</option>
                <option value="Boston Terrier Mix Dog">Boston Terrier Mix Dog</option>
                <option value="Bouvier Dog">Bouvier Dog</option>
                <option value="Boxer Dog">Boxer Dog</option>
                <option value="Boykin Spaniel Dog">Boykin Spaniel Dog</option>
                <option value="Briard Dog">Briard Dog</option>
                <option value="Brittany Spaniel Dog">Brittany Spaniel Dog</option>
                <option value="Brussels Griffon Dog">Brussels Griffon Dog</option>
                <option value="Bull Mastiff Dog">Bull Mastiff Dog</option>
                <option value="Bull Terrier Dog">Bull Terrier Dog</option>
                <option value="Bulldog">Bulldog</option>
                <option value="Cairn Terrier Dog">Cairn Terrier Dog</option>
                <option value="Canaan Dog">Canaan Dog</option>
                <option value="Cane Corso Dog">Cane Corso Dog</option>
                <option value="Catahoula Dog">Catahoula Dog</option>
                <option value="Cavalier King Charles Spaniel Dog">Cavalier King Charles Spaniel Dog</option>
                <option value="Chartpolski Dog">Chartpolski Dog</option>
                <option value="Chesapeake Bay Retriever Dog">Chesapeake Bay Retriever Dog</option>
                <option value="Chihuahua Dog">Chihuahua Dog</option>
                <option value="Chinese Crested Dog">Chinese Crested Dog</option>
                <option value="Chinese Pug Dog">Chinese Pug Dog</option>
                <option value="Chinook Dog">Chinook Dog</option>
                <option value="Chocolate Lab Dog">Chocolate Lab Dog</option>
                <option value="Chow Chow Dog">Chow Chow Dog</option>
                <option value="Chow Chow Mix Dog">Chow Chow Mix Dog</option>
                <option value="Clumber Spaniel Dog">Clumber Spaniel Dog</option>
                <option value="Cockapoo Dog">Cockapoo Dog</option>
                <option value="Cocker Spaniel Dog">Cocker Spaniel Dog</option>
                <option value="Collie Dog">Collie Dog</option>
                <option value="Coonhound Dog">Coonhound Dog</option>
                <option value="Corgi Dog">Corgi Dog</option>
                <option value="Coton De Tulear Dog">Coton De Tulear Dog</option>
                <option value="Cur Dog">Cur Dog</option>
                <option value="Curly-coated Retriever Dog">Curly-coated Retriever Dog</option>
                <option value="Dachshund Dog">Dachshund Dog</option>
                <option value="Dachshund Mix Dog">Dachshund Mix Dog</option>
                <option value="Daisy Dog">Daisy Dog</option>
                <option value="Dalmatian Dog">Dalmatian Dog</option>
                <option value="Dandie Dinmont Terrier Dog">Dandie Dinmont Terrier Dog</option>
                <option value="Doberman Pinscher Dog">Doberman Pinscher Dog</option>
                <option value="Dog Breed">Dog Breed</option>
                <option value="Dogo Argentino Dog">Dogo Argentino Dog</option>
                <option value="Dogue De Bordeaux Dog">Dogue De Bordeaux Dog</option>
                <option value="Duck Toller Dog">Duck Toller Dog</option>
                <option value="Dutch Shepherd">Dutch Shepherd</option>
                <option value="Elkhound Dog">Elkhound Dog</option>
                <option value="English Bull Dog">English Bull Dog</option>
                <option value="English Foxhound Dog">English Foxhound Dog</option>
                <option value="English Labrador">English Labrador</option>
                <option value="English Mastiff Dog">English Mastiff Dog</option>
                <option value="English Setter Dog">English Setter Dog</option>
                <option value="English Toy Spaniel Dog">English Toy Spaniel Dog</option>
                <option value="Entlebucher Sennehund Dog">Entlebucher Sennehund Dog</option>
                <option value="Field Spaniel Dog">Field Spaniel Dog</option>
                <option value="Fila Dog">Fila Dog</option>
                <option value="Flat-coated Retriever Dog">Flat-coated Retriever Dog</option>
                <option value="Fox Terrier Dog">Fox Terrier Dog</option>
                <option value="French Bulldog">French Bulldog</option>
                <option value="Galgo">Galgo</option>
                <option value="German Shepherd Dog">German Shepherd Dog</option>
                <option value="German Shepherd Mix Dog">German Shepherd Mix Dog</option>
                <option value="German Shorthaired Pointer Dog">German Shorthaired Pointer Dog</option>
                <option value="Giant Schnauzer Dog">Giant Schnauzer Dog</option>
                <option value="Glen Of Imaal Terrier">Glen Of Imaal Terrier</option>
                <option value="Golden Retriever Dog">Golden Retriever Dog</option>
                <option value="Goldendoodle Dog">Goldendoodle Dog</option>
                <option value="Gordon Setter Dog">Gordon Setter Dog</option>
                <option value="Grand Basset Griffon Vandeen Dog">Grand Basset Griffon Vandeen Dog</option>
                <option value="Grande Porgano Dog">Grande Porgano Dog</option>
                <option value="Great Dane Dog">Great Dane Dog</option>
                <option value="Great Pyrenees Dog">Great Pyrenees Dog</option>
                <option value="Greyhound Dog">Greyhound Dog</option>
                <option value="Harrier Dog">Harrier Dog</option>
                <option value="Havanese Dog">Havanese Dog</option>
                <option value="Heeler Dog">Heeler Dog</option>
                <option value="Hound Dog">Hound Dog</option>
                <option value="Hound Mix Dog">Hound Mix Dog</option>
                <option value="Husky And German Shepherd Dog">Husky And German Shepherd Dog</option>
                <option value="Husky Dog">Husky Dog</option>
                <option value="Husky Mix Dog">Husky Mix Dog</option>
                <option value="Icelandic Sheepdog">Icelandic Sheepdog</option>
                <option value="Irish Setter Dog">Irish Setter Dog</option>
                <option value="Irish Setter Mix Dog">Irish Setter Mix Dog</option>
                <option value="Irish Terrier Dog">Irish Terrier Dog</option>
                <option value="Irish Water Spaniel Dog">Irish Water Spaniel Dog</option>
                <option value="Irish Wolfhound Dog">Irish Wolfhound Dog</option>
                <option value="Italian Greyhound Dog">Italian Greyhound Dog</option>
                <option value="Jack Russell Terrier Dog">Jack Russell Terrier Dog</option>
                <option value="Jack Russell Terrier Mix Dog">Jack Russell Terrier Mix Dog</option>
                <option value="Japanese Chin Dog">Japanese Chin Dog</option>
                <option value="Jindo Dog">Jindo Dog</option>
                <option value="Karelian Bear Dog">Karelian Bear Dog</option>
                <option value="Keeshond Dog">Keeshond Dog</option>
                <option value="Kelpie Dog">Kelpie Dog</option>
                <option value="Kerry Blue Terrier Dog">Kerry Blue Terrier Dog</option>
                <option value="Komondor Dog">Komondor Dog</option>
                <option value="Kuvasz Dog">Kuvasz Dog</option>
                <option value="Labradoodle Dog">Labradoodle Dog</option>
                <option value="Labrador Retriever Dog">Labrador Retriever Dog</option>
                <option value="Labrador Retriever Mix Dog">Labrador Retriever Mix Dog</option>
                <option value="Labrit Dog">Labrit Dog</option>
                <option value="Lagotto Romagnolo Dog">Lagotto Romagnolo Dog</option>
                <option value="Lakeland Terrier Dog">Lakeland Terrier Dog</option>
                <option value="Leonberger Dog">Leonberger Dog</option>
                <option value="Lhasa Apso Dog">Lhasa Apso Dog</option>
                <option value="Longhaired Dachshund Dog">Longhaired Dachshund Dog</option>
                <option value="Lowchen Dog">Lowchen Dog</option>
                <option value="Malamute Dog">Malamute Dog</option>
                <option value="Maltese Dog">Maltese Dog</option>
                <option value="Maltese Mix Dog">Maltese Mix Dog</option>
                <option value="Maltipoo Dog">Maltipoo Dog</option>
                <option value="Manchester Terrier Dog">Manchester Terrier Dog</option>
                <option value="Maremma Dog">Maremma Dog</option>
                <option value="Mastiff Dog">Mastiff Dog</option>
                <option value="Miniature Longhaired Dachshund Dog">Miniature Longhaired Dachshund Dog</option>
                <option value="Miniature Pinscher Dog">Miniature Pinscher Dog</option>
                <option value="Miniature Schnauzer Dog">Miniature Schnauzer Dog</option>
                <option value="Mixed Dog Breed">Mixed Dog Breed</option>
                <option value="Newfoundland Dog">Newfoundland Dog</option>
                <option value="Norfolk Terrier Dog">Norfolk Terrier Dog</option>
                <option value="Norwegian Elkhound Dog">Norwegian Elkhound Dog</option>
                <option value="Norwich Terrier Dog">Norwich Terrier Dog</option>
                <option value="Old English Sheepdog">Old English Sheepdog</option>
                <option value="Ori Pei Dog">Ori Pei Dog</option>
                <option value="Other Dog">Other Dog</option>
                <option value="Otterhound Dog">Otterhound Dog</option>
                <option value="Papillon Dog">Papillon Dog</option>
                <option value="Peekapoo Dog">Peekapoo Dog</option>
                <option value="Pekingese Dog">Pekingese Dog</option>
                <option value="Petit Basset Griffon Vandeen Dog">Petit Basset Griffon Vandeen Dog</option>
                <option value="Petit Basset Griffon Vendeen Dog">Petit Basset Griffon Vendeen Dog</option>
                <option value="Pharaoh Hound Dog">Pharaoh Hound Dog</option>
                <option value="Picardy Dog">Picardy Dog</option>
                <option value="Pitbull Dog">Pitbull Dog</option>
                <option value="Pitbull Mix Dog">Pitbull Mix Dog</option>
                <option value="Plott Hound Dog">Plott Hound Dog</option>
                <option value="Pointer Dog">Pointer Dog</option>
                <option value="Polish Lowland Sheepdog">Polish Lowland Sheepdog</option>
                <option value="Pomeranian Dog">Pomeranian Dog</option>
                <option value="Poodle Dog">Poodle Dog</option>
                <option value="Poodle Mix Dog">Poodle Mix Dog</option>
                <option value="Poogle Dog">Poogle Dog</option>
                <option value="Porkie Dog">Porkie Dog</option>
                <option value="Portuguese Water Dog">Portuguese Water Dog</option>
                <option value="Presa Canario Dog">Presa Canario Dog</option>
                <option value="Pug Dog">Pug Dog</option>
                <option value="Puggle Dog">Puggle Dog</option>
                <option value="Puli Dog">Puli Dog</option>
                <option value="Rat Terrier Dog">Rat Terrier Dog</option>
                <option value="Red Queensland Heeler Dog">Red Queensland Heeler Dog</option>
                <option value="Rhodesian Ridgeback Dog">Rhodesian Ridgeback Dog</option>
                <option value="Rottweiler Dog">Rottweiler Dog</option>
                <option value="Rottweiler Mix Dog">Rottweiler Mix Dog</option>
                <option value="Rough Collie">Rough Collie</option>
                <option value="Saint Bernard Dog">Saint Bernard Dog</option>
                <option value="Saint Bernard Mix Dog">Saint Bernard Mix Dog</option>
                <option value="Saluki Dog">Saluki Dog</option>
                <option value="Samoyed Dog">Samoyed Dog</option>
                <option value="Schipperke Dog">Schipperke Dog</option>
                <option value="Schnauzer Dog">Schnauzer Dog</option>
                <option value="Schnoodle Dog">Schnoodle Dog</option>
                <option value="Scottish Deerhound Dog">Scottish Deerhound Dog</option>
                <option value="Scottish Terrier Dog">Scottish Terrier Dog</option>
                <option value="Sealyham Terrier Dog">Sealyham Terrier Dog</option>
                <option value="Shar-pei Dog">Shar-pei Dog</option>
                <option value="Shetland Sheepdog">Shetland Sheepdog</option>
                <option value="Shiba Inu Dog">Shiba Inu Dog</option>
                <option value="Shih Tzu Dog">Shih Tzu Dog</option>
                <option value="Shilo Shephard Dog">Shilo Shephard Dog</option>
                <option value="Siberian Husky Dog">Siberian Husky Dog</option>
                <option value="Silky Terrier Dog">Silky Terrier Dog</option>
                <option value="Skye Terrier Dog">Skye Terrier Dog</option>
                <option value="Smooth Collie Dog">Smooth Collie Dog</option>
                <option value="Smooth Fox Terrier Dog">Smooth Fox Terrier Dog</option>
                <option value="Spinone Italiano Dog">Spinone Italiano Dog</option>
                <option value="Spitz Dog">Spitz Dog</option>
                <option value="Springer Spaniel Dog">Springer Spaniel Dog</option>
                <option value="Squirrel Dog">Squirrel Dog</option>
                <option value="Standard Poodle Dog">Standard Poodle Dog</option>
                <option value="Standard Schnauzer Dog">Standard Schnauzer Dog</option>
                <option value="Sussex Spaniel Dog">Sussex Spaniel Dog</option>
                <option value="Swiss Mountain Dog">Swiss Mountain Dog</option>
                <option value="Terrier Dog">Terrier Dog</option>
                <option value="Tibetan Mastiff">Tibetan Mastiff</option>
                <option value="Tibetan Spaniel Dog">Tibetan Spaniel Dog</option>
                <option value="Tibetan Terrier Dog">Tibetan Terrier Dog</option>
                <option value="Timberwolf Dog">Timberwolf Dog</option>
                <option value="Toy Fox Terrier Dog">Toy Fox Terrier Dog</option>
                <option value="Toy Poodle Dog">Toy Poodle Dog</option>
                <option value="Unknown">Unknown</option>
                <option value="Vizsla Dog">Vizsla Dog</option>
                <option value="Walker Hound Dog">Walker Hound Dog</option>
                <option value="Weimaraner Dog">Weimaraner Dog</option>
                <option value="Weimaraner Mix Dog">Weimaraner Mix Dog</option>
                <option value="Welsh Terrier Dog">Welsh Terrier Dog</option>
                <option value="Westie Dog">Westie Dog</option>
                <option value="Wheaten Terrier Dog">Wheaten Terrier Dog</option>
                <option value="Whippet Dog">Whippet Dog</option>
                <option value="Wirehaired Dachshund Dog">Wirehaired Dachshund Dog</option>
                <option value="Wirehaired Pointing Griffon Dog">Wirehaired Pointing Griffon Dog</option>
                <option value="Yellow Lab Mix Dog">Yellow Lab Mix Dog</option>
                <option value="Yellow Labrador Dog">Yellow Labrador Dog</option>
                <option value="Yorkie Dog">Yorkie Dog</option>
                <option value="Yorkiepoo Dog">Yorkiepoo Dog</option>
                <option value="Yorkshire Terrier Mix Dog">Yorkshire Terrier Mix Dog</option>
            </select>
            <select name="lstCatsBreed" id="lstCatsBreed" style="display: none">
                <option value="Abyssinian Cat">Abyssinian Cat</option>
                <option value="American Bobtail Cat">American Bobtail Cat</option>
                <option value="American Curl Cat">American Curl Cat</option>
                <option value="American Longhair Cat">American Longhair Cat</option>
                <option value="Angora Cat">Angora Cat</option>
                <option value="Balinese Cat">Balinese Cat</option>
                <option value="Bengal Cat">Bengal Cat</option>
                <option value="Birman Cat">Birman Cat</option>
                <option value="Black And White Cat">Black And White Cat</option>
                <option value="Blue Persian Cat">Blue Persian Cat</option>
                <option value="Blue Russian Cat">Blue Russian Cat</option>
                <option value="Bombay Cat">Bombay Cat</option>
                <option value="British Shorthair Cat">British Shorthair Cat</option>
                <option value="Brown Tabby Cat">Brown Tabby Cat</option>
                <option value="Burmese Cat">Burmese Cat</option>
                <option value="Calico Cat">Calico Cat</option>
                <option value="Chartreux Cat">Chartreux Cat</option>
                <option value="Cornish Rex Cat">Cornish Rex Cat</option>
                <option value="Devonshire Rex Cat">Devonshire Rex Cat</option>
                <option value="Domestic Longhair Cat">Domestic Longhair Cat</option>
                <option value="Domestic Shorthair Cat">Domestic Shorthair Cat</option>
                <option value="Egyptian Mau Cat">Egyptian Mau Cat</option>
                <option value="European Burmese Cat">European Burmese Cat</option>
                <option value="Exotic Shorthair Cat">Exotic Shorthair Cat</option>
                <option value="Grey Tabby Cat">Grey Tabby Cat</option>
                <option value="Havana Brown Cat">Havana Brown Cat</option>
                <option value="Hemmingway Cat">Hemmingway Cat</option>
                <option value="Himalayan Cat">Himalayan Cat</option>
                <option value="Japanese Bobtail Cat">Japanese Bobtail Cat</option>
                <option value="Javanese Cat">Javanese Cat</option>
                <option value="Koi Cat">Koi Cat</option>
                <option value="Korat Cat">Korat Cat</option>
                <option value="Lynx Cat">Lynx Cat</option>
                <option value="Maine Coon Cat">Maine Coon Cat</option>
                <option value="Manx Cat">Manx Cat</option>
                <option value="Mix Cat">Mix Cat</option>
                <option value="Mixed Cat Breed">Mixed Cat Breed</option>
                <option value="Munchkin Cat">Munchkin Cat</option>
                <option value="Nebelung Cat">Nebelung Cat</option>
                <option value="Norwegian Forest Cat">Norwegian Forest Cat</option>
                <option value="Ocicat">Ocicat</option>
                <option value="Orange Tabby Cat">Orange Tabby Cat</option>
                <option value="Oriental Cat">Oriental Cat</option>
                <option value="Other Cat Breed">Other Cat Breed</option>
                <option value="Persian Cat">Persian Cat</option>
                <option value="Pixie Bob Cat">Pixie Bob Cat</option>
                <option value="Ragamuffin Cat">Ragamuffin Cat</option>
                <option value="Ragdoll Cat">Ragdoll Cat</option>
                <option value="Red Tabby Cat">Red Tabby Cat</option>
                <option value="Rock Cat">Rock Cat</option>
                <option value="Russian Blue Cat">Russian Blue Cat</option>
                <option value="Savannah Cat">Savannah Cat</option>
                <option value="Scottish Fold Cat">Scottish Fold Cat</option>
                <option value="Short Tortoise Shell Cat">Short Tortoise Shell Cat</option>
                <option value="Siamese Cat">Siamese Cat</option>
                <option value="Singapura Cat">Singapura Cat</option>
                <option value="Snowshoe Cat">Snowshoe Cat</option>
                <option value="Sokoke Cat">Sokoke Cat</option>
                <option value="Somali Cat">Somali Cat</option>
                <option value="Sphynx Cat">Sphynx Cat</option>
                <option value="Tabby Cat">Tabby Cat</option>
                <option value="Tabby Cat">Tabby Cat</option>
                <option value="Tonkinese Cat">Tonkinese Cat</option>
                <option value="Turkish Angora Cat">Turkish Angora Cat</option>
                <option value="Turkish Van Cat">Turkish Van Cat</option>
                <option value="Tuxedo Cat">Tuxedo Cat</option>
                <option value="Unknown">Unknown</option>
            </select>

            <input name="txtBreed" type="hidden" id="txtBreed" style="width: 96px" value="Unknown" />

        </div>


        <div id="vetLookupPopup" title="Vet Lookup">
            <iframe id="lookupFrame" width="480px;" height="300px;" frameborder="0"></iframe>
        </div>

        <script type="text/javascript" language="javascript">

            $(document).ready(function () {

                jQuery('img').each(function () {
                    var src = jQuery(this).attr('src');
                    if (src.indexOf("vetdepot.com") > -1) {
                        var sArray = src.split("vetdepot.com");
                        if (sArray.length > 1) {
                            src = "https://www.vetdepot.com" + sArray[1];

                            sArray = src.split(".jpg");
                            if (sArray.length > 1)
                                src = sArray[0] + ".jpg";

                            jQuery(this).attr('src', src);
                        }
                    }
                });

            });

            $("#<%=drpPetType.ClientID %>").change(function () {
                //first clear breed dropdown and textbox
                $("#<%=drpBreed.ClientID %>").empty();
                $("#<%=drpBreed.ClientID %>").hide();
                $("#<%=txtOtherPetType.ClientID %>").val("");
                $("#<%=txtOtherPetType.ClientID %>").hide();

                if ($("#<%=drpPetType.ClientID %>").val() == "Dog") {
                    $('#<%=drpBreed.ClientID %>').append($('<option>', {
                        value: '',
                        text: ''
                    }));

                    $("#lstDogsBreed option").each(function (i) {
                        $('#<%=drpBreed.ClientID %>').append($('<option>', {
                            value: $(this).val(),
                            text: $(this).text()
                        }));
                    });
                    $("#<%=drpBreed.ClientID %>").show();
                }
                else if ($("#<%=drpPetType.ClientID %>").val() == "Cat") {
                    $('#<%=drpBreed.ClientID %>').append($('<option>', {
                        value: '',
                        text: ''
                    }));

                    $("#lstCatsBreed option").each(function (i) {
                        $('#<%=drpBreed.ClientID %>').append($('<option>', {
                            value: $(this).val(),
                            text: $(this).text()
                        }));
                    });
                    $("#<%=drpBreed.ClientID %>").show();
                }
                else
                    $("#<%=txtOtherPetType.ClientID %>").show();
            });

            function SaveVet() {
                var b = validateVetBeforeSaving();

                if (b) {
                    var theName = $.trim($("#<%=txtVetName.ClientID %>").val());
                    var theClinicName = $.trim($("#<%=txtClinicName.ClientID %>").val());
                    var thePhone = $.trim($("#<%=txtPhone.ClientID %>").val());
                    var theFax = $.trim($("#<%=txtFax.ClientID %>").val());
                    var theStateCode = $.trim($("#<%=drpState.ClientID %>").val());
                    var thePostalCode = $.trim($("#<%=txtPostCode.ClientID %>").val());

                    document.getElementById('<%=hdnVetName.ClientID  %>').value = theName;
                    document.getElementById('<%=hdnVetClinicName.ClientID  %>').value = theClinicName;
                    document.getElementById('<%=hdnVetPhone.ClientID  %>').value = thePhone;
                    document.getElementById('<%=hdnVetFax.ClientID  %>').value = theFax;
                    document.getElementById('<%=hdnVetStateCode.ClientID  %>').value = theStateCode;
                    document.getElementById('<%=hdnVetPostalCode.ClientID  %>').value = thePostalCode;

                    document.getElementById('<%=form1.ClientID %>').submit();
                }
            }

            function SavePet() {
                var b = validatePetBeforeSaving();

                if (b) {
                    var theName = $.trim($("#<%=txtPetName.ClientID %>").val());
                    var theOwner = $.trim($("#<%=txtPetOwner.ClientID %>").val());
                    var theType = $.trim($("#<%=drpPetType.ClientID %>").val());
                    var theBreed = $.trim($("#<%=drpBreed.ClientID %>").val());
                    var theOtherBreed = $.trim($("#<%=txtOtherPetType.ClientID %>").val());
                    var thePetWeight = $.trim($("#<%=txtWeight.ClientID %>").val());
                    var theDOBMonth = $.trim($("#<%=drpBDayMonth.ClientID %>").val());
                    var theDOBDay = $.trim($("#<%=drpBDayDay.ClientID %>").val());
                    var theDOBYear = $.trim($("#<%=drpBDayYear.ClientID %>").val());
                    var thePetMeds = $.trim($("#<%=txtAllergies.ClientID %>").val());
                    var thePetConditions = $.trim($("#<%=txtConditions.ClientID %>").val());
                    var thePetAllergies = $.trim($("#<%=txtAllergies.ClientID %>").val());

                    var theGender = "m";
                    var rdlGender = document.getElementById('<%=rdlGender.ClientID %>');
                    var radios = rdlGender.getElementsByTagName("input");
                    if (radios[1].checked = true) theGender = "f";

                    var prego = "0";
                    if (document.getElementById('<%=chkIsPregnant.ClientID  %>').checked)
                        prego = "1";

                    document.getElementById('<%=hdnPetName.ClientID  %>').value = theName;
                    document.getElementById('<%=hdnPetOwner.ClientID  %>').value = theOwner;
                    document.getElementById('<%=hdnPetType.ClientID  %>').value = theType;
                    document.getElementById('<%=hdnPetBreed.ClientID  %>').value = theBreed;
                    document.getElementById('<%=hdnPetOtherType.ClientID  %>').value = theOtherBreed;
                    document.getElementById('<%=hdnPetWeight.ClientID  %>').value = thePetWeight;
                    document.getElementById('<%=hdnDOBMonth.ClientID  %>').value = theDOBMonth;
                    document.getElementById('<%=hdnDOBDay.ClientID  %>').value = theDOBDay;
                    document.getElementById('<%=hdnDOBYear.ClientID  %>').value = theDOBYear;
                    document.getElementById('<%=hdnPetMeds.ClientID  %>').value = thePetMeds;
                    document.getElementById('<%=hdnPetConditions.ClientID  %>').value = thePetConditions;
                    document.getElementById('<%=hdnPetAllergies.ClientID  %>').value = thePetAllergies;
                    document.getElementById('<%=hdnPetGender.ClientID  %>').value = theGender;
                    document.getElementById('<%=hdnPetPrego.ClientID  %>').value = prego;

                    document.getElementById('<%=form1.ClientID %>').submit();
                }
            }

            function validateVetBeforeSaving() {
                var vVetName = $.trim($("#<%=txtVetName.ClientID %>").val());
                vVetName = vVetName.replace('  ', ' ').replace('  ', ' ').replace('  ', ' ');
                if (vVetName.length == 0) {
                    alert("Please enter the Vet's name");
                    $("#txtVetName").focus();
                    return false;
                }

                var vPhone = $.trim($("#<%=txtPhone.ClientID %>").val());
                if (vPhone.length < 10) {
                    alert("Please enter a 10 digit phone number");
                    $("#<%=txtPhone.ClientID %>").focus();
                    return false;
                }

                var vFax = $.trim($("#<%=txtFax.ClientID %>").val());
                if (vFax.length < 10) {
                    alert("Please enter a 10 digit fax number");
                    $("#<%=txtFax.ClientID %>").focus();
                    return false;
                }

                return true;
            }

            function validatePetBeforeSaving() {

                if ($("#<%=txtPetName.ClientID %>").val().trim() == "") {
                    alert("Pet name is required");
                    return false;
                }

                if ($("#<%=txtPetOwner.ClientID %>").val().trim() == "") {
                    alert("Pet owner is required");
                    return false;
                }

                if ($("#<%=drpPetType.ClientID %>").val().trim() == "" || $("#<%=drpPetType.ClientID %>").val().trim() == "Pet Type") {
                    alert("Pet type is required");
                    return false;
                }

                return true;
            }

            function AddVet(isEdit, rowNum, drpClientID) {

                var drp = document.getElementById(drpClientID);
                var vetData = drp.options[drp.selectedIndex].value;
                if (vetData == "0") vetData = "";

                document.getElementById('<%=hdnPostbackType.ClientID  %>').value = "VET";
                document.getElementById('<%=hdnPostbackRowNum.ClientID  %>').value = rowNum;

                            document.getElementById('<%=txtVetName.ClientID  %>').value = "";
                            document.getElementById('<%=txtClinicName.ClientID  %>').value = "";
                            document.getElementById('<%=txtPostCode.ClientID  %>').value = "";
                            document.getElementById('<%=txtPhone.ClientID  %>').value = "";
                            document.getElementById('<%=txtFax.ClientID  %>').value = "";
                            document.getElementById('<%=drpState.ClientID %>').value = "";
                            document.getElementById('<%=txtPostCode.ClientID  %>').value = "";

                            if (vetData.length > 0 && isEdit) {
                                //ID|CustomerId|VetName|VetClinic|VetPhone|VetFax|VetStateCode|VetPostalCode
                                var sArray = vetData.split("|");

                                document.getElementById('<%=hdnPostbackEditID.ClientID  %>').value = sArray[0];
                    document.getElementById('<%=hdnPostbackCustomerID.ClientID  %>').value = sArray[1];
                    document.getElementById('<%=txtVetName.ClientID  %>').value = sArray[2];
                    document.getElementById('<%=txtClinicName.ClientID  %>').value = sArray[3];
                    document.getElementById('<%=txtPhone.ClientID  %>').value = sArray[4];
                    document.getElementById('<%=txtFax.ClientID  %>').value = sArray[5];

                    if (sArray[6].length > 0)
                        document.getElementById('<%=drpState.ClientID %>').value = sArray[6];
                    else
                        document.getElementById('<%=drpState.ClientID %>').value = "";

                    document.getElementById('<%=txtPostCode.ClientID  %>').value = sArray[7];
                }
                else if (vetData.length == 0 && isEdit) return false;

                $("#vetPopup").dialog({
                    modal: true,
                    width: "600"
                    //buttons: {
                    //    Ok: function () {
                    //        $(this).dialog("close");
                    //    }
                    //}
                });

            }

            function AddPet(isEdit, rowNum, drpClientID) {

                var drp = document.getElementById(drpClientID);
                var petData = drp.options[drp.selectedIndex].value;
                if (petData == "0") petData = "";

                document.getElementById('<%=hdnPostbackType.ClientID  %>').value = "PET";
                document.getElementById('<%=hdnPostbackRowNum.ClientID  %>').value = rowNum;

                var rdlGender = document.getElementById('<%=rdlGender.ClientID %>');
                var radios = rdlGender.getElementsByTagName("input");

                $("#<%=drpBreed.ClientID %>").empty();
                $("#<%=drpBreed.ClientID %>").hide();
                $("#<%=txtOtherPetType.ClientID %>").val("");
                $("#<%=txtOtherPetType.ClientID %>").hide();

                document.getElementById('<%=txtPetName.ClientID  %>').value = "";
                document.getElementById('<%=txtPetOwner.ClientID  %>').value = "";
                document.getElementById('<%=drpPetType.ClientID  %>').value = "";
                document.getElementById('<%=drpBreed.ClientID  %>').value = "";
                document.getElementById('<%=txtOtherPetType.ClientID  %>').value = "";
                document.getElementById('<%=txtWeight.ClientID %>').value = "";
                document.getElementById('<%=drpBDayMonth.ClientID  %>').value = "";
                document.getElementById('<%=drpBDayDay.ClientID  %>').value = "";
                document.getElementById('<%=drpBDayYear.ClientID  %>').value = "";
                document.getElementById('<%=txtTakingMedications.ClientID  %>').value = "";
                document.getElementById('<%=txtConditions.ClientID  %>').value = "";
                document.getElementById('<%=txtAllergies.ClientID  %>').value = "";
                radios[0].checked = true;
                radios[1].checked = false;
                document.getElementById('<%=chkIsPregnant.ClientID  %>').checked = false;

                if (petData.length > 0 && isEdit) {
                    //ID|CustomerId|PetName|PetOwner|PetType|PetBreed|PetGender|PetWeight|PetAllergies|PetMedications|PetConditions|PetDOBMonth|PetDOBDay|PetDOBYear|PetIsPregnant
                    var sArray = petData.split("|");

                    document.getElementById('<%=hdnPostbackEditID.ClientID  %>').value = sArray[0];
                    document.getElementById('<%=hdnPostbackCustomerID.ClientID  %>').value = sArray[1];
                    document.getElementById('<%=txtPetName.ClientID  %>').value = sArray[2];
                    document.getElementById('<%=txtPetOwner.ClientID  %>').value = sArray[3];
                    document.getElementById('<%=drpPetType.ClientID  %>').value = sArray[4];

                    document.getElementById('<%=drpBreed.ClientID  %>').value = sArray[5];
                    if (document.getElementById('<%=drpBreed.ClientID  %>').value == "") {
                        document.getElementById('<%=txtOtherPetType.ClientID  %>').value = sArray[5];
                        $("#<%=txtOtherPetType.ClientID %>").show();
                    }
                    else
                    {
                        $("#<%=drpBreed.ClientID %>").show();
                    }

                    document.getElementById('<%=txtWeight.ClientID  %>').value = sArray[7];
                    document.getElementById('<%=drpBDayMonth.ClientID  %>').value = sArray[11];
                    document.getElementById('<%=drpBDayDay.ClientID  %>').value = sArray[12];
                    document.getElementById('<%=drpBDayYear.ClientID  %>').value = sArray[13];
                    document.getElementById('<%=txtTakingMedications.ClientID  %>').value = sArray[9];
                    document.getElementById('<%=txtConditions.ClientID  %>').value = sArray[10];
                    document.getElementById('<%=txtAllergies.ClientID  %>').value = sArray[8];

                    if (sArray[6] == "f") {
                        radios[0].checked = false;
                        radios[1].checked = true;
                    }

                    if(sArray[14] == "1")
                        document.getElementById('<%=chkIsPregnant.ClientID  %>').checked = true;
                }
                else if (petData.length == 0 && isEdit) return false;

                $("#petPopup").dialog({
                    modal: true,
                    width: "600"
                    //buttons: {
                    //    Ok: function () {
                    //        $(this).dialog("close");
                    //    }
                    //}
                });

            }

            function LookupVet() {

                document.getElementById("lookupFrame").src = "vetlookup.aspx";

                $("#vetLookupPopup").dialog({
                    modal: true,
                    width: "500"
                    //buttons: {
                    //    Ok: function () {
                    //        $(this).dialog("close");
                    //    }
                    //}
                });

            }

            function CloseLookup(result) {
                if (result != "") {
                    var theArray = result.split("|");
                    //var ret = theName + "|" + theClinic + "|" + theCity + "|" + theState + "|" + theZip + "|" + thePhone + "|" + theFax;

                    var theName = theArray[0];
                    var theClinic = theArray[1];
                    var theCity = theArray[2];
                    var theState = theArray[3];
                    var theZip = theArray[4];
                    var thePhone = theArray[5];
                    var theFax = theArray[6];

                    document.getElementById('<%=txtVetName.ClientID  %>').value = theName;
                    document.getElementById('<%=txtClinicName.ClientID  %>').value = theClinic;
                    document.getElementById('<%=txtPostCode.ClientID  %>').value = theZip;
                    document.getElementById('<%=txtPhone.ClientID  %>').value = thePhone;
                    document.getElementById('<%=txtFax.ClientID  %>').value = theFax;

                    SelectElement('<%=drpState.ClientID %>', theState);
                }

                $('#vetLookupPopup').dialog('close')
            }

            function SelectElement(id, valueToSelect) {
                var element = document.getElementById(id);
                element.value = valueToSelect;
            }

            function validateRxFields() {

                return true;

            }

        </script>

    </form>

</body>
</html>
