<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data" select="''"/>
  <xsl:key name="category" match="LoaiMon" use="MaLoai"/>
  <xsl:template match="/NewDataSet">
    <html lang="vi">
      <head>
        <title>Thực đơn</title>
        <style>body{font:1rem system-ui;margin:2rem;color:#29251f}table{border-collapse:collapse;width:100%}th,td{padding:.65rem;text-align:left;border-bottom:1px solid #ded7ca}th{background:#f4eee4}</style>
      </head>
      <body>
        <h1>Thực đơn</h1>
        <table>
          <thead><tr><th>Mã món</th><th>Món</th><th>Loại</th><th>Đơn giá (đ)</th><th>Trạng thái</th></tr></thead>
          <tbody>
            <xsl:for-each select="Mon[$Data='' or MaLoai=$Data or MaMon=$Data]">
              <xsl:sort select="TenMon" lang="vi"/>
              <tr>
                <td><xsl:value-of select="MaMon"/></td>
                <td><xsl:value-of select="TenMon"/></td>
                <td><xsl:value-of select="key('category', MaLoai)/TenLoai"/></td>
                <td><xsl:value-of select="format-number(DonGia,'#,##0')"/></td>
                <td><xsl:value-of select="TrangThai"/></td>
              </tr>
            </xsl:for-each>
            <xsl:if test="not(Mon[$Data='' or MaLoai=$Data or MaMon=$Data])"><tr><td colspan="5">Không tìm thấy món phù hợp.</td></tr></xsl:if>
          </tbody>
        </table>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
