<%@ Control Language="c#" AutoEventWireup="false" Inherits="AspDotNetStorefront.TemplateBase" TargetSchema="http://schemas.microsoft.com/intellisense/ie5" %>
<%@ Register TagPrefix="ComponentArt" Namespace="ComponentArt.Web.UI" Assembly="ComponentArt.Web.UI" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head>
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
<%--JWL    <meta name="description" content="(!METADESCRIPTION!)" />
    <meta name="keywords" content="(!METAKEYWORDS!)" />
    <meta name="google-site-verification" content="9JsNFD9LOJrhs8et4RzibYcS2haTQ2C1hhid2YAtW0Q" />
    <meta name="author" content="" />
    <link rel="shortcut icon" href="skins/Skin_(!SKINID!)/ico/logo-icon.gif" />--%>

    <title>(!METATITLE!)</title>

    <!-- MiniCart CSS Reference -->
    <link href="skins/skin_(!SKINID!)/css/minicart-style.css" rel="stylesheet" type="text/css" media="all"/>
    <!-- End MiniCart CSS Reference -->

    <!-- MiniCart Javascript Reference -->
    <script type="text/javascript" src="skins/skin_(!SKINID!)/js/jquery-1.4.2.js"></script>
    <script type="text/javascript" language="javascript" src="skins/Skin_(!SKINID!)/js/newminicart.js"></script>
    <!-- End MiniCart Javascript Reference -->
    
    <!-- Bootstrap core CSS -->
    <link href="skins/Skin_(!SKINID!)/css/bootstrap.min.css" rel="stylesheet" />
    
    <!-- Custom styles for this template -->
    <link href="skins/Skin_(!SKINID!)/css/style.css" rel="stylesheet" />

    <!--[if lt IE 9]><script src="js/ie8-responsive-file-warning.js"></script><![endif]-->

    <!-- HTML5 Shim and Respond.js IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/libs/html5shiv/3.7.0/html5shiv.js"></script>
      <script src="https://oss.maxcdn.com/libs/respond.js/1.3.0/respond.min.js"></script>
    <![endif]-->

    <!-- Glyphicons and Glyphicon Halflings sets available at http://glyphicons.com/ -->

        <!-- Vibe Commerce -->
    <!-- <script src="jscripts/jquery-1.4.2.min.js" type="text/javascript"></script> -->
    <script src="jscripts/jquery-dynamic-form.js" type="text/javascript"></script>
    <script src="jscripts/fancyboxControl/fancybox/jquery.mousewheel-3.0.4.pack.js" type="text/javascript"></script>
    <script src="jscripts/fancyboxControl/fancybox/jquery.fancybox-1.3.4.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="jscripts/fancyboxControl/fancybox/jquery.fancybox-1.3.4.css" media="screen" />
    <script type="text/javascript">
        $(document).ready(function () {
            /*
            *   Examples - images
            */

            $("a#example1").fancybox();

            $(".example2").fancybox({
                'overlayShow': false,
                'transitionIn': 'elastic',
                'transitionOut': 'elastic'
            });

            $("a#example3").fancybox({
                'transitionIn': 'none',
                'transitionOut': 'none'
            });

            $("a#example4").fancybox({
                'opacity': true,
                'overlayShow': false,
                'transitionIn': 'elastic',
                'transitionOut': 'none'
            });

            $("a#example5").fancybox();

            $("a#example6").fancybox({
                'titlePosition': 'outside',
                'overlayColor': '#000',
                'overlayOpacity': 0.9
            });

            $("a#example7").fancybox({
                'titlePosition': 'inside'
            });

            $("a#example8").fancybox({
                'titlePosition': 'over'
            });

            $("a[rel=example_group]").fancybox({
                'transitionIn': 'none',
                'transitionOut': 'none',
                'titlePosition': 'over',
                'titleFormat': function (title, currentArray, currentIndex, currentOpts) {
                    return '<span id="fancybox-title-over">Image ' + (currentIndex + 1) + ' / ' + currentArray.length + (title.length ? ' &nbsp; ' + title : '') + '</span>';
                }
            });

            /*
            *   Examples - various
            */

            $("#various1").fancybox({
                'titlePosition': 'inside',
                'transitionIn': 'none',
                'transitionOut': 'none'
            });

            $("#various2").fancybox();

            $("#various3").fancybox({
                'width': '100%',
                'height': '100%',
                'autoScale': false,
                'transitionIn': 'none',
                'transitionOut': 'none',
                'type': 'iframe'
            });

            $("#various4").fancybox({
                'padding': 0,
                'autoScale': false,
                'transitionIn': 'none',
                'transitionOut': 'none'
            });
        });

        function ReceiptOverlay(receiptnum) {
            var receiptnum = receiptnum;
            //ShowCartPrompt();
            ReceiptHtml = $('#ReceiptOverlay_' + receiptnum).html();
            if (ReceiptHtml == '&nbsp;') {
                var ajaxurl = "receipthistory.aspx";
                var para = '&ordernumber=' + receiptnum;
                $.ajax({
                    url: ajaxurl, type: 'POST', dataType: 'html', timeout: 20000, data: para, error: function () { },
                    success: function (html) {
                        $('#ReceiptOverlay_' + receiptnum).html(html);
                        $('#ViewReceipt_' + receiptnum).html('Close Receipt');
                    }
                });
            }
            else {
                $('#ReceiptOverlay_' + receiptnum).html('&#160;');
                $('#ViewReceipt_' + receiptnum).html('View/Reorder');
            }
        }
        function PrintReceipt(url) {
            url = url;
            window.open(url);
        }
        function AddToCartReceipt(pid, vid, qty, thisbutton) {
            var pid = pid;
            var vid = vid;
            var qty = qty;
            $thisbutton = $(thisbutton);
            //$sister = "<br/><span class='cartItemAdded'>Added to Cart</span>";
            $sister = '<center><font color="red">Added to Cart.<br><a href="shoppingcart.aspx" style="color:red">Click here to view in cart.</font></center>';
            var ajaxurl = "ajaxAddToCartR.aspx";
            var para = '&ProductID=' + pid + '&VariantID=' + vid + '&Quantity=' + qty;
            $.ajax({
                url: ajaxurl, type: 'POST', dataType: 'html', timeout: 20000, data: para, error: function () { },
                success: function (html) {
                    $thisbutton.after($sister);
                }
            });
        }
        function AddToFavReceipt(pid, vid, qty, thisbutton) {
            var pid = pid;
            var vid = vid;
            var qty = qty;
            $thisbutton = $(thisbutton);
            $sister = "<br/><span class='cartItemAdded'>Added to Favs</span>";
            var ajaxurl = "ajaxAddToFavoritesR.aspx";
            var para = '&ProductID=' + pid + '&VariantID=' + vid + '&Quantity=' + qty;
            $.ajax({
                url: ajaxurl, type: 'POST', dataType: 'html', timeout: 20000, data: para, error: function () { },
                success: function (html) {
                    $thisbutton.after($sister);
                }
            });
        }
	</script><!-- FancyBox jscript -->

    <script type="text/javascript" src="skins/Skin_(!SKINID!)/js/tsearch.js"></script>

    <!-- Google Tracking Code -->
    <script type="text/javascript">

        var _gaq = _gaq || [];
        _gaq.push(['_setAccount', 'UA-1114271-1']);
        _gaq.push(['_trackPageview']);

        (function () {
            var ga = document.createElement('script'); ga.type = 'text/javascript'; ga.async = true;
            ga.src = ('https:' == document.location.protocol ? 'https://ssl' : 'http://www') + '.google-analytics.com/ga.js';
            var s = document.getElementsByTagName('script')[0]; s.parentNode.insertBefore(ga, s);
        })();

    </script>

