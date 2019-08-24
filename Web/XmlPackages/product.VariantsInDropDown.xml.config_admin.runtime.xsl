<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:aspdnsf="urn:aspdnsf" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="aspdnsf msxsl">
  <xsl:output method="html" omit-xml-declaration="yes" />
  <xsl:variable name="DefaultVariantID">
    <xsl:choose>
      <xsl:when test="/root/Products/Product[isdefault = 1]">
        <xsl:value-of select="/root/Products/Product[isdefault=1]/VariantID" />
      </xsl:when>
      <xsl:otherwise>
        <xsl:value-of select="/root/Products/Product[1]/VariantID" />
      </xsl:otherwise>
    </xsl:choose>
  </xsl:variable>
  <xsl:variable name="QueryStringVariantID" select="/root/QueryString/variantid" />
  <xsl:variable name="SelectedVariantID">
    <xsl:choose>
      <xsl:when test="/root/Products/Product[VariantID = $QueryStringVariantID]">
        <xsl:value-of select="$QueryStringVariantID" />
      </xsl:when>
      <xsl:otherwise>
        <xsl:value-of select="$DefaultVariantID" />
      </xsl:otherwise>
    </xsl:choose>
  </xsl:variable>
  <xsl:param name="XmlPackageName" select="/root/System/XmlPackageName" />
  <xsl:param name="CatID">
    <xsl:choose>
      <xsl:when test="count(/root/QueryString/categoryid) &gt; 0">
        <xsl:value-of select="/root/QueryString/categoryid" />
      </xsl:when>
      <xsl:otherwise>0</xsl:otherwise>
    </xsl:choose>
  </xsl:param>
  <xsl:variable name="ProductIdsOnPage">
    <xsl:for-each select="/root/Products/Product/ProductID">
      <xsl:value-of select="." />
      <xsl:if test="position() != last()">
        <xsl:text>,</xsl:text>
      </xsl:if>
    </xsl:for-each>
  </xsl:variable>
  <xsl:variable name="AvailablePromotions" select="aspdnsf:XmlPackageAsXml('availablePromotions.xml.config', concat('productIdList=', $ProductIdsOnPage))/root/Promotions" />
  <xsl:variable name="schemaProductUrl" select="concat(aspdnsf:GetCurrentProtocol(), '://schema.org/Product')" />
  <!-- This is the main template for this package.  It runs once regardless of how this product is configured. -->
  <xsl:template match="/">
    <div class="page-wrap product-page dropdown-product-page" itemscope="" itemtype="{$schemaProductUrl}">
      <xsl:apply-templates select="/root/Products/Product[VariantID = $DefaultVariantID]" />
    </div>
    <xsl:if test="count(/root/Products/Product) &gt; 1">
      <!-- Logic to keep the variant information on page updated with the chosen variant -->
      <script type="text/javascript">
						function updateVariantInfo(variantId){
							if(!variantId &gt; 0){
								variantId = <xsl:value-of select="$SelectedVariantID" />;
							}
							var currentVariantInfoID = 'variant-info-' + variantId;
							adnsf$('#variant-info-wrap').find('.variant-info').each(function(index, element){
								if(adnsf$(element).attr('id') == currentVariantInfoID){
									adnsf$(element).show();
								}
								else{
									adnsf$(element).hide();
								}
							});
						}

						//fix an issue with firefox hanging onto the selection
						if (adnsf$('#variantSelector').val()){
							updateVariantInfo(adnsf$('#variantSelector').val());
						}
					</script>
    </xsl:if>
  </xsl:template>
  <!-- Runs once for the parent product (default variant) -->
  <xsl:template match="Product">
    <xsl:variable name="Description" select="aspdnsf:GetMLValue(Description)" />
    <xsl:variable name="Name" select="aspdnsf:GetMLValue(Name)" />
    <xsl:variable name="SEAltText" select="aspdnsf:GetMLValue(SEAltText)" />
    <xsl:variable name="AltText">
      <xsl:choose>
        <xsl:when test="$SEAltText=''">
          <xsl:value-of select="$Name" />
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="$SEAltText" />
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    <xsl:variable name="productId" select="ProductID" />
    <xsl:variable name="ProductImage" select="aspdnsf:LookupProductImage(ProductID, ImageFilenameOverride, SKU, 'medium', 1, $AltText)" />
    <xsl:variable name="pManufacturerName" select="aspdnsf:GetMLValue(ProductManufacturerName)" />
    <xsl:variable name="productSKU" select="/root/Products/Product/SKU" />
    <xsl:variable name="schemaOrganizationUrl" select="concat(aspdnsf:GetCurrentProtocol(), '://schema.org/Organization')" />
    <xsl:variable name="schemaProductLink" select="aspdnsf:ProductLink(ProductID, SEName, '0', '0', '0', '1')" />
    <xsl:variable name="pManufacturerLink">
      <xsl:choose>
        <xsl:when test="string-length(ProductManufacturerId) &gt; 0 and string-length(ProductManufacturerSEName) &gt; 0">
          <xsl:value-of select="aspdnsf:ManufacturerLink(ProductManufacturerId, ProductManufacturerSEName, '0', '0', '1')" />
        </xsl:when>
      </xsl:choose>
    </xsl:variable>
    <xsl:choose>
      <xsl:when test="IsAKit=1">
        <div class="page-row">
							Display of Kit Products is not supported by this XmlPackage. XmlPackage=<xsl:value-of select="$XmlPackageName" /></div>
      </xsl:when>
      <xsl:otherwise>
        <xsl:if test="((string-length($pManufacturerName) &gt; 0) or (string-length($pManufacturerLink) &gt; 0))">
          <span itemprop="manufacturer" itemscope="" itemtype="{$schemaOrganizationUrl}">
            <xsl:if test="string-length($pManufacturerName) &gt; 0">
              <meta itemprop="name" content="{$pManufacturerName}" />
            </xsl:if>
            <xsl:if test="string-length($pManufacturerLink) &gt; 0">
              <meta itemprop="url" content="{$pManufacturerLink}" />
            </xsl:if>
          </span>
        </xsl:if>
        <xsl:if test="string-length($schemaProductLink) &gt; 0">
          <meta itemprop="url" content="{$schemaProductLink}" />
        </xsl:if>
        <h1 class="product-page-header" itemprop="name">
          <xsl:value-of select="$Name" disable-output-escaping="yes" />
        </h1>
        <div class="product-page-top row">
          <div class="col-sm-4 product-image-column">
            <xsl:value-of select="$ProductImage" disable-output-escaping="yes" />
          </div>
          <div class="col-sm-8 product-info-column">
            <div class="product-info-wrap">
              <xsl:choose>
                <!--Showing of inventory table also goes through the rules of DisplayOutOfStock appconfig if enabled..-->
                <xsl:when test="aspdnsf:AppConfigBool('ShowInventoryTable')='true'">
                  <div class="inventory-table">
                    <xsl:value-of select="aspdnsf:ShowInventoryTable(ProductID, VariantID)" disable-output-escaping="yes" />
                  </div>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:if test="aspdnsf:AppConfigBool('DisplayOutOfStockProducts') = 'true'">
                    <div class="stock-indicator">
                      <xsl:value-of select="aspdnsf:DisplayProductStockHint(ProductID, VariantID, 'Product')" disable-output-escaping="yes" />
                    </div>
                  </xsl:if>
                </xsl:otherwise>
              </xsl:choose>
              <xsl:if test="count(/root/Products/Product) &gt; 1">
                <div id="product-options-wrap" class="product-options form-group">
                  <label id="variant-options-label" class="variant-options-label" for="variantSelector">
                    <xsl:value-of select="aspdnsf:StringResource('Common.VariantLabel')" disable-output-escaping="yes" />
                  </label>
                  <xsl:text></xsl:text>
                  <select id="variantSelector" name="variants" onchange="updateVariantInfo(this.value);" class="form-control">
                    <xsl:apply-templates select="/root/Products/Product" mode="Variant" />
                  </select>
                </div>
              </xsl:if>
              <div id="variant-info-wrap" class="variant-info-wrap">
                <xsl:for-each select="/root/Products/Product">
                  <xsl:call-template name="VariantInfo" />
                </xsl:for-each>
              </div>
              <!-- Run the Promotion template to display the call to action text for any auto-assigned promos that apply to this product -->
              <xsl:if test="$AvailablePromotions/Promotion[ProductId=$productId]">
                <div class="product-promotions">
                  <xsl:apply-templates select="$AvailablePromotions/Promotion[ProductId=$productId]" />
                </div>
              </xsl:if>
              <xsl:value-of select="aspdnsf:EmailProductToFriend(ProductID)" disable-output-escaping="yes" />
              <xsl:if test="string-length($Description) &gt; 0">
                <div class="product-description-wrap" itemprop="description">
                  <xsl:value-of select="$Description" disable-output-escaping="yes" />
                </div>
              </xsl:if>
              <xsl:value-of select="aspdnsf:GetMultiVariantPayPalAd(ProductID)" disable-output-escaping="yes" />
            </div>
          </div>
        </div>
        <xsl:if test="boolean(/root/Runtime/showproduct)">
          <div class="product-page-footer">
            <xsl:value-of select="aspdnsf:RelatedProducts(ProductID)" disable-output-escaping="yes" />
            <xsl:value-of select="aspdnsf:ShowUpsellProducts(ProductID)" disable-output-escaping="yes" />
            <xsl:value-of select="aspdnsf:ProductRatings(ProductID, 0, 0, 0, 0)" disable-output-escaping="yes" />
          </div>
        </xsl:if>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <!-- Runs once for each variant, to build the dropdown list -->
  <xsl:template match="Product" mode="Variant">
    <xsl:variable name="vName" select="aspdnsf:GetMLValue(VariantName)"></xsl:variable>
    <option value="{VariantID}">
      <xsl:if test="VariantID = $SelectedVariantID">
        <xsl:attribute name="selected">selected</xsl:attribute>
      </xsl:if>
      <xsl:value-of select="$vName" disable-output-escaping="yes" />
    </option>
  </xsl:template>
  <xsl:template name="VariantInfo">
    <xsl:variable name="SalesPromptName" select="aspdnsf:GetMLValue(SalesPromptName)"></xsl:variable>
    <xsl:variable name="QuantityDiscountTable" select="aspdnsf:ShowQuantityDiscountTable(ProductID)" />
    <xsl:variable name="schemaOfferUrl" select="concat(aspdnsf:GetCurrentProtocol(), '://schema.org/Offer')" />
    <xsl:variable name="schemaProductUrl" select="concat(aspdnsf:GetCurrentProtocol(), '://schema.org/Product')" />
    <xsl:variable name="stockStatusText" select="aspdnsf:GetStockStatusText(ProductID, VariantID, 'Product')" />
    <xsl:variable name="GTINValue" select="aspdnsf:ValidateGTIN(GTIN)" />
    <xsl:variable name="pImageLarge" select="aspdnsf:ProductImageUrl(ProductID, ImageFilenameOverride, SKU, 'large', 1)" />
    <xsl:variable name="productConditionText" select="aspdnsf:RetrieveProductConditionText(Condition)" />
    <xsl:variable name="mpn" select="concat(ManufacturerPartNumber, VariantManufacturerPartNumber)" />
    <xsl:variable name="vName" select="aspdnsf:GetMLValue(VariantName)" />
    <xsl:variable name="productId" select="ProductID" />
    <xsl:variable name="pSKU" select="/root/Products/Product/SKU" />
    <xsl:variable name="fullSku" select="concat($pSKU, SkuSuffix)" />
    <xsl:variable name="dimensionUnits" select="aspdnsf:ToLower(aspdnsf:AppConfig('Localization.DimensionUnits'))" />
    <xsl:variable name="weightUnits" select="aspdnsf:ToLower(aspdnsf:AppConfig('Localization.WeightUnits'))" />
    <xsl:variable name="pName" select="aspdnsf:GetMLValue(/root/Products/Product/Name)" />
    <xsl:variable name="fullName" select="concat($pName, ' ', $vName)" />
    <xsl:variable name="SelectedSize" select="/root/QueryString/size" />
    <xsl:variable name="SelectedColor" select="/root/QueryString/color" />
    <div id="variant-info-{VariantID}" class="variant-info">
      <xsl:attribute name="style">
        <xsl:choose>
          <xsl:when test="VariantID = $SelectedVariantID">display: block;</xsl:when>
          <xsl:otherwise>display: none;</xsl:otherwise>
        </xsl:choose>
      </xsl:attribute>
      <xsl:if test="number(CustomerEntersPrice)=0">
        <div class="variant-price" itemprop="offers" itemscope="" itemtype="{$schemaOfferUrl}">
          <span itemprop="itemOffered" itemscope="" itemtype="{$schemaProductUrl}">
            <xsl:if test="string-length(Weight) &gt; 0 and string-length($weightUnits) &gt; 0">
              <xsl:variable name="pWeight" select="aspdnsf:ValidateWeight(Weight)" />
              <xsl:if test="string-length($pWeight) &gt; 0">
                <span itemprop="weight" itemscope="" itemtype="{concat(aspdnsf:GetCurrentProtocol(), '://schema.org/QuantitativeValue')}">
                  <meta itemprop="value" content="{aspdnsf:FormatDecimal($pWeight, '2')}" />
                  <meta itemprop="unitText" content="{$weightUnits}" />
                </span>
              </xsl:if>
            </xsl:if>
            <xsl:if test="string-length($fullSku) &gt; 0">
              <meta itemprop="sku" content="{$fullSku}" />
            </xsl:if>
            <xsl:if test="$productId &gt; 0">
              <meta itemprop="productID" content="{$productId}" />
            </xsl:if>
            <xsl:if test="((string-length($vName) &gt; 0) and (string-length($pName) &gt; 0))">
              <meta itemprop="name" content="{$fullName}" />
            </xsl:if>
            <xsl:if test="string-length($mpn) &gt; 0">
              <meta itemprop="mpn" content="{$mpn}" />
            </xsl:if>
            <xsl:if test="string-length($productConditionText) &gt; 0">
              <link itemprop="itemCondition" href="{concat(aspdnsf:GetCurrentProtocol(), '://schema.org/', concat($productConditionText, 'Condition'))}" />
            </xsl:if>
            <xsl:if test="((string-length($pImageLarge) &gt; 0) and (contains(substring-after($pImageLarge, 'images/'),'.')) and (not(contains($pImageLarge, 'nopicture.gif'))) and (not(contains($pImageLarge, 'nopictureicon.gif'))))">
              <!--This is necessary to escape ampersands in watermaked urls-->
              <xsl:variable name="BeginningImageMetaTag">
                <xsl:text>&lt;meta itemprop="image" content="</xsl:text>
              </xsl:variable>
              <xsl:variable name="EndImageMetaTag">
                <xsl:text>" /&gt;</xsl:text>
              </xsl:variable>
              <xsl:value-of select="$BeginningImageMetaTag" disable-output-escaping="yes" />
              <xsl:value-of select="$pImageLarge" disable-output-escaping="yes" />
              <xsl:value-of select="$EndImageMetaTag" disable-output-escaping="yes" />
            </xsl:if>
            <xsl:if test="string-length($GTINValue) &gt; 0">
              <meta itemprop="{substring-before($GTINValue, '|')}" content="{substring-after($GTINValue, '|')}" />
            </xsl:if>
            <xsl:if test="string-length(Dimensions) &gt; 0 and string-length($dimensionUnits) &gt; 0">
              <xsl:variable name="pWidth" select="aspdnsf:RetrieveDimension(Dimensions, 'width')" />
              <xsl:if test="string-length($pWidth) &gt; 0">
                <span itemprop="width" itemscope="" itemtype="{concat(aspdnsf:GetCurrentProtocol(), '://schema.org/QuantitativeValue')}">
                  <meta itemprop="value" content="{$pWidth}" />
                  <meta itemprop="unitText" content="{$dimensionUnits}" />
                </span>
              </xsl:if>
              <xsl:variable name="pHeight" select="aspdnsf:RetrieveDimension(Dimensions, 'height')" />
              <xsl:if test="string-length($pHeight) &gt; 0">
                <span itemprop="height" itemscope="" itemtype="{concat(aspdnsf:GetCurrentProtocol(), '://schema.org/QuantitativeValue')}">
                  <meta itemprop="value" content="{$pHeight}" />
                  <meta itemprop="unitText" content="{$dimensionUnits}" />
                </span>
              </xsl:if>
              <xsl:variable name="pDepth" select="aspdnsf:RetrieveDimension(Dimensions, 'depth')" />
              <xsl:if test="string-length($pDepth) &gt; 0">
                <span itemprop="depth" itemscope="" itemtype="{concat(aspdnsf:GetCurrentProtocol(), '://schema.org/QuantitativeValue')}">
                  <meta itemprop="value" content="{$pDepth}" />
                  <meta itemprop="unitText" content="{$dimensionUnits}" />
                </span>
              </xsl:if>
            </xsl:if>
          </span>
          <xsl:if test="string-length($stockStatusText) &gt; 0">
            <link itemprop="availability" href="{concat(aspdnsf:GetCurrentProtocol(), '://schema.org/', substring-before($stockStatusText, '|'))}" />
          </xsl:if>
          <xsl:value-of select="aspdnsf:StrReplace(aspdnsf:GetVariantPrice(VariantID, HidePriceUntilCart, Price, SalePrice, ExtendedPrice, Points, $SalesPromptName), '&gt;&amp;nbsp;', '&gt;')" disable-output-escaping="yes" />
        </div>
      </xsl:if>
      <xsl:if test="string-length($QuantityDiscountTable)">
        <div class="quantity-discount-wrap">
          <xsl:value-of select="$QuantityDiscountTable" disable-output-escaping="yes" />
        </div>
      </xsl:if>
      <div class="add-to-cart-wrap">
        <xsl:value-of select="aspdnsf:AddtoCartForm(ProductID, VariantID, 1, 1, $SelectedSize, $SelectedColor)" disable-output-escaping="yes" />
      </div>
    </div>
  </xsl:template>
  <xsl:template match="Promotion">
    <div class="promotion-call-to-action">
      <xsl:value-of select="CallToAction" disable-output-escaping="yes" />
    </div>
  </xsl:template>
</xsl:stylesheet>