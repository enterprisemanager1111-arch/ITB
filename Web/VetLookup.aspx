<%@ Page Language="C#" ValidateRequest="false" AutoEventWireup="true" CodeFile="VetLookup.aspx.cs" CodeBehind="VetLookup.aspx.cs" Inherits="AspDotNetStorefront.VetLookup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Vet Lookup</title>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <link href="/rxPopup_files/lightbox.css" type="text/css" rel="Stylesheet" />
    <link href="/rxPopup_files/lightbox2.css" type="text/css" rel="Stylesheet" />
    <script type="text/javascript" src="/rxPopup_files/external/jquery.js"></script>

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

</head>
<body>
    <form id="form1" runat="server">

        <div id="GenericPopUpContainer">
            <div class="poperror">
            </div>
            <div id="pnlEdit">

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
                        <span id="lblCity" class="fl w80">City</span>
                        <asp:TextBox ID="txtCity" runat="server" MaxLength="50" CssClass="f1"></asp:TextBox>
                    </div>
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

                <div id="divLookup" class="isrow" style="width: 100%;">
                    <asp:Literal ID="litResults" runat="server"></asp:Literal>
                </div>

            </div>

            <div class="isrow" style="clear: both; float: left; width: 100%; text-align: center;">
                <input type="submit" name="btnLookup" value="Lookup.." id="btnLookup" tabindex="2" class="btnClass mrt8" onclick="javascript: LookupValidation();" />
                <input type="button" name="btnCancel" value="Cancel" id="btnCancel" tabindex="3" class="btnClass mrt8" onclick="javascript: parent.CloseLookup(''); " />
            </div>

        </div>

        <script language="javascript" type="text/javascript">

            function LookupValidation()
            {
                var vetName = $("#<%=txtVetName.ClientID %>").val();
                var vetClinic = $("#<%=txtClinicName.ClientID %>").val();
                var vetCity = $("#<%=txtCity.ClientID %>").val();
                var vetState = $("#<%=drpState.ClientID %>").val();

                var infoFilledOut = false;
                if(vetCity != "" && vetState != "") infoFilledOut = true;
                if(vetName != "" || vetClinic != "") infoFilledOut = true;

                if (infoFilledOut == false) {
                    alert('To use lookup, please fill out either the vet name, vet clinic name, or city/state combo.');
                    return false;
                }

                return true;
            }

            function LookupItemClick(theName, theClinic, theCity, theState, theZip, thePhone, theFax)
            {
                var ret = theName + "|" + theClinic + "|" + theCity + "|" + theState + "|" + theZip + "|" + thePhone + "|" + theFax;

                parent.CloseLookup(ret);
            }

        </script>

    </form>

</body>
</html>
