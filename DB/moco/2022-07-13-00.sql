

insert into topic(name,title, published, IsFrequent, ShowInSiteMap, Description)
values('Checkout_top_vertical_menu','Checkout_top_vertical_menu',1, 1, 0, '
<div class="navbar navbar-default" role="navigation">
<div class="container">
<div class="navbar-header">
<button type="button" class="navbar-toggle" data-toggle="collapse" data-target=".navbar-collapse">
<span class="sr-only">Toggle navigation</span>
<span class="icon-bar"></span>
<span class="icon-bar"></span>
<span class="icon-bar"></span>
</button>
</div>
<div class="collapse navbar-collapse">
<ul class="nav navbar-nav phone-num-ul">
    <li> <a href="tel:800-934-9398"><em class="fa fa-phone"></em> 800.934.9398</a></li>
</ul>
</div>
</div>
</div>

<style>
@media (min-width: 768px)
{
	.phone-num-ul {
		float:right;
	}
}
</style>
')
