<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

	<xsl:output method="html" indent="yes" encoding="utf-8"/>

	<xsl:template match="/">
		<html>
			<head>
				<title>Кафедральна бібліотека</title>
				<style>
					table {
					border-collapse: collapse;
					width: 100%;
					}
					td, th {
					border: 1px solid #444;
					padding: 6px;
					}
					th {
					background: #ddd;
					}
				</style>
			</head>
			<body>
				<h2>Список видань</h2>
				<table>
					<tr>
						<th>ID</th>
						<th>Жанр</th>
						<th>Рік</th>
						<th>Автор</th>
						<th>Назва</th>
						<th>Анотація</th>
						<th>Кваліфікація</th>
					</tr>

					<xsl:for-each select="library/book">
						<tr>
							<td>
								<xsl:value-of select="@id"/>
							</td>
							<td>
								<xsl:value-of select="@genre"/>
							</td>
							<td>
								<xsl:value-of select="@year"/>
							</td>
							<td>
								<xsl:value-of select="author/@fullname"/>
							</td>
							<td>
								<xsl:value-of select="title"/>
							</td>
							<td>
								<xsl:value-of select="annotation"/>
							</td>
							<td>
								<xsl:value-of select="qualification/@level"/>
							</td>
						</tr>
					</xsl:for-each>

				</table>
			</body>
		</html>
	</xsl:template>

</xsl:stylesheet>
