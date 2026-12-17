<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="Data" select="''"/>
  <xsl:template match="/NewDataSet">
    <html lang="vi">
      <head>
        <title>Danh sách nhân viên</title>
        <style>body{font:1rem system-ui;margin:2rem;color:#29251f}table{border-collapse:collapse;width:100%}th,td{padding:.65rem;text-align:left;border-bottom:1px solid #ded7ca}th{background:#f4eee4}</style>
      </head>
      <body>
        <h1>Danh sách nhân viên</h1>
        <table>
          <thead><tr><th>Mã nhân viên</th><th>Họ tên</th><th>Chức vụ</th></tr></thead>
          <tbody>
            <xsl:for-each select="NhanVien[$Data='' or MaNV=$Data]">
              <xsl:sort select="MaNV"/>
              <tr>
                <td><xsl:value-of select="MaNV"/></td>
                <td><xsl:value-of select="HoTen"/></td>
                <td><xsl:value-of select="ChucVu"/></td>
              </tr>
            </xsl:for-each>
            <xsl:if test="not(NhanVien[$Data='' or MaNV=$Data])"><tr><td colspan="3">Không tìm thấy nhân viên phù hợp.</td></tr></xsl:if>
          </tbody>
        </table>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