</head>
<body>

(!XmlPackage Name="skin.adminalert.xml.config"!)
(!PAGEINFO!)

<!-- Google Tag Manager 8/25/2015 -->
<noscript><iframe src="//www.googletagmanager.com/ns.html?id=GTM-MZGTG3"
height="0" width="0" style="display:none;visibility:hidden"></iframe></noscript>
<script>(function(w,d,s,l,i){w[l]=w[l]||[];w[l].push({'gtm.start':
new Date().getTime(),event:'gtm.js'});var f=d.getElementsByTagName(s)[0],
j=d.createElement(s),dl=l!='dataLayer'?'&l='+l:'';j.async=true;j.src=
'//www.googletagmanager.com/gtm.js?id='+i+dl;f.parentNode.insertBefore(j,f);
})(window,document,'script','dataLayer','GTM-MZGTG3');</script>
<!-- End Google Tag Manager -->


<!-- Facebook Root (not diplayed)
=============================================================== -->
<div id="fb-root"></div>
<script>(function (d, s, id) {
    var js, fjs = d.getElementsByTagName(s)[0];
    if (d.getElementById(id)) return;
    js = d.createElement(s); js.id = id;
    js.src = "//connect.facebook.net/en_US/all.js#xfbml=1";
    fjs.parentNode.insertBefore(js, fjs);
}(document, 'script', 'facebook-jssdk'));
</script>


