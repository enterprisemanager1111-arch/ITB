<?xml version="1.0"?>

<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:aspdnsf="urn:aspdnsf"
    exclude-result-prefixes="aspdnsf">

  <xsl:template match="/">
    <vetlist>
      <xsl:apply-templates select="/excel/sheet/row[@id>1]"></xsl:apply-templates>
    </vetlist>
  </xsl:template>

  <xsl:template match="row">
    <vet>
      <Phone>
        <xsl:value-of select="col[@id='A']"/>
      </Phone>
      <Vet_name>
        <xsl:value-of select="col[@id='B']"/>
      </Vet_name>
      <Vet_Fax>
        <xsl:value-of select="col[@id='C']"/>
      </Vet_Fax>
      <Street_Name>
        <xsl:value-of select="col[@id='D']"/>
      </Street_Name>
      <City>
        <xsl:value-of select="col[@id='E']" />
      </City>
      <State>
        <xsl:value-of select="col[@id='F']"/>
      </State>
      <Zip_Code>
        <xsl:value-of select="col[@id='G']"/>
      </Zip_Code>
    </vet>
  </xsl:template>
</xsl:stylesheet>