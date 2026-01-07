using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x020000F0 RID: 240
internal sealed class bv
{
	// Token: 0x0600082D RID: 2093 RVA: 0x0003B1B6 File Offset: 0x0003A1B6
	public bv(List<ExcelPicture> A_0, HtmlExporterOptions A_1, CellRange A_2)
	{
		this.b = A_0;
		this.c = A_1;
		this.d = A_2;
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x0003B1E0 File Offset: 0x0003A1E0
	public static List<ExcelPicture> a(CellRange A_0, IEnumerable<ExcelPicture> A_1)
	{
		List<ExcelPicture> list = new List<ExcelPicture>();
		if (A_1 != null)
		{
			foreach (ExcelPicture excelPicture in A_1)
			{
				if (excelPicture != null && bv.a(excelPicture, A_0) && bv.b(excelPicture.PictureFormat))
				{
					list.Add(excelPicture);
				}
			}
		}
		return list;
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x0003B24C File Offset: 0x0003A24C
	private static bool a(ExcelPicture A_0, CellRange A_1)
	{
		return A_0.TopLeftCell.Row.Index >= A_1.FirstRowIndex && A_0.BottomRightCell.Row.Index <= A_1.LastRowIndex && A_0.TopLeftCell.Column.Index >= A_1.FirstColumnIndex && A_0.BottomRightCell.Column.Index <= A_1.LastColumnIndex;
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x0003B2BE File Offset: 0x0003A2BE
	private static bool b(ExcelPictureFormat A_0)
	{
		return A_0 == ExcelPictureFormat.Gif || A_0 == ExcelPictureFormat.Jpeg || A_0 == ExcelPictureFormat.Png;
	}

	// Token: 0x06000831 RID: 2097 RVA: 0x0003B2D0 File Offset: 0x0003A2D0
	public void a(string A_0)
	{
		string a_ = cj.b((this.c.PicturesDirectoryPath == null) ? string.Empty : this.c.PicturesDirectoryPath, Path.GetDirectoryName(A_0));
		foreach (ExcelPicture excelPicture in this.b)
		{
			if (!this.a.ContainsKey(excelPicture.ImageStream))
			{
				this.a(excelPicture, a_);
			}
		}
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x0003B364 File Offset: 0x0003A364
	private void a(ExcelPicture A_0, string A_1)
	{
		A_0.Image.Save(Path.Combine(A_1, this.b(A_0)), bv.a(A_0.PictureFormat));
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x0003B38C File Offset: 0x0003A38C
	private static ImageFormat a(ExcelPictureFormat A_0)
	{
		switch (A_0)
		{
		case ExcelPictureFormat.Jpeg:
			return ImageFormat.Jpeg;
		case ExcelPictureFormat.Png:
			return ImageFormat.Png;
		case ExcelPictureFormat.Gif:
			return ImageFormat.Gif;
		}
		throw new InvalidOperationException("Unsupported excel picture format.");
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x0003B3D0 File Offset: 0x0003A3D0
	public XmlNode d()
	{
		XmlElement xmlElement = this.c.ExportingXmlDocument.CreateElement("script");
		XmlAttribute xmlAttribute = this.c.ExportingXmlDocument.CreateAttribute("type");
		xmlAttribute.Value = "text/javascript";
		xmlElement.Attributes.Append(xmlAttribute);
		xmlElement.AppendChild(this.c.ExportingXmlDocument.CreateTextNode("/*"));
		xmlElement.AppendChild(this.b());
		xmlElement.AppendChild(this.c.ExportingXmlDocument.CreateTextNode("*/"));
		return xmlElement;
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x0003B467 File Offset: 0x0003A467
	private XmlNode b()
	{
		return this.c.ExportingXmlDocument.CreateCDataSection(this.a());
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x0003B480 File Offset: 0x0003A480
	private string a()
	{
		IndentedTextWriter indentedTextWriter = new IndentedTextWriter(new StringWriter(CultureInfo.InvariantCulture), "\t");
		indentedTextWriter.WriteLine("*/");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("var arrangeImages = function () {");
		indentedTextWriter.WriteLine();
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("var images = [");
		indentedTextWriter.Indent++;
		this.a(indentedTextWriter);
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("];");
		indentedTextWriter.WriteLine();
		indentedTextWriter.WriteLine("var showRowNumbers = {0};", this.c.ShowRowNumbers ? "true" : "false");
		indentedTextWriter.WriteLine("var showColumnLetters = {0};", this.c.ShowColumnLetters ? "true" : "false");
		indentedTextWriter.WriteLine();
		indentedTextWriter.WriteLine("var table = document.getElementsByTagName('table')[0];");
		indentedTextWriter.WriteLine();
		indentedTextWriter.WriteLine("var getElementRectangle = function (element) {");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("var rectangle = { x: 0, y: 0, width: element.offsetWidth, height: element.offsetHeight };");
		indentedTextWriter.WriteLine("do {");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("rectangle.x += element.offsetLeft;");
		indentedTextWriter.WriteLine("rectangle.y += element.offsetTop;");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("} while (element = element.offsetParent);");
		indentedTextWriter.WriteLine("return rectangle;");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("};");
		indentedTextWriter.WriteLine();
		indentedTextWriter.WriteLine("var getAnchorPosition = function (anchor) {");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("var row = table.getElementsByTagName('tr')[anchor.rowIndex + (showRowNumbers ? 1 : 0)];");
		indentedTextWriter.WriteLine("if (!row)");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("return null;");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("var element = row.getElementsByTagName('td')[anchor.columnIndex + (showColumnLetters ? 1 : 0)];");
		indentedTextWriter.WriteLine("if (!element)");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("return null;");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("var rectangle = getElementRectangle(element);");
		indentedTextWriter.WriteLine("return { x: rectangle.x + Math.round(anchor.rowOffset * rectangle.width), y: rectangle.y + Math.round(anchor.columnOffset * rectangle.height) };");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("};");
		indentedTextWriter.WriteLine();
		indentedTextWriter.WriteLine("var arrangeImage = function (imgData, img) {");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("img.data = imgData;");
		indentedTextWriter.WriteLine("img.src = imgData.src;");
		indentedTextWriter.WriteLine("var topLeftPosition = getAnchorPosition(imgData.topLeft);");
		indentedTextWriter.WriteLine("if(topLeftPosition) {");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("img.width = imgData.width;");
		indentedTextWriter.WriteLine("img.height = imgData.height;");
		indentedTextWriter.WriteLine("img.style.position = 'absolute';");
		indentedTextWriter.WriteLine("img.style.zIndex = 1;");
		indentedTextWriter.WriteLine("img.style.left = topLeftPosition.x + 'px';");
		indentedTextWriter.WriteLine("img.style.top = topLeftPosition.y + 'px';");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("}");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("};");
		indentedTextWriter.WriteLine();
		indentedTextWriter.WriteLine("var body = document.getElementsByTagName('body')[0];");
		indentedTextWriter.WriteLine();
		indentedTextWriter.WriteLine("for (var i = 0; i < images.length; ++i) {");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("var imgData = images[i];");
		indentedTextWriter.WriteLine("var img = document.createElement('img');");
		indentedTextWriter.WriteLine("arrangeImage(imgData, img);");
		indentedTextWriter.WriteLine("body.appendChild(img);");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("}");
		indentedTextWriter.WriteLine();
		indentedTextWriter.WriteLine("window.onresize = function() {");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("var imgs = document.getElementsByTagName('img');");
		indentedTextWriter.WriteLine("for (var i = 0; i < imgs.length; ++i) {");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("var img = imgs[i];");
		indentedTextWriter.WriteLine("var imgData = img.data;");
		indentedTextWriter.WriteLine("if (imgData)");
		indentedTextWriter.Indent++;
		indentedTextWriter.WriteLine("arrangeImage(imgData, img);");
		indentedTextWriter.Indent -= 2;
		indentedTextWriter.WriteLine("}");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("};");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("} ();");
		indentedTextWriter.Indent--;
		indentedTextWriter.WriteLine("/*");
		return ((StringWriter)indentedTextWriter.InnerWriter).GetStringBuilder().ToString();
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x0003B908 File Offset: 0x0003A908
	private void a(IndentedTextWriter A_0)
	{
		for (int i = 0; i < this.b.Count; i++)
		{
			A_0.Write(this.d(this.b[i]));
			A_0.WriteLine((i < this.b.Count - 1) ? "," : string.Empty);
		}
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x0003B968 File Offset: 0x0003A968
	private string d(ExcelPicture A_0)
	{
		return "{ " + string.Format("src: '{0}', topLeft: {1}, width: {2}, height: {3}", new object[]
		{
			this.c(A_0),
			bv.c(A_0.TopLeftCell),
			A_0.BoundingRectangle.Width,
			A_0.BoundingRectangle.Height
		}) + " }";
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x0003B9DA File Offset: 0x0003A9DA
	private string c(ExcelPicture A_0)
	{
		if (!string.IsNullOrEmpty(this.c.PicturesDirectoryImgSrcPath))
		{
			return this.c.PicturesDirectoryImgSrcPath + '/' + this.b(A_0);
		}
		return this.b(A_0);
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x0003BA14 File Offset: 0x0003AA14
	private string b(ExcelPicture A_0)
	{
		string result;
		if (this.a.TryGetValue(A_0.ImageStream, out result))
		{
			return result;
		}
		return this.a[A_0.ImageStream] = string.Format("Image{0}.{1}", this.a.Count + 1, A_0.PictureFormat.ToString().ToLowerInvariant());
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x0003BA80 File Offset: 0x0003AA80
	private static string c(AnchorCell A_0)
	{
		return "{ " + string.Format("rowIndex: {0}, columnIndex: {1}, rowOffset: {2}, columnOffset: {3}", new object[]
		{
			A_0.Row.Index,
			A_0.Column.Index,
			bv.b(A_0),
			bv.a(A_0)
		}) + " }";
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x0003BAF0 File Offset: 0x0003AAF0
	private static double b(AnchorCell A_0)
	{
		return bv.a(A_0.Row.Height, 630.5, A_0.RowOffset);
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x0003BB11 File Offset: 0x0003AB11
	private static double a(AnchorCell A_0)
	{
		return bv.a(A_0.Column.Width, 260.044922, A_0.ColumnOffset);
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x0003BB32 File Offset: 0x0003AB32
	private static double a(int A_0, double A_1, long A_2)
	{
		return Math.Round((double)A_2 / ((double)A_0 * A_1), 3);
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x0003BB44 File Offset: 0x0003AB44
	public XmlNode c()
	{
		XmlElement xmlElement = this.c.ExportingXmlDocument.CreateElement("noscript");
		foreach (ExcelPicture a_ in this.b)
		{
			xmlElement.AppendChild(this.a(a_));
		}
		return xmlElement;
	}

	// Token: 0x06000840 RID: 2112 RVA: 0x0003BBB8 File Offset: 0x0003ABB8
	private XmlNode a(ExcelPicture A_0)
	{
		XmlDocument exportingXmlDocument = this.c.ExportingXmlDocument;
		XmlNode xmlNode = exportingXmlDocument.CreateNode(XmlNodeType.Element, "img", string.Empty);
		xmlNode.Attributes.Append(exportingXmlDocument.CreateAttribute("src")).Value = this.c(A_0);
		xmlNode.Attributes.Append(exportingXmlDocument.CreateAttribute("width")).Value = A_0.BoundingRectangle.Width.ToString();
		xmlNode.Attributes.Append(exportingXmlDocument.CreateAttribute("height")).Value = A_0.BoundingRectangle.Height.ToString();
		xmlNode.Attributes.Append(exportingXmlDocument.CreateAttribute("style")).Value = string.Format("position: absolute; z-index: 1; left: {0}px; top: {1}px;", A_0.BoundingRectangle.Left, A_0.BoundingRectangle.Top);
		return xmlNode;
	}

	// Token: 0x04000575 RID: 1397
	private readonly IDictionary<Stream, string> a = new Dictionary<Stream, string>();

	// Token: 0x04000576 RID: 1398
	private readonly List<ExcelPicture> b;

	// Token: 0x04000577 RID: 1399
	private readonly HtmlExporterOptions c;

	// Token: 0x04000578 RID: 1400
	private readonly CellRange d;
}