<!-- @c-template.ascx
=============================================================== -->
<div id="header-wrap">
    <div class="container">
        <div class="col-md-4 col-sm-6 col-xs-12">
            <a href="/" title="Heartland Veterinary Supply & Pharmacy"><img src="skins/skin_(!SKINID!)/img/HVS_logo.jpg" alt="Heartland Veterinary Suppply & Pharmacy" /></a>
        </div>
        <div id="logo-2" class="col-md-3">
            <a href="/" title="Heartland Veterinary Supply & Pharmacy"><img src="skins/skin_(!SKINID!)/img/Rx_hours.jpg" alt="Contact Us" /></a>
        </div>
        <div class="col-md-3 col-sm-4 col-xs-12" style="padding-top: 10px;">
            <!-- MiniCart XML Package -->
            (!XmlPackage name="minicartdriver.xml.config"!)
            <!-- End Minicart XML Package -->
        </div>
        <div class="col-md-2 col-sm-2 col-xs-12" style="padding-top: 10px;">
            <a name="trustlink" href="http://secure.trust-guard.com/security/8989" rel="nofollow" target="_blank" onclick="var nonwin=navigator.appName!='Microsoft Internet Explorer'?'yes':'no'; window.open(this.href.replace(/https?/, 'https'),'welcome','location='+nonwin+',scrollbars=yes,width=517,height='+screen.availHeight+',menubar=no,toolbar=no'); return false;" oncontextmenu="var d = new Date(); alert('Copying Prohibited by Law - This image and all included logos are copyrighted by trust-guard \251 '+d.getFullYear()+'.'); return false;">
            <img class="center-block" name="trustseal" alt="Security Seals" style="border: 0;" src="//dw26xg4lubooo.cloudfront.net/seals/logo/8989-lg.gif" /></a>
        </div>
    </div>
    <div class="container">
        <div class="col-xs-12">
            <form class="navbar-form navbar-left" role="search" action="searchadv.aspx" method="get" name="topsearchform">
                <div class="form-group">
                    <input type="text" class="form-control" placeholder="keyword or product#" autocomplete="on" name="SearchTerm" onkeyup="tSearch(this);" />
                </div>
                <button type="submit" class="btn btn-default">Submit</button>
            </form>
        </div>
        <div class="col-xs-12" style="text-align: right;">
  			&nbsp;
		</div>
    </div>
</div>


