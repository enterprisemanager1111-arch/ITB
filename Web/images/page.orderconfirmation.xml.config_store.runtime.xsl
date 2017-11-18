<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:aspdnsf="urn:aspdnsf" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="aspdnsf msxsl">
  <xsl:output method="html" omit-xml-declaration="yes" indent="no" encoding="utf-8" />
  <xsl:param name="LocaleSetting" select="/root/Runtime/LocaleSetting" />
  <xsl:param name="OrderNumber">
    <xsl:value-of select="/root/Runtime/OrderNumber" />
  </xsl:param>
  <xsl:param name="StoreURL">
    <xsl:value-of select="/root/Runtime/StoreUrl" />
  </xsl:param>
  <xsl:param name="DownloadsUrl">
    <xsl:value-of select="aspdnsf:BuildRoute('Index','Downloads')" />
  </xsl:param>
  <xsl:template match="/">
    <xsl:param name="PaymentMethod">
      <xsl:value-of select="/root/Orders/Order/PaymentMethod" />
    </xsl:param>
    <xsl:param name="CustomerID">
      <xsl:value-of select="/root/Orders/Order/CustomerID" />
    </xsl:param>
    <xsl:param name="PMCleaned">
      <xsl:value-of select="aspdnsf:CleanPaymentMethod($PaymentMethod)" />
    </xsl:param>
    <xsl:param name="ReceiptUrlParameters">
      <param name="OrderNumber" value="{$OrderNumber}" />
    </xsl:param>
    <xsl:param name="ReceiptURL">
      <xsl:value-of select="aspdnsf:BuildRoute('index', 'receipt', msxsl:node-set($ReceiptUrlParameters))" />
    </xsl:param>
    <!--by citytech-->
    <xsl:param name="Email">
      <xsl:value-of select="/root/Orders/Order/Email" />
    </xsl:param>
    <xsl:param name="IncludeGoogleTrackingCode">
      <xsl:value-of select="aspdnsf:AppConfig('IncludeGoogleTrackingCode')" />
    </xsl:param>
    <xsl:param name="IncludeOvertureTrackingCode">
      <xsl:value-of select="aspdnsf:AppConfig('IncludeOvertureTrackingCode')" />
    </xsl:param>
    <xsl:param name="productid">
      <xsl:value-of select="/root/OrderItems/Item/ProductID" />
    </xsl:param>
    <xsl:param name="pSEAltText" select="/root/OrderItems/Item/SEAltText"></xsl:param>
    <xsl:param name="pName" select="/root/OrderItems/Item/Name"></xsl:param>
    <xsl:param name="skinsid">
      <xsl:value-of select="/root/Orders/Order/SkinID" />
    </xsl:param>
    <xsl:param name="mesg">
      <xsl:value-of select="aspdnsf:StringResource('orderconfirmationmessage')" disable-output-escaping="yes" />
    </xsl:param>
    <xsl:param name="AltText">
      <xsl:choose>
        <xsl:when test="$pSEAltText=''">
          <xsl:value-of select="$pName" />
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="$pSEAltText" />
        </xsl:otherwise>
      </xsl:choose>
    </xsl:param>
    <xsl:variable name="pageurlfb">
      <xsl:value-of select="concat('http://www.heartlandvetsupply.com/p-',ProductID,'-',$AltText,'.aspx')"></xsl:value-of>
    </xsl:variable>
    <div id="ordcnfrmmaindiv">
      <script src="//ajax.googleapis.com/ajax/libs/jqueryui/1.10.4/jquery-ui.min.js"></script>
      <script type="text/javascript"><![CDATA[
               
                 function sendmailck() {
                      var Toadrs=document.getElementById("emaitxtbox").value;
                      if ($.trim(Toadrs).length == 0) {
                      alert('Please enter valid email address');                  
                      }
                      else
                      {
                       emadrschk();
                      }          
                   }    
 
                  function emadrschk()
                  {
                  var semail=document.getElementById("emaitxtbox").value;
                  var filter = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
                  if (filter.test(semail)) {
                    sendmaile();
                  }
                  else {
                      alert("Email address is not valid");
                  }
                 
                  }
                  function sendmaile() {
                
                 var Toadres=document.getElementById("emaitxtbox").value;
                 var fromadrs=document.getElementById("emailvelue").value;
                 var mesage=document.getElementById("messages").value;
                 var cstid=document.getElementById("custmid").value;
                 var skinsidd=document.getElementById("skinssid").value;
                 var ordernumr=document.getElementById("ordnumid").value;
                       
                $.ajax({
                   type: "POST",
                   url: "/CheckoutConfirmation/sendEmail",
                   data: '{FrmAddress: "' + fromadrs + '" , Toaddres: "' + Toadres + '" , Mesage:  "' + mesage + '" , Custid: "' + cstid + '" , Skinids : "' + skinsidd + '" , ordernumber:"' + ordernumr + '"}',
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: OnSuccess,
                      failure: function(response) {
                     alert(response.d);
                     }       
                   });  
               }
                 function OnSuccess(response) {
                    alert('Thank you for sharing');
                    //alert(response.d);
                  }
            ]]></script>
      <div>
        <style type="text/css">
              #ordcnfrmmaindiv
              {
              width:1190px;
              height:auto;
              margin:0px auto;
              background-color:#ffffff;

              }
              #cnfrmmiddle
              {
              width:1000px;
              min-height:auto;
              margin:0px auto;
              background-color:#ffffff;
              margin-left: 20px!important;
              }
              #cnfrmgape
              {
              width:100%;
              height:25px !important;
              }
              #cnfrmthaks
              {
              height:60px;
              width:100%;
              background-image:url(/images/hader-bg.png);
              background-repeat:repeat;
              margin-left: -30px;
              padding-left: 48px;
              padding-top: 3px;
              }
              #cnfrmthaks h1
              {
              color: #2E2E2E;
              font-family: arial;
              font-size: 24px;
              margin:0px !important;
              padding: 2px 0px 0px 0px !important;
              font-weight: bold;
              }
              #cnfrmthaks span
              {
              color:#181818;
              font-size:13px;
              font-weight:bold;
              font-family: arial;
              }
              #cnfrmthaks a
              {
              font-weight:bold;
              font-size:13px;
              color:#8a0202;
              }
              #receivefbmiddle
              {
              margin-top:10px;
              width:100%;
              height:auto;
              }
              #receiveleft
              {
              float:left;
              width:550px;
              height:auto;
              }

              #receiveleft span
              {
              margin-top:10px !important;
              font-size:16px;
              color:#181818;
              font-family:arial;
              }
              #receiveright
              {
              float:right;
              width:450px;
              height:auto;
              }
              #confrmftr
              {
              clear:both;
              width:100%;
              height:20px;
              }
              #lftfirst
              {
              clear:left;
              float:left;
              font-weight:bold;

              }
              #lftsecond
              {
              clear:left;
              float:left;
              margin-top:10px !important;
              }
              #lftsecond h2
              {
              font-size:16px !important;
              font-family:arial;
              color:#181818 ;
              margin-bottom: 5px !important;
              }
              #lftsecond .email
              {
              font-weight:bold;
              font-size:13px;
              margin-bottom: 5px !important;
              color:#8a0202;

              }
              #lftthird
              {
              clear:left;
              float:left;
              margin-top:10px !important;
              }
              #lftthird span
              {
              font-weight:bold;
              font-size:13px;
              color:#2e2e2e;
              font-family:arial;
              }
              #lftthird a
              {
              font-weight:bold;
              font-size:13px;
              color:#8a0202;
              font-family:arial;
              text-decoration:underline;
              }
              #cnfrmshare
              {
              clear:left;
              float:left;
              padding:5px !important;
              padding-right: 60px !important;
              border:1px solid #f1f1f1;
              font-size:18px;
              color:#262626;
              font-family:arial;
              margin-top:20px;
              }
              #fbshareidv
              {
              margin-top:10px;
              clear:left;
              float:left;
              padding:5px 0px 2px 7px !important;
              border:1px solid #f1f1f1;
              background-color:#e5e5e5 !important;
              width:95%;
              }
              #fbshareidv span
              {
              clear:left;
              float:left;
              background-color:#e5e5e5;
              }
              #cnfrmshare #shareid
              {
              float:left;
              background-image:url(/images/share.png);
              background-repeat:no-repeat;
              position:relative;
              width:35px !important;
              height:25px !important;
              padding-right: 0px;
              }
              #fbshareidv #sharefb
              {
              float:left;
              background-image:url(/images/fbshare.png);
              background-repeat:no-repeat;
              position:relative;
              width:84px !important;
              height:25px !important;
              padding-right: 10px;
              }
              #showingproduct
              {
              float:left;
              padding-top:10px;
              border: 1px solid #E5E5E5;
              height:auto;
              width:95%;
              padding:10px 0px 0px 0px;
              margin-top:-1px !important;
              }
              .confirmproductimage img
              {
              width:100px !important;
              height:50px !important;
              }
              .ordcnfrmsecondtable
              {
              float:left;width:300px;
              }
              .ordcnfrmfirsttable
              {
              float:left; width:120px;margin-left: 30px;
              }
              .ordcnfrmthirdtable
              {
              float:left; width:46px;
              }
              .confirmproductiName
              {
              clear:left;
              float:left;
              width:300px !important;
              padding-top:0px !important;
              height:65px !important;
              color:#262626;
              font-family:arial;
              font-size:14px;
              }
              .confirmproductiquantity
              {
              text-align:right;
              width:45px !important;
              padding-top:10px !important;
              height:35px !important;
              }
              #tweetshare
              {
              clear:left;
              float:left;
              margin-top:10px !important;
              }
              .tweetbtn{
              background-color: #E5E5E5 !important;
              border: 1px solid #F1F1F1;
              clear: left;
              float: left;
              margin-top: 5px;
              padding: 5px 0 2px 7px !important;
              width: 95%;
              }
              .tweetbtn a
              {
              background-image: url("/images/twet.png");
              background-repeat: no-repeat;
              float: left;
              height: 25px !important;
              padding-right: 10px;
              position: relative;
              width: 80px !important;

              }
              .tweetshare
              {
              border:1px solid #E5E5E5;
              margin-top: -1px;
              float: left;
              height: auto;
              padding: 10px 0 0 0px;
              width: 95%;
              }
              .tweetshare .twetdiv
              {
              margin: 10px 0 10px 100px;
              width: 339px;
              height: 30px;
              }
              .emaildiv
              {
              background-color: #E5E5E5 !important;
              border: 1px solid #F1F1F1;
              clear: left;
              float: left;
              margin-top: 5px;
              padding: 3px 0 2px 7px !important;
              width: 95%;
              }

              .emaildiv a {
              background-image: url("/images/msgbox.png");
              background-repeat: no-repeat;
              float: left;
              height: 15px !important;
              padding-right: 0px !important;
              margin-right: 3px;
              position: relative;
              width: 20px !important;
              margin-top:5px !important
              }
              #emailsend
              {
              border:1px solid #E5E5E5;
              margin-top:-1px;
              float: left;
              height: auto;
              padding: 10px 0 0 0px;
              width: 95%;
              }
              #emailsend .midle
              {
              height: 30px;
              margin: 0 auto;
              width: 500px;
              margin-bottom: 2px !important;
              }
              #emailsend .midle input[type="text"]
              {
              float:left;
              margin-left: 20px;
              width: 289px;
              border: 0 none;
              height: 23px;
              background-image: url("/images/sh-bg.png");
              background-repeat: no-repeat;
              padding-left: 15px;
              font-size:11px;
              color:#989898;
              }
              #emailsend .midle input[type="button"]
              {
              float:left;
              background-image: url("/images/sendmail.png");
              background-repeat: no-repeat;
              height: 22px !important;
              padding-right: 10px;
              position: relative;
              width: 63px !important;
              border:0px !important;
              margin-left:10px !important;
              }
              #ordercnfrmfblike
              {
              margin-top:10px !important;
              clear:left;
              float:left;
              width:445px;
              border:1px solid #dce2dc;
              -webkit-border-radius: 2px;
              -moz-border-radius: 2px;
              border-radius: 4px;
              }
              #fblikediv
              {
              clear:left;
              float:left;
              width:443px !important;
              height:30px !important;
              padding: 8px 8px 0 9px;
              background-color:#f3f3f3;

              }
              .confirmproductiName #fblink
              {
              background-image: url("/images/fbicon.png");
              background-repeat: no-repeat;
              float:left;
              height: 22px !important;
              position: relative;
              width: 90px !important;
              margin-top:2px !important;
              }
              .confirmproductimage
              {
              height: 70px !important;
              width: 115px !important;
              }
              #showprod
              {
              margin-left:20px;
              }
              #showprod td
              {
              padding:0px !important;
              margin:0px !important;
              }
              #btnGetTime
              {
              display:none;
              }
              #lftsecond input[type="text"]
              {
              display:none;
              }
              #lftfirst input[type="text"]
              {
              display:none;
              }
              #totalproducts
              {
              }
              #leftWrap
              {
              display: none;
              width: 0px !important;
              height: 0px !important;
              }
              #rightWrap
              {
              float:left !important;
              width: 100% !important;
              }
              #breadcrumb
              {
              display:none !important;
              }
              #lftfirst .lftfrstspan
              {
              font-size:13px !important;
              font-family:arial;
              font-weight:bold;
              }
              .tweetshare .twetdiv span
              {
              font-size:14px;
              font-family:arial;
              color:#262626;
              }
              .emaildiv span
              {
              font-size:15px !important;
              color:#303030 !important;
              font-family:arial;
              }
              .twetdiv .twetspan
              {
              float:left;
              width:190px;
              font-size:14px !important;
              font-family:arial !important;
              color:#262626 !important;
              margin-right:2px !important;
              }
              .twetdiv .twetbuttonspan
              {
              float:left;
              width:auto;margin-top: -4px !important;
              }
              ._4s7c
              {
              border: 1px solid #e5e5e5 !important;
              }
              .uiBoxLightblue
              {
              background-color:#dbdbdb !important;
              }
            </style>
        <div id="cnfrmthaks">
          <h1>Thank You</h1>
          <span>For Shopping at </span>
          <a href="http://www.heartlandvetsupply.com" target="_blank">http://www.heartlandvetsupply.com</a>
        </div>
        <div id="cnfrmmiddle">
          <div id="receivefbmiddle">
            <div id="receiveleft">
              <div id="lftfirst">
                <span>We have received your order</span>
                <br />
                <span class="lftfrstspan">
                      Order No : <xsl:value-of select="$OrderNumber" /><input type="text" id="ordnumid" value="{$OrderNumber}" /><input type="text" id="messages" value="{$mesg}" /></span>
                <br />
                <span class="lftfrstspan">
                      Customer Id : <xsl:value-of select="$CustomerID" /><input type="text" id="custmid" value="{$CustomerID}" /><input type="text" id="skinssid" value="{$skinsid}" /></span>
              </div>
              <div id="lftsecond">
                <h2>An email has been sent to you at </h2>
                <span class="email">
                  <xsl:value-of select="$Email" />
                </span>
                <input type="text" id="emailvelue" value="{$Email}" />
              </div>
              <div id="lftthird">
                <span>
                      Print your order: <a target="_blank" href="{$ReceiptURL}">Click Here</a></span>
              </div>
              <div id="cnfrmshare">
                <a id="shareid"></a>
                    Share what you bought with your Friends and Family

                  </div>
              <div id="fbshareidv">
                <a id="sharefb"></a>
              </div>
              <div id="showingproduct">
                <div id="showprod">
                  <table>
                    <xsl:for-each select="/root/OrderItems/Item">
                      <tr>
                        <xsl:call-template name="orderconfrimtemplate"></xsl:call-template>
                      </tr>
                    </xsl:for-each>
                  </table>
                </div>
              </div>
              <div class="tweetbtn">
                <a></a>
              </div>
              <div class="tweetshare">
                <div class="twetdiv">
                  <div class="twetspan">Just Ordered @heartlandvet.</div>
                  <div class="twetbuttonspan">
                    <a href="https://twitter.com/heartlandvet" class="twitter-share-button" data-url=" " data-text="just ordered my @heartlandvet.HEARTLAND VETERINARY SUPPLY AND PHARMACY, Licensed U.S. Pharmacy." data-size="large">Tweet</a>
                    <script>!function(d,s,id){var js,fjs=d.getElementsByTagName(s)[0],p=/^http:/.test(d.location)?'http':'https';if(!d.getElementById(id)){js=d.createElement(s);js.id=id;js.src=p+'://platform.twitter.com/widgets.js';fjs.parentNode.insertBefore(js,fjs);}}(document, 'script', 'twitter-wjs');</script>
                    <!--<a href="https://twitter.com/heartlandvet" class="twitter-share-button" data-show-count="yes"  data-text="just ordered my @heartland. so stocked." data-lang="en" >Tweet</a>
                          <script>!function (d, s, id) { var js, fjs = d.getElementsByTagName(s)[0]; if (!d.getElementById(id)) { js = d.createElement(s); js.id = id; js.src = "//platform.twitter.com/widgets.js"; fjs.parentNode.insertBefore(js, fjs); } }(document, "script", "twitter-wjs");</script>-->
                  </div>
                </div>
              </div>
              <div class="emaildiv">
                <a></a>
                <span>Email - share your recent purchases through email with your friends</span>
              </div>
              <div id="emailsend">
                <div class="midle">
                  <input type="text" id="emaitxtbox" />
                  <input type="button" id="senamail" onclick="sendmailck()" />
                </div>
              </div>
            </div>
            <div id="receiveright">
              <div id="ordercnfrmfblike">
                <div>
                  <div id="fblikediv">
                    <div class="fb-like" data-href="https://www.facebook.com/HeartlandVet" data-layout="standard" data-action="like" data-show-faces="true" data-share="true" data-width="445"></div>
                  </div>
                  <div class="fb-like-box" data-href="https://www.facebook.com/HeartlandVet" data-width="445" data-height="530" data-colorscheme="light" data-show-faces="false" data-header="true" data-stream="true" data-show-border="true"></div>
                  <div id="fb-root"></div>
                  <script><![CDATA[ (function (d, s, id) {
                            var js, fjs = d.getElementsByTagName(s)[0];
                            if (d.getElementById(id)) return;
                            js = d.createElement(s); js.id = id;
                            js.src = "//connect.facebook.net/en_US/all.js#xfbml=1";
                            fjs.parentNode.insertBefore(js, fjs);
                            }(document, 'script', 'facebook-jssdk'));
]]></script>
                  <!--<script>
                             <![CDATA[
                            (function (d, s, id) {
                            var js, fjs = d.getElementsByTagName(s)[0];
                            if (d.getElementById(id)) return;
                            js = d.createElement(s); js.id = id;
                            js.src = "//connect.facebook.net/en_US/all.js#xfbml=1&appId=328663033925706";
                            fjs.parentNode.insertBefore(js, fjs);
                            } (document, 'script', 'facebook-jssdk'));
                            
                             ]]>
                          </script>-->
                </div>
              </div>
            </div>
          </div>
          <div id="confrmftr"></div>
        </div>
      </div>
    </div>
    <br />
    <script type="text/javascript">
          var id = '4622614';
          var rev = '<xsl:value-of select="/root/Orders/Order/OrderTotal" />';
          var order = '<xsl:value-of select="/root/Orders/Order/OrderNumber" />';
        </script>
    <script type="text/javascript" src="http://imgsrv.nextag.com/imagefiles/includes/roitrack.js"></script>
  </xsl:template>
  <xsl:template name="orderconfrimtemplate">
    <xsl:param name="prid" select="ProductID" />
    <xsl:param name="prName" select="Name" />
    <xsl:param name="sname" select="sename" />
    <xsl:param name="quantity" select="Quantity" />
    <xsl:param name="AltText">
      <xsl:choose>
        <xsl:when test="/root/OrderItems/Item/SEAltText=''">
          <xsl:value-of select="$prName" />
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="/root/OrderItems/Item/SEAltText" />
        </xsl:otherwise>
      </xsl:choose>
    </xsl:param>
    <xsl:variable name="pageurlfb">
      <xsl:value-of select="concat('http://www.heartlandvetsupply.com/p-',$prid,'-',$sname,'.aspx')"></xsl:value-of>
    </xsl:variable>
    <td>
      <div class="confirmproductimage">
        <xsl:value-of select="aspdnsf:LookupProductImage($prid, ImageFilenameOverride, SKU, 'Icon', 0)" disable-output-escaping="yes" />
      </div>
    </td>
    <td>
      <div class="confirmproductiName">
        <xsl:value-of select="$prName" />
        <br />
        <div class="fb-like" data-show-faces="false" data-href="{$pageurlfb}" data-action="like" data-send="true" data-share="false" data-layout="button" data-width="90"></div>
      </div>
    </td>
    <td>
      <div class="confirmproductiquantity">
            x<xsl:value-of select="$quantity" /></div>
    </td>
  </xsl:template>
  <xsl:template name="Productnametemplate">
    <xsl:param name="prid" select="ProductID" />
    <xsl:param name="pName" select="Name" />
    <xsl:param name="seame" select="SeName" />
    <xsl:param name="quantity" select="Quantity" />
    <xsl:param name="AltText">
      <xsl:choose>
        <xsl:when test="/root/OrderItems/Item/SEAltText=''">
          <xsl:value-of select="$pName" />
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="/root/OrderItems/Item/SEAltText" />
        </xsl:otherwise>
      </xsl:choose>
    </xsl:param>
    <xsl:variable name="pageurlfb">
      <xsl:value-of select="concat('http://www.heartlandvetsupply.com/p-',$prid,'-',$AltText,'.aspx')"></xsl:value-of>
    </xsl:variable>
    <xsl:value-of select="$AltText" />
    <!--<td align="center" valign="top">-->
    <!--</td>-->
  </xsl:template>
  <!--<div class="page-row orderconfirmation-page">
					<xsl:choose>
						<xsl:when test="$PMCleaned='CREDITCARD'">
							<div class="orderconfirmation-received">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.2',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-thanks">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.3',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
						</xsl:when>
						<xsl:when test="$PMCleaned='MICROPAY'">
							<div class="orderconfirmation-received">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.4',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-micropay-balance">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.9',$LocaleSetting)" disable-output-escaping="yes"/>
								<xsl:value-of select="aspdnsf:MicroPayBalance()"/>
							</div>
							<div class="orderconfirmation-thanks">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.3',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
						</xsl:when>
						<xsl:when test="$PMCleaned='PURCHASEORDER'">
							<div class="orderconfirmation-received">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.5',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-order-instructions">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.10',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
						</xsl:when>
						<xsl:when test="$PMCleaned='PAYPALEXPRESS'">
							<div class="orderconfirmation-received">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.6',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-thanks">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.3',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
						</xsl:when>
						<xsl:when test="$PMCleaned='REQUESTQUOTE'">
							<div class="orderconfirmation-received">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.7',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-order-instructions">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.11',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
						</xsl:when>
						<xsl:when test="$PMCleaned='CHECKBYMAIL'">
							<div class="orderconfirmation-received">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.8',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-thanks">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.3',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-order-instructions">
								<xsl:value-of select="aspdnsf:Topic('CHECKINSTRUCTIONS')" disable-output-escaping="yes"/>
							</div>
						</xsl:when>
						<xsl:when test="$PMCleaned='COD'">
							<div class="orderconfirmation-received">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.23',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-thanks">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.3',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-order-instructions">
								<xsl:value-of select="aspdnsf:Topic('CODINSTRUCTIONS')" disable-output-escaping="yes"/>
							</div>
						</xsl:when>
					</xsl:choose>

					<div class="orderconfirmation-print">
						<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.12',$LocaleSetting)" disable-output-escaping="yes"/>
					</div>

					<div class="orderconfirmation-ordernumber">
						<span>
							<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.13',$LocaleSetting)" disable-output-escaping="yes"/>
						</span>
						<xsl:value-of select="$OrderNumber" />
					</div>

					<div class="orderconfirmation-customerid">
						<span>
							<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.14',$LocaleSetting)" disable-output-escaping="yes"/>
						</span>
						<xsl:value-of select="$CustomerID" />
					</div>

					<xsl:choose>
						<xsl:when test="$PMCleaned='CREDITCARD' and /root/Orders/Order/Email!=''">
							<div class="orderconfirmation-email">
								<span>
									<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.15',$LocaleSetting)" disable-output-escaping="yes"/>
								</span>
								<xsl:value-of select="/root/Orders/Order/Email"/>
							</div>
						</xsl:when>
					</xsl:choose>
					<xsl:if test="aspdnsf:AppConfigBool('ForceSignoutOnOrderCompletion') = 'false' and /root/System/CustomerIsRegistered='true'">
						<div class="orderconfirmation-receipt">
							<span>
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.16',$LocaleSetting)" disable-output-escaping="yes"/>
							</span>
							<a class="orderconfirmation-receiptlink" target="_blank" href="{$ReceiptURL}">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.17',$LocaleSetting)" disable-output-escaping="yes"/>
							</a>
						</div>
					</xsl:if>
					<xsl:if test="count(/root/Downloads/Download) &gt; 0">
						<xsl:if test="count(/root/Downloads/Download[DownloadStatus = 0]) &gt; 0">
							<div class="orderconfirmation-pendingdownloads">
								<xsl:value-of select="aspdnsf:StrFormatStringresource('orderconfirmation.aspx.25',$DownloadsUrl,'')" disable-output-escaping="yes"/>
							</div>
						</xsl:if>
						<xsl:if test="count(/root/Downloads/Download[DownloadStatus = 1]) &gt; 0">
							<div class="orderconfirmation-availabledownloads">
								<xsl:value-of select="aspdnsf:StringResource('orderconfirmation.aspx.26',$LocaleSetting)" disable-output-escaping="yes"/>
							</div>
							<div class="orderconfirmation-downloadlink">
								<xsl:value-of select="aspdnsf:StrFormatStringresource('orderconfirmation.aspx.24',$DownloadsUrl,'')" disable-output-escaping="yes"/>
							</div>
						</xsl:if>
					</xsl:if>
				</div>-->
</xsl:stylesheet>