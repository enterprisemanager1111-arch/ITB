<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RxPopupIE.aspx.cs" Inherits="vdAPI567_RxPopupIE" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <title>
        Pharmacy
    </title>
    <meta name="robots" content="noindex, nofollow" />
    <meta name="googlebot" content="noindex, nofollow" />
    
    <!--<meta http-equiv="X-UA-Compatible" content="IE=EmulateIE8" />-->
    <meta http-equiv="X-UA-Compatible" content="IE=Edge" />
    <meta http-equiv="content-language" content="en-us" />
    <script type="text/javascript" src="/rxPopup_files/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="/rxPopup_files/placeholders.min.js"></script>
    <script type="text/javascript" src="/rxPopup_files/jquery.reveal2.js"></script>
    <script type="text/javascript" src="/rxPopup_files/c_rx-api2.js"></script>
    <link rel="stylesheet" href="/rxPopup_files/c_reveal.css" type="text/css" media="screen" />
    

    <style type="text/css">
        @charset "utf-8";

        @font-face {
            font-family: 'gothic';
            src: url('/rxPopup_files/gothic.eot');
            src: local('/rxPopup_files/gothic'), url('/rxPopup_files/gothic.woff') format('woff'), url('/rxPopup_files/gothic.ttf') format('truetype');
        }

        @media (max-width: 660px) {
            .row1, .row2 {
                width: 100%
            }
        }

        @media (max-width: 980px) {
            .w50 {
                width: 100%
            }

            .info-one, .info-two, .container {
                width: 100%
            }

            .div-tab-container {
                width: 95%
            }

            .vipps, .f17, .checkout-btn, #pVippsAgreement, .divAddress span {
                font-size: 20px
            }

            #tblPartnerRxItems select {
                height: 40px;
                padding: 5px
            }

            .checkout-btn, .add-pet-btn {
                padding: 10px;
                letter-spacing: -1px
            }
        }

        @media (min-width: 661px) {
            .row1 {
                width: 39%;
                margin-right: 1%
            }

            .row2 {
                width: 60%
            }
        }

        @media (min-width: 981px) {
            .w50 {
                width: 285px
            }

            .info-one, .info-two {
                width: 48%
            }

            .container {
                width: 80%
            }

            .div-tab-container {
                width: 94%
            }

            .f17 {
                font-size: 15px
            }

            .checkout-btn {
                font-size: 16px
            }

            .divAddress span {
                font-size: 15px
            }

            #tblPartnerRxItems select {
                height: 30px
            }

            .checkout-btn {
                padding: 5px 15px
            }

            .add-pet-btn {
                padding: 4px 8px
            }
        }

        .vam {
            display: flex;
            align-items: center
        }

        .divAddress {
            float: left;
            width: 170px
        }

        .rx-buttons {
            float: left;
            width: 230px
        }

        .autoship td a {
            color: #41bfd3;
            text-decoration: none
        }

        ::-webkit-input-placeholder {
            color: #72706e;
            font-weight: 400
        }

        body {
            font-size: 15px;
            background-color: #f3f2f0;
            color: #333;
            font-family: "gothic",Arial,Helvetica,sans-serif;
            margin: 0;
            padding: 0
        }

        #rx-checkout-buttons {
            width: 80%;
            float: right
        }

        .info {
            width: 100%
        }

        #imgLogo {
            float: right;
            margin: 0 20px 12px;
            width: 170px
        }

        #ibtnCheckout {
            margin: 15px 0 0;
            float: right
        }

        .nb {
            font-weight: 400 !important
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
            text-transform: uppercase
        }

        .divRxExceeds {
            width: 100%
        }

        .info-one, .info-two {
            float: left
        }

        .info-one {
            margin-right: 4%
        }

        .container {
            margin: auto
        }

        #tblPartnerRxItems td {
            vertical-align: top
        }

        .rxheader {
            padding-bottom: 20px !important;
            text-align: center
        }

        .row1 {
            clear: both
        }

        #header {
            margin: 0;
            padding: 0;
            width: 95%;
            overflow: hidden
        }

        .logo {
            float: left;
            padding: 20px 0 15px 15px;
            width: 440px
        }

        #tblPartnerRxItems select {
            font-family: 'gothic'
        }

        #tblPartnerRxItems .pimg {
            width: 120px;
            float: left;
            margin-right: 10px
        }

        #tblPartnerRxItems .rimg {
            float: left;
            margin-left: 10px;
            margin-top: 50px
        }

        #tblPartnerRxItems b, .divReqField b {
            color: red
        }

        .divReqField {
            border-top: 4px solid silver;
            font-weight: 700;
            margin-top: 20px;
            padding: 20px 0 0;
            width: 100%
        }

        .pb-10 {
            padding: 0 0 10px !important
        }

        .div-tab-container {
            background-color: #fff;
            border-radius: 10px;
            box-shadow: 0 0 8px #777;
            margin: 20px;
            clear: both;
            float: left
        }

            .div-tab-container .panel-container {
                background-color: #fff;
                border: 1px solid #e0e0e0;
                padding: 10px;
                overflow: hidden
            }

        .objError {
            box-shadow: 0 0 8px #ff6d00
        }

        .div-rx-items-container {
            padding: 20px;
            margin: auto
        }

        .div-tab-header, .divVIPPSAgreementTitle h2 {
            font-weight: 700;
            font-size: 23px;
            background: #f84000 none repeat scroll 0 0;
            color: white;
            height: 50px;
            padding: 15px 5px 0 20px;
            border-radius: 6px 6px 0 0;
            text-align: left
        }

        .vipps, .pharmacyContact {
            color: #333;
            font-weight: 700
        }

        #btnContinueShopping {
            float: right
        }

        .DivTopBar {
            background: #e9c020 !important;
            height: 5px;
            width: 100%
        }

        .pharmacyContact > strong {
            float: left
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
            width: 85px
        }

        .cssPet, .cssVet, .cssRxDelivery {
            text-transform: capitalize;
            width: 270px;
            float: left;
            margin: 0 10px 5px 0
        }

        .mb-30 {
            margin-bottom: 30px
        }

        #divVIPPSAgreement {
            padding-top: 0 !important
        }

        .divVIPPSAgreementText {
            float: left;
            text-align: left;
            padding: 10px
        }

        .divVIPPSAgreementTitle {
            float: left;
            text-align: left
        }

            .divVIPPSAgreementTitle h2 {
                width: 585px;
                margin-top: 0 !important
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
            width: 75px
        }

        a {
            color: #41bfd3;
            font-weight: 700
        }

        #VetVippsSection {
            bottom: 0;
            display: block;
            right: 0;
            position: fixed;
            z-index: 1000
        }

        a.vipps2 {
            position: relative;
            text-decoration: none;
            z-index: 25
        }

            a.vipps2 span {
                display: none;
                text-decoration: none
            }

        .divAddress span {
            color: #333;
            font-weight: 700;
            text-transform: capitalize;
            float: left
        }

        .divAddress label {
            color: #ff6d00 !important;
            font-size: 17px;
            font-weight: 700;
            padding: 0;
            text-transform: capitalize;
            float: left;
            clear: both
        }

        .divRxCard {
            width: 270px;
            color: #747474;
            float: left;
            font-size: 14px;
            margin-bottom: 30px
        }

            .divRxCard span {
                float: left;
                margin-right: 5px
            }

            .divRxCard p, .divRxCard label, .divRxExceeds {
                float: left;
                text-transform: capitalize
            }

            .divRxCard p, .divRxExceeds {
                color: #41bfd3;
                font-weight: 700;
                margin: 0
            }

            .divRxCard table {
                border: 1px solid #ccc;
                text-align: center;
                width: 100%
            }

                .divRxCard table th {
                    background: #ccc none repeat scroll 0 0;
                    border-bottom: 1px solid #e0e0e0;
                    color: #747474;
                    font-weight: 700;
                    padding: 2px !important;
                    text-transform: uppercase;
                    vertical-align: middle
                }

                .divRxCard table td {
                    padding: 2px !important;
                    border-top: 1px solid #f6f6f6;
                    padding: 20px 10px;
                    vertical-align: top
                }

        #lblMsgError {
            background-color: #f2dede;
            border: 1px solid #eed3d7;
            border-radius: 4px;
            color: #b94a48 !important;
            font-size: 15px !important;
            margin: 10px;
            padding: 10px;
            text-shadow: 0 1px 0 rgba(255,255,255,0.5)
        }

        .mt10 {
            margin-top: 10px
        }

        .mt20 {
            margin-top: 20px
        }

        .mtb40 {
            margin: 40px 0
        }

        .fr {
            float: right
        }

        .fl {
            float: left
        }

        .cb {
            clear: both
        }

        .tal {
            text-align: left
        }

        .w80 {
            width: 50%
        }
    </style>
    <!--GB_Stuff start-->
    <script type="text/javascript">
        var GB_ROOT_DIR = "./rxPopup_files/";
        document.domain = "heartlandvetsupply.com";
    </script>

    <script async="" type="text/javascript" src="./rxPopup_files/c_greybox.js"></script>
    <link rel="stylesheet" href="./rxPopup_files/c_greybox.min.css" type="text/css" media="all" />
    <!--GB_Stuff end-->
</head>
<body>
    <form id="frmOrderRx" runat="server" method="post">

    </form>
</body>
</html>