<!-- Navigation Bar 
=============================================================== -->
<div id="navWrap">
    <nav class="navbar navbar-default navbar-static-top container" role="navigation">
        <!-- Brand and toggle get grouped for better mobile display -->
        <div class="navbar-header">
            <button type="button" class="navbar-toggle" data-toggle="collapse" data-target="#bs-example-navbar-collapse-1">
                <span class="sr-only">Toggle navigation</span>
                <span class="icon-bar"></span>
                <span class="icon-bar"></span>
                <span class="icon-bar"></span>
            </button>
        </div>
        <!-- Collect the nav links, forms, and other content for toggling -->
        <div class="collapse navbar-collapse center" id="bs-example-navbar-collapse-1">
            <ul class="nav navbar-nav">
                <li class="dropdown">
                    <a href="#" class="dropdown-toggle" data-toggle="dropdown" style="color: #8b0000;">Pharmacy <b class="caret"></b></a>
                    <ul class="dropdown-menu">
                        <li><a href="c-9-pharmacy-quick-find-a-z.aspx">Quick Find A-Z</a></li>
                        <li class="divider"></li>
                        <li><a href="c-12-horse-pharmacy-a-z.aspx">Horse Pharmacy A-Z</a></li>
                        <li class="divider"></li>
                        <li><a href="c-43-dog-pharmacy-a-z.aspx">Dog Pharmacy A-Z</a></li>
                        <li class="divider"></li>
                        <li><a href="c-71-cat-pharmacy-a-z.aspx">Cat Pharmacy A-Z</a></li>
                    </ul>
                </li>
                <li class="dropdown">
                    <a href="#" class="dropdown-toggle" data-toggle="dropdown" style="color: #8b0000;">Horses <b class="caret"></b></a>
                    <ul class="dropdown-menu">
                        <li><a href="c-11-horses.aspx">All Horse Products</a></li>
                        <li class="divider"></li>
                        <li><a href="c-31-joint-pain-meds-rx.aspx">Joint & Pain Meds</a></li>
                        <li class="divider"></li>
                        <li><a href="c-101-joint-supplements.aspx">Joint Supplements</a></li>
                        <li class="divider"></li>
                        <li><a href="c-39-vaccines.aspx">Vaccines</a></li>
                        <li class="divider"></li>
                        <li><a href="c-38-ulcer-treatment-prevention.aspx">Ulcer Treatment & Prevention</a></li>
                        <li class="divider"></li>
                        <li><a href="c-13-antibiotics.aspx">Antibiotics</a></li>
                        <li class="divider"></li>
                        <li><a href="c-14-anti-fungal-anti-itch.aspx">Anti-Fungal / Itch</a></li>
                        <li class="divider"></li>
                        <li><a href="c-23-epm-meds.aspx">EPM Meds</a></li>
                        <li class="divider"></li>
                        <li><a href="c-41-antiseptics-wound-treatment.aspx">Antiseptics & Wound Care</a></li>
                        <li class="divider"></li>
                        <li><a href="c-32-needles-syringes.aspx">Needles & Syringes</a></li>
                    </ul>
                </li>
                <li class="dropdown">
                    <a href="#" class="dropdown-toggle" data-toggle="dropdown" style="color: #8b0000;">Dogs <b class="caret"></b></a>
                    <ul class="dropdown-menu">
                        <li><a href="c-42-dogs.aspx">All Dog Products</a></li>
                        <li class="divider"></li>
                        <li><a href="c-54-flea-tick-heartworm.aspx">Flea, Tick, & Heartworm</a></li>
                        <li class="divider"></li>
                        <li><a href="c-57-heart-meds.aspx">Heart Meds</a></li>
                        <li class="divider"></li>
                        <li><a href="c-59-hip-joint-pain-meds-rx.aspx">Hip, Joint, & Pain Meds</a></li>
                        <li class="divider"></li>
                        <li><a href="c-106-hip-joint-supplements.aspx">Hip & Joint Supplements</a></li>
                        <li class="divider"></li>
                        <li><a href="c-61-antibiotics-non-rx.aspx">Non-Rx Antibiotics</a></li>
                        <li class="divider"></li>
                        <li><a href="c-46-antibiotics-rx.aspx">Antibiotics</a></li>
                        <li class="divider"></li>
                        <li><a href="c-45-allergic-atopic-dermatitis.aspx">Allergic (Atopic) Dermatitis</a></li>
                        <li class="divider"></li>
                        <li><a href="c-48-bladder-urinary-tract-kidney.aspx">Bladder, Urinary Tract, & Kidney</a></li>
                        <li class="divider"></li>
                        <li><a href="c-52-ear-care.aspx">Ear Care</a></li>
                        <li class="divider"></li>
                        <li><a href="c-53-eye-care.aspx">Eye Care</a></li>
                        <li class="divider"></li>
                        <li><a href="c-50-dental-health-chews.aspx">Dental Health & Chews</a></li>
                    </ul>
                </li>
                <li class="dropdown">
                    <a href="s-3-cat.aspx" class="dropdown-toggle" data-toggle="dropdown" style="color: #8b0000;">Cats <b class="caret"></b></a>
                    <ul class="dropdown-menu">
                        <li><a href="c-70-cats.aspx">All Cat Products</a></li>
                        <li class="divider"></li>
                        <li><a href="c-82-flea-tick-heartworm.aspx">Flea, Tick, & Heartworm</a></li>
                        <li class="divider"></li>
                        <li><a href="c-117-joint-pain-meds-rx.aspx">Joint & Pain Meds</a></li>
                        <li class="divider"></li>
                        <li><a href="c-107-joint-supplements.aspx">Joint Supplements</a></li>
                        <li class="divider"></li>
                        <li><a href="c-74-antibiotics-non-rx.aspx">Non-Rx Antibiotics</a></li>
                        <li class="divider"></li>
                        <li><a href="c-73-antibiotics-rx.aspx">Antibiotics</a></li>
                        <li class="divider"></li>
                        <li><a href="c-72-allergic-atopic-dermatitis.aspx">Allergic (Atopic) Dermatitis</a></li>
                        <li class="divider"></li>
                        <li><a href="c-76-bladder-urinary-tract-kidney.aspx">Bladder, Urinary Tract, & Kidney</a></li>
                        <li class="divider"></li>
                        <li><a href="c-80-ear-care.aspx">Ear Care</a></li>
                        <li class="divider"></li>
                        <li><a href="c-81-eye-care.aspx">Eye Care</a></li>
                        <li class="divider"></li>
                        <li><a href="c-78-dental-health-chews.aspx">Dental Health & Chews</a></li>
                        <li class="divider"></li>
                        <li><a href="c-86-heart-meds.aspx">Heart Meds</a></li>
                    </ul>
                </li>
                <li class="dropdown">
                    <a href="#" class="dropdown-toggle" data-toggle="dropdown" style="color: #8b0000;">Fish <b class="caret"></b></a>
                    <ul class="dropdown-menu">
                        <li><a href="c-98-fish.aspx">Non-Rx Antibiotics</a></li>
                    </ul>
                </li>
                <li class="dropdown">
                    <a href="#" class="dropdown-toggle" data-toggle="dropdown" style="color: #8b0000;">All Products <b class="caret"></b></a>
                    <ul class="dropdown-menu">
                        <li><a href="c-10-all-products-a-z.aspx">All Products A-Z</a></li>
                        <li class="divider"></li>
                        <li><a href="t-bargainbarn.aspx">Bargain Barn</a></li>
                    </ul>
                </li>
            </ul>
            <ul class="nav navbar-nav navbar-right">
                <li class="dropdown">
                    <a href="#" class="dropdown-toggle" data-toggle="dropdown">Customer Service  <b class="caret"></b></a>
                    <ul class="dropdown-menu">
                        <li><a rel="nofollow" href="account.aspx"><span class="glyphicon glyphicon-plane"></span> Track My Order</a></li>
                        <li class="divider"></li>
                        <li><a rel="nofollow" href="mailto:info@heartlandvetsupply.com"><span class="glyphicon glyphicon-envelope"></span> E-mail</a></li>
                        <li class="divider"></li>
                        <li><p><span class="glyphicon glyphicon-earphone"></span> 800.934.9398</p></li>
                        <li class="divider"></li>
                        <li><p><span class="glyphicon glyphicon-print"></span> 888.424.0484</p></li>
                        <li class="divider"></li>
                        <li><a rel="nofollow" href="t-contact.aspx"><span class="glyphicon glyphicon-question-sign"></span> Contact us Page</a></li>
                    </ul>
                </li>
            </ul>
        </div><!-- /navbar-collapse -->
    </nav>
