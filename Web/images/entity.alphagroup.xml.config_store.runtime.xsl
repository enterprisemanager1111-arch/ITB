<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:aspdnsf="urn:aspdnsf" exclude-result-prefixes="aspdnsf">
  <xsl:output method="html" omit-xml-declaration="yes" />
  <xsl:param name="LocaleSetting" select="/root/Runtime/LocaleSetting" />
  <xsl:param name="WebConfigLocaleSetting" select="/root/Runtime/WebConfigLocaleSetting" />
  <xsl:param name="ShowSubcatsInGrid">
    <xsl:value-of select="aspdnsf:AppConfig('ShowSubcatsInGrid')" />
  </xsl:param>
  <xsl:param name="SubcatGridCols">
    <xsl:value-of select="/root/EntityHelpers/*[name()=/root/Runtime/EntityName]/descendant::Entity[EntityID=/root/Runtime/EntityID]/ColWidth" />
  </xsl:param>
  <xsl:param name="EntityName" select="/root/Runtime/EntityName" />
  <xsl:param name="EntityID" select="/root/Runtime/EntityID" />
  <xsl:param name="WholesaleOnlySite">
    <xsl:value-of select="aspdnsf:AppConfigBool('WholesaleOnlySite')" />
  </xsl:param>
  <xsl:param name="BaseURL">
    <xsl:choose>
      <xsl:when test="aspdnsf:StrToLower(/root/Runtime/EntityName) = 'category'">c-<xsl:value-of select="/root/Runtime/EntityID" />-<xsl:value-of select="/root/QueryString/sename" />.aspx</xsl:when>
      <xsl:when test="aspdnsf:StrToLower(/root/Runtime/EntityName) = 'section'">s-<xsl:value-of select="/root/Runtime/EntityID" />-<xsl:value-of select="/root/QueryString/sename" />.aspx</xsl:when>
      <xsl:when test="aspdnsf:StrToLower(/root/Runtime/EntityName) = 'manufacturer'">m-<xsl:value-of select="/root/Runtime/EntityID" />-<xsl:value-of select="/root/QueryString/sename" />.aspx</xsl:when>
      <xsl:when test="aspdnsf:StrToLower(/root/Runtime/EntityName) = 'library'">l-<xsl:value-of select="/root/Runtime/EntityID" />-<xsl:value-of select="/root/QueryString/sename" />.aspx</xsl:when>
    </xsl:choose>
  </xsl:param>
  <xsl:param name="CurrentPage">
    <xsl:choose>
      <xsl:when test="/root/QueryString/pagenum">
        <xsl:value-of select="/root/QueryString/pagenum" />
      </xsl:when>
      <xsl:otherwise>1</xsl:otherwise>
    </xsl:choose>
  </xsl:param>
  <xsl:template match="/">
    <div>
      <xsl:value-of select="aspdnsf:EntityPageHeaderDescription($EntityName, $EntityID)" disable-output-escaping="yes" />
    </div>
    <xsl:value-of select="aspdnsf:EntityPageFilterOptions($EntityName, $EntityID, /root/Runtime/SecID, /root/Runtime/CatID, /root/Runtime/ManID, /root/Runtime/ProductTypeFilterID)" disable-output-escaping="yes" />
    <xsl:call-template name="SubEntity" />
    <xsl:choose>
      <xsl:when test="count(/root/Products/Product) = 0 and count(/root/EntityHelpers/*[name()=/root/Runtime/EntityName]/descendant::Entity[EntityID=/root/Runtime/EntityID]/Entity) = 0">
        <xsl:value-of select="aspdnsf:Topic(concat('empty', /root/Runtime/EntityName, 'text'))" disable-output-escaping="yes" />
      </xsl:when>
      <xsl:otherwise>
        <div style="text-align:right;">
          <xsl:value-of select="aspdnsf:PagingControl($BaseURL, $CurrentPage, /root/Products2/Product/pages)" disable-output-escaping="yes" />
        </div>
        <!--<xsl:value-of select="translate(substring($pName, 1, 1), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')"/>-->
        <div style="height: 70px; margin-top: 0px; margin-left: 12px; font-size: 1.25em;" class="line wmain">
          <span style="color: #8C2729; font-weight: bold;">Find the product you're looking for quickly!</span>   (In alphabetical order)<p /><b><a href="#NUM">#</a>  
                                    <a href="#A">A</a>  
                                    <a href="#B">B</a>  
                                    <a href="#C">C</a>  
                                    <a href="#D">D</a>  
                                    <a href="#E">E</a>  
                                    <a href="#F">F</a>  
                                    <a href="#G">G</a>  
                                    <a href="#H">H</a>  
                                    <a href="#I">I</a>  
                                    <a href="#J">J</a>  
                                    <a href="#K">K</a>  
                                    <a href="#L">L</a>  
                                    <a href="#M">M</a>  
                                    <a href="#N">N</a>  
                                    <a href="#O">O</a>  
                                    <a href="#P">P</a>  
                                    <a href="#Q">Q</a>  
                                    <a href="#R">R</a>  
                                    <a href="#S">S</a>  
                                    <a href="#T">T</a>  
                                    <a href="#U">U</a>  
                                    <a href="#V">V</a>  
                                    <a href="#W">W</a>  
                                    <a href="#X">X</a>  
                                    <a href="#Y">Y</a>  
                                    <a href="#Z">Z</a></b></div>
        <table border="0" cellpadding="0" cellspacing="4" width="100%">
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="NUM"></a>#
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='1' or substring(Name, 1, 1)='2' or substring(Name, 1, 1)='3' or substring(Name, 1, 1)='4' or substring(Name, 1, 1)='5' or substring(Name, 1, 1)='6' or substring(Name, 1, 1)='7' or substring(Name, 1, 1)='8' or substring(Name, 1, 1)='9' or substring(Name, 1, 1)='0']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="A"></a>A
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='A' or substring(Name, 1, 1)='a']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="B"></a>B
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='B' or substring(Name, 1, 1)='b']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="C"></a>C
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='C' or substring(Name, 1, 1)='c']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="D"></a>D
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='D' or substring(Name, 1, 1)='d']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="E"></a>E
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='E' or substring(Name, 1, 1)='e']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="F"></a>F
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='F' or substring(Name, 1, 1)='f']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="G"></a>G
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='G' or substring(Name, 1, 1)='g']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="H"></a>H
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='H' or substring(Name, 1, 1)='h']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="I"></a>I
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='I' or substring(Name, 1, 1)='i']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="J"></a>J
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='J' or substring(Name, 1, 1)='j']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="K"></a>K
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='K' or substring(Name, 1, 1)='k']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="L"></a>L
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='L' or substring(Name, 1, 1)='l']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="M"></a>M
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='M' or substring(Name, 1, 1)='m']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="N"></a>N
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='N' or substring(Name, 1, 1)='n']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="O"></a>O
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='O' or substring(Name, 1, 1)='o']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="P"></a>P
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='P' or substring(Name, 1, 1)='p']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="Q"></a>Q
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='Q' or substring(Name, 1, 1)='q']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="R"></a>R
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='R' or substring(Name, 1, 1)='r']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="S"></a>S
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='S' or substring(Name, 1, 1)='s']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="T"></a>T
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='T' or substring(Name, 1, 1)='t']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="U"></a>U
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='U' or substring(Name, 1, 1)='u']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="V"></a>V
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='V' or substring(Name, 1, 1)='v']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="W"></a>W
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='W' or substring(Name, 1, 1)='w']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="X"></a>X
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='X' or substring(Name, 1, 1)='x']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="Y"></a>Y
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='Y' or substring(Name, 1, 1)='y']" />
            </td>
          </tr>
          <tr style="clear: both; width: 600px; height: 20px; padding: 5px; background: none repeat scroll 0% 0% rgb(221, 221, 221);">
            <td>
              <div style="float: left; width: 295px; padding-left:10px">
                <a name="Z"></a>Z
                                            </div>
              <div style="float: left; width: 295px; text-align: right;">
                <a href="#">top</a>
              </div>
            </td>
          </tr>
          <tr class="light">
            <td>
              <xsl:apply-templates select="/root/Products/Product[substring(Name, 1, 1)='Z' or substring(Name, 1, 1)='z']" />
            </td>
          </tr>
        </table>
        <div style="text-align:right;">
          <xsl:value-of select="aspdnsf:PagingControl($BaseURL, $CurrentPage, /root/Products2/Product/pages)" disable-output-escaping="yes" />
        </div>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template match="Product">
    <xsl:param name="pName">
      <xsl:choose>
        <xsl:when test="count(Name/ml/locale[@name=$LocaleSetting])!=0">
          <xsl:value-of select="Name/ml/locale[@name=$LocaleSetting]" />
        </xsl:when>
        <xsl:when test="count(Name/ml/locale[@name=$WebConfigLocaleSetting])!=0">
          <xsl:value-of select="Name/ml/locale[@name=$WebConfigLocaleSetting]" />
        </xsl:when>
        <xsl:when test="count(Name/ml)=0">
          <xsl:value-of select="Name" />
        </xsl:when>
      </xsl:choose>
    </xsl:param>
    <a href="{aspdnsf:ProductandEntityLink(ProductID, SEName, $EntityID, $EntityName, 0)}">
                     <xsl:value-of select="$pName" disable-output-escaping="yes" /></a>
    <xsl:if test="aspdnsf:AppConfigBool('DisplayOutOfStockProducts') = 'true'">
      <xsl:value-of select="aspdnsf:DisplayProductStockHint(ProductID, VariantID,'Entity', 'StockHint_Indented')" disable-output-escaping="yes" />
    </xsl:if>
    <br />
  </xsl:template>
  <xsl:template name="SubEntity">
    <xsl:for-each select="/root/EntityHelpers/*[name()=/root/Runtime/EntityName]/descendant::Entity[ParentEntityID=/root/Runtime/EntityID]">
      <xsl:choose>
        <xsl:when test="$ShowSubcatsInGrid = 'true'">
          <table border="0" cellpadding="0" cellspacing="4" width="100%">
            <xsl:if test="position() mod $SubcatGridCols = 1 or ($SubcatGridCols = 1)">
              <tr>
                <xsl:for-each select=". | following-sibling::*[position() &lt; $SubcatGridCols]">
                  <xsl:variable name="scName">
                    <xsl:choose>
                      <xsl:when test="count(Name/ml/locale[@name=$LocaleSetting])!=0">
                        <xsl:value-of select="Name/ml/locale[@name=$LocaleSetting]" />
                      </xsl:when>
                      <xsl:when test="count(Name/ml/locale[@name=$WebConfigLocaleSetting]) !=0 ">
                        <xsl:value-of select="Name/ml/locale[@name=$WebConfigLocaleSetting]" />
                      </xsl:when>
                      <xsl:when test="count(Name/ml)=0">
                        <xsl:value-of select="Name" />
                      </xsl:when>
                    </xsl:choose>
                  </xsl:variable>
                  <xsl:call-template name="SubCatCell">
                    <xsl:with-param name="scName" select="$scName" />
                  </xsl:call-template>
                </xsl:for-each>
              </tr>
              <tr>
                <td height="10" colspan="{$SubcatGridCols}">
                                             
                                        </td>
              </tr>
            </xsl:if>
          </table>
        </xsl:when>
        <xsl:otherwise>
          <xsl:variable name="scName">
            <xsl:choose>
              <xsl:when test="count(Name/ml/locale[@name=$LocaleSetting])!=0">
                <xsl:value-of select="Name/ml/locale[@name=$LocaleSetting]" />
              </xsl:when>
              <xsl:when test="count(Name/ml/locale[@name=$WebConfigLocaleSetting]) !=0 ">
                <xsl:value-of select="Name/ml/locale[@name=$WebConfigLocaleSetting]" />
              </xsl:when>
              <xsl:when test="count(Name/ml)=0">
                <xsl:value-of select="Name" />
              </xsl:when>
            </xsl:choose>
          </xsl:variable>
          <p align="left">
                                   <img border="0" src="{concat('skins/skin_', aspdnsf:SkinID(), '/images/redarrow.gif')}"></img> 
                                <a href="{aspdnsf:EntityLink(EntityID, SEName, $EntityName, 0, '')}"><xsl:value-of select="$scName" disable-output-escaping="yes" /></a></p>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:for-each>
  </xsl:template>
  <xsl:template name="SubCatCell">
    <xsl:param name="scName"></xsl:param>
    <xsl:param name="pSEAltText" select="aspdnsf:GetMLValue(SEAltText)"></xsl:param>
    <xsl:param name="AltText">
      <xsl:choose>
        <xsl:when test="$pSEAltText=''">
          <xsl:value-of select="$scName" />
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="$pSEAltText" />
        </xsl:otherwise>
      </xsl:choose>
    </xsl:param>
    <xsl:param name="URL">
      <xsl:value-of select="aspdnsf:EntityLink(EntityID, SEName, $EntityName, 0, '')" />
    </xsl:param>
    <td align="center">
      <a href="{$URL}">
        <xsl:value-of select="aspdnsf:LookupEntityImage(EntityID, $EntityName, 'icon', 0, $AltText)" disable-output-escaping="yes" />
      </a>
      <br />
      <a href="{$URL}">
        <xsl:value-of select="$scName" disable-output-escaping="yes" />
      </a>
    </td>
  </xsl:template>
</xsl:stylesheet>