</div>


<!-- Back-End Generated Content
=============================================================== -->
<div id="content" class="container">
    <div id="breadcrumb">Now In: (!SECTION_TITLE!)</div>
    <div class="col-xs-12 col-sm-4">
        <div class="navHeader">Browse (!StringResource Name="AppConfig.ManufacturerPromptPlural"!)</div>
        <div class="leftNav" id="brands">(!MANUFACTURER_SELECT_LIST!)</div>
        <div class="navHeader">Browse (!StringResource Name="AppConfig.SectionPromptPlural"!)</div>
        <div class="leftNav" id="categories">(!XmlPackage Name="rev.categories"!)</div>
    </div><!-- Left-Hand Navigation -->
    <div class="col-xs-12 col-sm-8"><asp:PlaceHolder ID="PageContent" runat="server"></asp:PlaceHolder></div><!-- Main Page Content -->
</div>

<br />

<!-- Marketing messages and featurettes
=============================================================== -->
<!-- Wrap the rest of the page in another container to center all the content. -->
<div class="container marketing">

    <!-- Three columns of text below the backend content -->
    <div class="row">
        <div class="col-xs-12 col-sm-4" style="text-align: center;">
            <a rel="nofollow" href="t-pricematch.aspx"><img src="skins/Skin_(!SKINID!)/img/LowPrice.gif" style="width: 140px; height: 140px;" class="img-thumbnail" alt="Low Price Guarantee" /></a>
            <p class="h3">Low Price Guarantee</p>
            <p>If the item has this emblem, we will gladly match any competitors’ current advertised price.</p>
            <p>Competitor must be based in the United States, sorry we cannot honor foreign country prices.</p>
        </div><!-- column -->
        <div class="col-xs-12 col-sm-4" style="text-align: center;">
            <a rel="nofollow" href="t-shipping.aspx"><img src="skins/Skin_(!SKINID!)/img/FreeShip.gif" style="width: 140px; height: 140px;" class="img-thumbnail" alt="Free Shipping" /></a>
            <p class="h3">Fast & Free Shipping</p>
            <p>Orders received before 1:00pm M-F (CST) will be processed that same business day.</p>
            <p>Free shipping on non-vaccine orders of $75 or more (before tax).</p>
        </div><!-- column -->
        <div class="col-xs-12 col-sm-4" style="text-align: center;">
            <a rel="nofollow" href="t-satisfaction.aspx"><img src="skins/Skin_(!SKINID!)/img/SatGuar.gif" style="width: 140px; height: 140px;" class="img-thumbnail" alt="Satisfaction Guarantee" /></a>
            <p class="h3">Satisfaction Guarantee</p>
            <p>Every purchase you make at HeartlandVetSupply.com is covered by our satisfaction guarantee.</p>
            <p> If you are not completely satisfied, please contact us within 30 days.</p>
        </div><!-- column -->
    </div><!-- row -->

    <!-- Vet-VIPPS featurette -->
    <div class="row featurette bg-white">
        <div class="col-xs-12 col-sm-7">
            <p class="h1">Heartland Veterinary Supply & Pharmacy is a Vet-VIPPS Accredited Pharmacy <a rel="nofollow" href="t-VetVIPPS.aspx" class="text-muted"> Veterinary-Verified Internet Practice Site</a></p>
            <p class="lead">Because buying prescription drugs from the Internet is easy, finding a safe source for those medicines is not.</p>
        </div>
        <div class="col-xs-12 col-sm-5" style="padding-top: 10px;">
            <a target="_blank" rel="nofollow" href="http://archive.nabp.net/vettvipps/vvverify.asp"><img src="skins/Skin_(!SKINID!)/img/VetVipps.gif" class="featurette-image" alt="Vet VIPPS Accredited" /></a>
        </div>
    </div> <!-- row -->

    <!-- About us featurette -->
    <div class="row featurette bg-white">
        <div class="col-xs-12">
            <p class="h3"><span class="text-muted">Located in Hastings, Nebraska,</span> Heartland Veterinary Supply & Pharmacy <span class="text-muted">started as a Veterinary Clinic in 1981, specializing in the health and wellness of the equine, canine and feline species.  We have a licensed Veterinarian and Pharmacist on site, as well as a helpful team with the knowledge and products you need to keep your horse, dog or cat healthy and happy.  The Heartland Staff is dedicated to fast, courteous service.
            <a rel="nofollow" href="t-about.aspx" style="color: #333333;">See what our customers are saying.</a></span></p>
        </div>
    </div> <!-- row -->

    <!-- Compendium featurette -->
    <div class="row featurette bg-white">
        <div class="col-xs-12 col-sm-2" style="padding-top: 10px;">
            <a target="_blank" rel="nofollow" href="http://hvsp.naccvp.com/?u=heartland&p=vet"><img src="skins/Skin_(!SKINID!)/img/Compendium.gif" class="featurette-image center-block" alt="Compendium of Veterinary Products" /></a>
        </div>
        <div class="col-xs-12 col-sm-10">
            <p class="h3">Use the online Compendium of Veterinary Products to view prescription products <span class="text-muted">Indications, Dosage, Precautions, Ingredients, and Side Effects</span></p>
        </div>
    </div> <!-- row -->

    <!-- Information -->
    <div class="row bg-white">
        <div class="col-xs-12 col-sm-4" style="padding-top: 10px;">
            <a rel="nofollow" href="t-shipping.aspx"><img class="center-block" src="skins/Skin_(!SKINID!)/img/FreeShipping.gif" alt="Shipping Policy" /></a>
        </div>
        <div class="col-xs-12 col-sm-4" style="padding-top: 10px;">
            <a rel="nofollow" href="t-returns.aspx"><img class="center-block" src="skins/Skin_(!SKINID!)/img/Returns.gif" alt="Return Policy" /></a>
        </div>
        <div class="col-xs-12 col-sm-4" style="padding-top: 10px;">
            <a rel="nofollow" href="t-catalog.aspx"><img class="center-block" src="skins/Skin_(!SKINID!)/img/RequestCatalog.gif" alt="Request Catalog" /></a>
        </div>
    </div><!-- row -->

    <!-- Social, Help, Topics -->
    <div class="row bg-white">
        <div class="col-xs-12 col-sm-4" style="padding-top: 10px;">
            <h5 class="footer-topic" style="text-align: center;">Connect</h5>
            <div class="fb-like" data-href="https://www.facebook.com/HeartlandVet" data-layout="standard" data-action="like" data-show-faces="true" data-share="true" data-width="255"></div>
            <div style="margin-top: 20px;">
                <a href="https://twitter.com/heartlandvet" class="twitter-follow-button" data-show-count="true" data-lang="en">Follow @twitterapi</a>
                <script>!function (d, s, id) { var js, fjs = d.getElementsByTagName(s)[0]; if (!d.getElementById(id)) { js = d.createElement(s); js.id = id; js.src = "//platform.twitter.com/widgets.js"; fjs.parentNode.insertBefore(js, fjs); } }(document, "script", "twitter-wjs");</script>
            </div>
            <div style="margin-top: 20px;">
                <a data-pin-do="buttonFollow" href="http://www.pinterest.com/heartlandvet/">Follow Us on Pinterest</a>
            </div>
            <div style="margin-top: 20px;">
                <div class="g-follow" data-annotation="bubble" data-height="24" data-href="//plus.google.com/107347533668771463756" data-rel="publisher"></div>
                <script type="text/javascript">
                    (function () {
                        var po = document.createElement('script'); po.type = 'text/javascript'; po.async = true;
                        po.src = 'https://apis.google.com/js/platform.js';
                        var s = document.getElementsByTagName('script')[0]; s.parentNode.insertBefore(po, s);
                    })();
                </script>
            </div>
            <div style="margin-top: 20px;">
                <style>
                    .ig-b- { display: inline-block; }
                    .ig-b- img { visibility: hidden; }
                    .ig-b-:hover { background-position: 0 -60px; } .ig-b-:active { background-position: 0 -120px; }
                    .ig-b-v-24 { width: 137px; height: 24px; background: url(//badges.instagram.com/static/images/ig-badge-view-sprite-24.png) no-repeat 0 0; }
                    @media only screen and (-webkit-min-device-pixel-ratio: 2), only screen and (min--moz-device-pixel-ratio: 2), only screen and (-o-min-device-pixel-ratio: 2 / 1), only screen and (min-device-pixel-ratio: 2), only screen and (min-resolution: 192dpi), only screen and (min-resolution: 2dppx) {
                    .ig-b-v-24 { background-image: url(//badges.instagram.com/static/images/ig-badge-view-sprite-24@2x.png); background-size: 160px 178px; } }
                </style>
                <a href="http://instagram.com/heartlandvet?ref=badge" class="ig-b- ig-b-v-24"><img src="//badges.instagram.com/static/images/ig-badge-view-24.png" alt="Instagram" /></a>
            </div>
            <div style="margin-top: 20px;">
                <a target="_blank" rel="nofollow" href="http://www.admail.net/form/43/"><img src="skins/Skin_(!SKINID!)/img/Newsletter.gif" alt="Newsletter" /></a>
            </div>
        </div><!-- social column -->
        <div class="col-xs-12 col-sm-4" style="text-align: center; padding-top: 10px;">
            <h5 class="footer-topic">Help</h5>
            <p><a rel="nofollow" href="t-contact.aspx">Contact Us</a></p>
            <p><a rel="nofollow" href="t-prescriptions.aspx">Prescriptions</a></p>
            <p><a rel="nofollow" href="account.aspx?">My Account</a></p>
            <p><a rel="nofollow" href="account.aspx?">Order Status/History</a></p>
            <p><a rel="nofollow" href="t-returns.aspx">Returns Policy</a></p>
            <p><a rel="nofollow" href="t-shipping.aspx">Shipping Policy</a></p>
            <p><a rel="nofollow" href="t-privacy.aspx">Privacy Policy</a></p>
            <p><a rel="nofollow" href="t-security.aspx">Security Policy</a></p>
            <p><a rel="nofollow" href="sitemap2.aspx">Site Map</a></p>
            <p><a target="_blank" rel="nofollow" href="descriptions/productspecs/hvpHowTo.pdf">How to Order Prescription Medications</a></p>
            <p><a target="_blank" rel="nofollow" href="descriptions/productspecs/hvsMailOrderForm.pdf">Printable Order Form</a></p>
        </div><!-- Help -->
        <div class="col-xs-12 col-sm-4" style="text-align: center; padding-top: 10px;">
            <h5 class="footer-topic">Topics</h5>
            <p><a href="s-365-blog.aspx">Blog</a></p>
            <p><a rel="nofollow" href="t-about.aspx">About Us</a></p>
            <p><a target="_blank" rel="nofollow" href="http://hvsp.naccvp.com/?u=heartland&p=vet">Veterinarian Compendium</a></p>
            <p><a rel="nofollow" href="p-4416-gift-card.aspx">Gift Cards</a></p>
            <p><a rel="nofollow" href="t-catalog.aspx">Catalog Request</a></p>
            <p><a rel="nofollow" href="t-faq.aspx">Frequently Asked Questions</a></p>
            <p><a rel="nofollow" href="t-copyright.aspx">Copyright Notice</a></p>
            <p><a rel="nofollow" href="t-termsandconditions.aspx">Terms and Conditions</a></p>
            <p><a rel="nofollow" href="t-linkingtohvs.aspx">Link to Us</a></p>
        </div><!-- Topics -->
    </div><!-- row -->

    <!-- Restrictions -->
    <div class="row bg-white">
        <div class="col-xs-12 col-sm-6" style="text-align: center; padding-top: 10px;">
            <h6 class="footer-topic">We are currently unable to ship prescriptions to the following states</h6>
            <p>Alabama</p>
            <p>Louisiana</p>
            <p>North Carolina</p>
            <p>Maryland</p>
        </div>
        <div class="col-xs-12 col-sm-6" style="text-align: center; padding-top: 10px;">
            <h6 class="footer-topic">The following states require a veterinarian's prescription to purchase syringes and/or syringe/needle combinations</h6>
            <p>Connecticut</p>
            <p>Delaware</p>
            <p>New Hampshire</p>
            <p>New Jersey</p>
            <p>New York</p>
            <p>Illinois</p>
        </div>
    </div><!-- row -->

<hr />

    <!-- Footer -->
    <div class="row">
        <div class="col-xs-12 col-sm-3" style="padding-top: 10px;"><!-- Employees -->
            <img src="skins/Skin_(!SKINID!)/img/Employees2014.gif" alt="employees" class="center-block"/>
        </div>
        <div class="col-xs-12 col-sm-2" style="padding-top: 10px;"><!-- Office -->
            <img src="skins/Skin_(!SKINID!)/img/hvsoffice.gif" alt="office" class="center-block"/>
        </div>
        <div class="col-xs-12 col-sm-2" style="padding-top: 10px;"><!-- McAfee logo -->
            <a target="_blank" rel="nofollow" href="https://www.mcafeesecure.com/RatingVerify?ref=www.heartlandvetsupply.com">
                <img class="center-block" width="120" height="90" border="0" src="//images.scanalert.com/meter/www.heartlandvetsupply.com/13.gif" alt="McAfee SECURE sites help keep you safe from identity theft, credit card fraud, spyware, spam, viruses and online scams" oncontextmenu="alert('Copying Prohibited by Law - McAfee Secure is a Trademark of McAfee, Inc.'); return false;" />
            </a>  
        </div>
        <div class="col-xs-6 col-sm-2" style="text-align:center; padding-top: 10px;"><!-- Paypal logo -->
            <script type="text/javascript" data-pp-pubid="451d283b99" data-pp-placementtype="120x90"> (function (d, t) { "use strict"; var s = d.getElementsByTagName(t)[0], n = d.createElement(t); n.src = "//paypal.adtag.where.com/merchant.js"; s.parentNode.insertBefore(n, s); }(document, "script"));</script>
        </div>
        <div class="col-xs-6 col-sm-3" style="padding-top: 10px;"><!-- bbb logo -->
            <a id="bbblink" class="ruvtbul" rel="nofollow" href="http://www.bbb.org/nebraska/business-reviews/pet-supplies-and-foods-retail/heartland-veterinary-supply-and-pharmacy-in-hastings-ne-300000969#bbbseal" 
                title="Heartland Veterinary Supply & Pharmacy, Pet Supplies & Foods  Retail, Hastings, NE" style="display: block;position: relative;overflow: hidden; width: 80px; height: 144px; margin: 0px; padding: 0px;">
                <img style="padding: 0px; border: none;" id="bbblinkimg" src="https://seal-nebraska.bbb.org/logo/ruvtbul/heartland-veterinary-supply-and-pharmacy-300000969.png" 
                    width="160" height="144" alt="Heartland Veterinary Supply & Pharmacy, Pet Supplies & Foods  Retail, Hastings, NE" />
            </a>
        </div>
    </div><!-- row -->
</div><!-- Marketing and Featurettes Container -->


<hr />
<div><p style="text-align: center;">Please Note: Images displayed for products may not be identical to the product that you receive, or reflect actual size or dosage.</p></div>
<div><p style="text-align: center;">PHONE: 800-934-9398 | FAX: 888-424-0484</p></div>
<div><p style="text-align: center;">EMAIL us at: info@heartlandvetsupply.com | 401 W. 33rd Street, Hastings, NE 68901</p></div>
<div><p style="text-align: center;">&copy; HeartlandVetSupply.com 2014. All Rights Reserved</p></div>
<div><p style="text-align: center;">Powered by <a rel="nofollow" href="http://www.aspdotnetstorefront.com" target="_new">AspDotNetStorefront</a></p></div>


    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="https://code.jquery.com/jquery.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="skins/Skin_(!SKINID!)/js/bootstrap.min.js"></script>
    <script type="text/javascript">
        var bbbprotocol = (("https:" == document.location.protocol) ? "https://" : "http://");
        document.write(unescape("%3Cscript src='" + bbbprotocol + 'seal-nebraska.bbb.org' + unescape('%2Flogo%2Fheartland-veterinary-supply-and-pharmacy-300000969.js') + "' type='text/javascript'%3E%3C/script%3E"));
    </script>

    <script type="text/javascript" async src="//assets.pinterest.com/js/pinit.js"></script>
    
    
<!-- 
@name: Perfect Audience Tag
@date 7/30/2015
@purpose: trial tag for 1 month.
-->
<script type="text/javascript">
(function () {
    window._pa = window._pa || {};
    // _pa.orderId = "myOrderId"; // OPTIONAL: attach unique conversion identifier to conversions
    // _pa.revenue = "19.99"; // OPTIONAL: attach dynamic purchase values to conversions
    // _pa.productId = "myProductId"; // OPTIONAL: Include product ID for use with dynamic ads
    var pa = document.createElement('script'); pa.type = 'text/javascript'; pa.async = true;
    pa.src = ('https:' == document.location.protocol ? 'https:' : 'http:') + "//tag.marinsm.com/serve/55ba5c83a237a683720001c9.js";
    var s = document.getElementsByTagName('script')[0]; s.parentNode.insertBefore(pa, s);
})();
</script>
<!-- end of Perfect Audience Tag -->


</body>
</html>