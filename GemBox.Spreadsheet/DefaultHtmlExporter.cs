using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Xml;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200017D RID: 381
	public sealed class DefaultHtmlExporter
	{
		// Token: 0x06000C3C RID: 3132 RVA: 0x00046914 File Offset: 0x00045914
		private DefaultHtmlExporter()
		{
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0004691C File Offset: 0x0004591C
		public static string DefaultCellValueToHtml(ExcelCell cell, HtmlExportPosition position)
		{
			if (cell != null && cell.Value != null)
			{
				return cell.Value.ToString();
			}
			return string.Empty;
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0004693C File Offset: 0x0004593C
		public static string DefaultCellStyleToHtml(ExcelCell cell, HtmlExportPosition position)
		{
			string result = string.Empty;
			if (cell != null && cell.Style != null && (!cell.Style.IsDefault || (cell.Value != null && cj.a(cell.Value.GetType()))))
			{
				CellStyle cellStyle = CellStyle.a(position.Range.Parent.Parent.Parent.RowColumnResolutionMethod, position.SheetRow, position.SheetColumn, null, cell.Style);
				result = DefaultHtmlExporter.a(cellStyle.Element, true, cell.Value);
			}
			return result;
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x000469C8 File Offset: 0x000459C8
		internal static string a(d0 A_0, bool A_1, object A_2)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			bool flag5 = true;
			bool flag6 = true;
			bool flag7 = true;
			bool flag8 = true;
			Color f = A_0.f;
			c7 n = A_0.n;
			Color color = n.d;
			string str = n.b;
			int num = n.c;
			int e = n.e;
			bool f2 = n.f;
			bool g = n.g;
			UnderlineStyle i = n.i;
			if (A_1)
			{
				d0 d = (d0)A_0.b().b();
				c7 n2 = d.n;
				flag = (color != n2.d);
				flag2 = (str != n2.b);
				flag3 = (num != n2.c);
				flag4 = (e != n2.e);
				flag6 = (A_0.c != d.c);
				flag7 = (A_0.b != d.b || A_0.b == HorizontalAlignmentStyle.General);
				flag8 = (f2 != n2.f);
				if (i == n2.i && g == n2.g)
				{
					flag5 = false;
				}
			}
			if (A_0.d != FillPatternStyle.None)
			{
				stringBuilder.Append("background-color:#" + cj.b(f) + ";");
			}
			if (flag)
			{
				stringBuilder.Append("color:#" + cj.b(color) + ";");
			}
			if (flag2)
			{
				stringBuilder.Append("font-family:" + str + ";");
			}
			if (flag3)
			{
				stringBuilder.Append("font-size:" + (num / DefaultHtmlExporter.b).ToString() + "px;");
			}
			if (flag4)
			{
				stringBuilder.Append("font-weight:" + e + ";");
			}
			if (flag8)
			{
				if (f2)
				{
					stringBuilder.Append("font-style:italic;");
				}
				else
				{
					stringBuilder.Append("font-style:none;");
				}
			}
			if (flag5)
			{
				if (g)
				{
					stringBuilder.Append("text-decoration:line-through;");
				}
				else if (i != UnderlineStyle.None)
				{
					stringBuilder.Append("text-decoration:underline;");
				}
			}
			if (flag7)
			{
				stringBuilder.Append("text-align:" + DefaultHtmlExporter.a(A_0.b, A_2) + ";");
			}
			if (flag6)
			{
				stringBuilder.Append("vertical-align:" + DefaultHtmlExporter.a(A_0.c) + ";");
			}
			if (A_0.h == 255)
			{
				stringBuilder.Append("writing-mode:tb-rl;");
			}
			stringBuilder.Append(DefaultHtmlExporter.a(A_0));
			return stringBuilder.ToString();
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00046C64 File Offset: 0x00045C64
		private static string a(d0 A_0)
		{
			MultipleBorders q = A_0.q;
			if (q != MultipleBorders.None)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < 4; i++)
				{
					IndividualBorder a_ = (IndividualBorder)i;
					if ((q & CellBorder.b(a_)) != MultipleBorders.None)
					{
						stringBuilder.Append("border-" + DefaultHtmlExporter.a[i] + ":");
						switch (A_0.p[i])
						{
						case LineStyle.Thin:
							stringBuilder.Append("thin solid");
							break;
						case LineStyle.Medium:
							stringBuilder.Append("medium solid");
							break;
						case LineStyle.Dashed:
						case LineStyle.DashDot:
							stringBuilder.Append("thin dashed");
							break;
						case LineStyle.Dotted:
						case LineStyle.Hair:
						case LineStyle.DashDotDot:
							stringBuilder.Append("thin dotted");
							break;
						case LineStyle.Thick:
							stringBuilder.Append("thick solid");
							break;
						case LineStyle.DoubleLine:
							stringBuilder.Append("medium double");
							break;
						case LineStyle.MediumDashed:
						case LineStyle.MediumDashDot:
						case LineStyle.SlantedDashDot:
							stringBuilder.Append("medium dashed");
							break;
						case LineStyle.MediumDashDotDot:
							stringBuilder.Append("medium dotted");
							break;
						}
						stringBuilder.Append(" #" + cj.b(A_0.o[i]) + ";");
					}
				}
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00046DB0 File Offset: 0x00045DB0
		private static string a(VerticalAlignmentStyle A_0)
		{
			switch (A_0)
			{
			case VerticalAlignmentStyle.Top:
				return "top";
			case VerticalAlignmentStyle.Center:
				return "middle";
			default:
				return "bottom";
			}
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00046DE0 File Offset: 0x00045DE0
		private static string a(HorizontalAlignmentStyle A_0, object A_1)
		{
			switch (A_0)
			{
			case HorizontalAlignmentStyle.General:
				if (A_1 != null && cj.a(A_1.GetType()))
				{
					return "right";
				}
				return "left";
			case HorizontalAlignmentStyle.Left:
				return "left";
			case HorizontalAlignmentStyle.Right:
				return "right";
			case HorizontalAlignmentStyle.Justify:
				return "justify";
			}
			return "center";
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00046E44 File Offset: 0x00045E44
		public static XmlNode DefaultCellToHtml(HtmlExporterOptions options, ExcelCell cell, HtmlExportPosition position)
		{
			int num = 0;
			int num2 = 0;
			if (cell == null || cell.MergedRange == null || DefaultHtmlExporter.a(cell, position.SheetRow.Index, position.SheetColumn.Index, position.Range, out num, out num2, options))
			{
				XmlDocument exportingXmlDocument = options.ExportingXmlDocument;
				XmlNode xmlNode = exportingXmlDocument.CreateNode(XmlNodeType.Element, "td", null);
				string text = options.MethodCellStyleToHtml(cell, position);
				string a_ = options.MethodCellValueToHtml(cell, position);
				if (text != null && text.Length != 0)
				{
					cj.a(xmlNode, options.ExportingXmlDocument, "style", text);
				}
				if (num > 1)
				{
					cj.a(xmlNode, options.ExportingXmlDocument, "rowspan", num.ToString());
				}
				if (num2 > 1)
				{
					cj.a(xmlNode, options.ExportingXmlDocument, "colspan", num2.ToString());
				}
				if (cell != null && cell.HasHyperlink && cell.Hyperlink.IsExternal)
				{
					XmlNode xmlNode2 = exportingXmlDocument.CreateNode(XmlNodeType.Element, "a", null);
					cj.a(xmlNode2, exportingXmlDocument, "href", cell.Hyperlink.Location);
					DefaultHtmlExporter.a(exportingXmlDocument, a_, xmlNode2);
					xmlNode.AppendChild(xmlNode2);
				}
				else
				{
					DefaultHtmlExporter.a(exportingXmlDocument, a_, xmlNode);
				}
				return xmlNode;
			}
			return null;
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00046F78 File Offset: 0x00045F78
		private static void a(XmlDocument A_0, string A_1, XmlNode A_2)
		{
			bool flag = true;
			foreach (string text in A_1.Split(new char[]
			{
				'\n'
			}))
			{
				if (!flag)
				{
					A_2.AppendChild(A_0.CreateNode(XmlNodeType.Element, "br", ""));
				}
				else
				{
					flag = false;
				}
				A_2.AppendChild(A_0.CreateTextNode(text));
			}
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00046FDF File Offset: 0x00045FDF
		public static XmlNode DefaultRowNumberToHtml(HtmlExporterOptions options, ExcelRow row, CellRange range, int htmlRowIndex)
		{
			return cj.a(options.ExportingXmlDocument, "td", htmlRowIndex.ToString());
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00046FF8 File Offset: 0x00045FF8
		public static XmlNode DefaultRowToHtml(HtmlExporterOptions options, ExcelRow row, CellRange range, int htmlRowIndex)
		{
			ExcelFile excelFile = range.Parent.Parent.Parent;
			if (row.Index >= range.Parent.Parent.Parent.y - excelFile.z)
			{
				return null;
			}
			if (!row.Hidden || options.ExportHiddenRows)
			{
				int count = row.AllocatedCells.Count;
				ExcelColumnCollection columns = range.Parent.Columns;
				XmlNode xmlNode = options.ExportingXmlDocument.CreateNode(XmlNodeType.Element, "tr", null);
				HtmlExportPosition htmlExportPosition = new HtmlExportPosition(range, row, columns[range.FirstColumnIndex], row.Index - range.FirstRowIndex, 0);
				if (row.Height != ((ExcelRowCollection)row.Parent).Parent.DefaultRowHeight)
				{
					cj.a(xmlNode, options.ExportingXmlDocument, "style", "height:" + (row.Height / DefaultHtmlExporter.d).ToString() + "px;");
				}
				if (options.ShowRowNumbers)
				{
					cj.a(xmlNode, options.MethodRowNumberToHtml(options, row, range, htmlRowIndex));
				}
				for (int i = range.FirstColumnIndex; i <= range.LastColumnIndex; i++)
				{
					ExcelColumn a_ = columns[i];
					if (DefaultHtmlExporter.a(a_, options))
					{
						ExcelCell cell = null;
						htmlExportPosition.d = a_;
						if (i < count)
						{
							cell = row.AllocatedCells[i];
						}
						XmlNode a_2 = options.MethodCellToHtml(options, cell, htmlExportPosition);
						cj.a(xmlNode, a_2);
					}
					htmlExportPosition.e++;
				}
				return xmlNode;
			}
			return null;
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00047184 File Offset: 0x00046184
		private static bool a(ExcelCell A_0, int A_1, int A_2, CellRange A_3, out int A_4, out int A_5, HtmlExporterOptions A_6)
		{
			int num = 0;
			int num2 = 0;
			CellRange mergedRange = A_0.MergedRange;
			ExcelRowCollection rows = A_3.Parent.Rows;
			ExcelColumnCollection columns = A_3.Parent.Columns;
			A_4 = 0;
			A_5 = 0;
			int num3;
			if (mergedRange.FirstRowIndex < A_3.FirstRowIndex)
			{
				num3 = A_3.FirstRowIndex;
			}
			else
			{
				num3 = mergedRange.FirstRowIndex;
			}
			int num4;
			if (mergedRange.FirstColumnIndex < A_3.FirstColumnIndex)
			{
				num4 = A_3.FirstColumnIndex;
			}
			else
			{
				num4 = mergedRange.FirstColumnIndex;
			}
			int lastRowIndex;
			if (mergedRange.LastRowIndex > A_3.LastRowIndex)
			{
				lastRowIndex = A_3.LastRowIndex;
			}
			else
			{
				lastRowIndex = mergedRange.LastRowIndex;
			}
			int lastColumnIndex;
			if (mergedRange.LastColumnIndex > A_3.LastColumnIndex)
			{
				lastColumnIndex = A_3.LastColumnIndex;
			}
			else
			{
				lastColumnIndex = mergedRange.LastColumnIndex;
			}
			if (!A_6.ExportHiddenRows)
			{
				for (int i = num3; i <= lastRowIndex; i++)
				{
					if (rows[i].Hidden)
					{
						if (i == num3)
						{
							num3++;
						}
						else
						{
							num++;
						}
					}
				}
			}
			if (!A_6.ExportHiddenColumns)
			{
				for (int i = num4; i <= lastColumnIndex; i++)
				{
					if (columns[i].Hidden)
					{
						if (i == num4)
						{
							num4++;
						}
						else
						{
							num2++;
						}
					}
				}
			}
			if (A_1 != num3 || A_2 != num4)
			{
				return false;
			}
			A_4 = lastRowIndex - num3 - num + 1;
			A_5 = lastColumnIndex - num4 - num2 + 1;
			return true;
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x000472CE File Offset: 0x000462CE
		public static XmlNode DefaultColumnLetterToHtml(HtmlExporterOptions options, ExcelColumn column, int htmlColumnIndex)
		{
			if (DefaultHtmlExporter.a(column, options))
			{
				return cj.a(options.ExportingXmlDocument, "td", ExcelColumnCollection.ColumnIndexToName(htmlColumnIndex));
			}
			return null;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x000472F4 File Offset: 0x000462F4
		public static XmlNode DefaultColumnLettersToHtml(HtmlExporterOptions options, ExcelColumn startColumn, ExcelColumn endColumn)
		{
			XmlDocument exportingXmlDocument = options.ExportingXmlDocument;
			XmlNode xmlNode = exportingXmlDocument.CreateNode(XmlNodeType.Element, "tr", null);
			ExcelColumnCollection excelColumnCollection = startColumn.Parent as ExcelColumnCollection;
			cj.a(xmlNode, exportingXmlDocument, "style", "background-color:#E7E7E7;text-align:center;border: 1px solid black;font-family:helvetica,arial;font-size:10pt;");
			if (options.ShowRowNumbers)
			{
				xmlNode.AppendChild(exportingXmlDocument.CreateNode(XmlNodeType.Element, "td", null));
			}
			for (int i = startColumn.Index; i <= endColumn.Index; i++)
			{
				cj.a(xmlNode, options.MethodColumnLetterToHtml(options, excelColumnCollection[i], i - startColumn.Index));
			}
			return xmlNode;
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00047388 File Offset: 0x00046388
		public static XmlNode DefaultTableToHtml(HtmlExporterOptions options, CellRange range)
		{
			int num = 0;
			int num2 = -1;
			int num3 = 0;
			ExcelFile excelFile = range.Parent.Parent.Parent;
			XmlDocument exportingXmlDocument = options.ExportingXmlDocument;
			XmlNode xmlNode = exportingXmlDocument.CreateNode(XmlNodeType.Element, "table", null);
			string text = "border-collapse:collapse;" + DefaultHtmlExporter.a((d0)excelFile.CellStyleCache.b(), false, null);
			if (range != null)
			{
				if (range.LastRowIndex > excelFile.y - range.Parent.Parent.Parent.z)
				{
					range = new CellRange(range.Parent, range.FirstRowIndex, range.FirstColumnIndex, excelFile.y - range.Parent.Parent.Parent.z, range.LastColumnIndex);
				}
				int firstColumnIndex = range.FirstColumnIndex;
				int lastColumnIndex = range.LastColumnIndex;
				ExcelWorksheet excelWorksheet = range.Parent;
				ExcelColumnCollection columns = excelWorksheet.Columns;
				ExcelRowCollection rows = excelWorksheet.Rows;
				if (options.ShowGridLines)
				{
					cj.a(xmlNode, exportingXmlDocument, "border", "1");
				}
				if (options.ShowGridLines)
				{
					text += "border:1px solid silver;";
				}
				if (options.ShowRowNumbers)
				{
					XmlNode xmlNode2 = exportingXmlDocument.CreateNode(XmlNodeType.Element, "col", null);
					cj.a(xmlNode2, exportingXmlDocument, "style", "background-color:#E7E7E7;border: 1px solid black;");
					xmlNode.AppendChild(xmlNode2);
					num = (int)(Math.Log10((double)(range.FirstRowIndex - range.LastRowIndex)) + 1.0) * 256;
				}
				int i;
				for (i = firstColumnIndex; i <= lastColumnIndex; i++)
				{
					ExcelColumn excelColumn = columns[i];
					int width = excelColumn.Width;
					if (DefaultHtmlExporter.a(excelColumn, options))
					{
						num += width;
						if (width != num2)
						{
							DefaultHtmlExporter.a(exportingXmlDocument, xmlNode, num2 / DefaultHtmlExporter.c, num3);
							num3 = 1;
						}
						else
						{
							num3++;
						}
						num2 = width;
					}
				}
				DefaultHtmlExporter.a(exportingXmlDocument, xmlNode, num2 / DefaultHtmlExporter.c, num3);
				if (!options.CalculateTableWidth)
				{
					text = text + "width:" + (num / DefaultHtmlExporter.c).ToString() + "px;";
				}
				cj.a(xmlNode, exportingXmlDocument, "style", text);
				if (options.ShowColumnLetters)
				{
					cj.a(xmlNode, options.MethodColumnLettersToHtml(options, columns[firstColumnIndex], columns[lastColumnIndex]));
				}
				i = range.FirstRowIndex;
				int num4 = 1;
				while (i <= range.LastRowIndex)
				{
					cj.a(xmlNode, options.MethodRowToHtml(options, rows[i], range, num4));
					i++;
					num4++;
				}
			}
			return xmlNode;
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00047610 File Offset: 0x00046610
		private static bool a(ExcelColumn A_0, HtmlExporterOptions A_1)
		{
			return !A_0.Hidden || A_1.ExportHiddenColumns;
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x00047628 File Offset: 0x00046628
		private static void a(XmlDocument A_0, XmlNode A_1, int A_2, int A_3)
		{
			if (A_3 > 0)
			{
				XmlNode xmlNode = A_0.CreateNode(XmlNodeType.Element, "col", null);
				cj.a(xmlNode, A_0, "style", "width:" + A_2.ToString() + "px");
				if (A_3 > 1)
				{
					cj.a(xmlNode, A_0, "span", A_3.ToString());
				}
				A_1.AppendChild(xmlNode);
			}
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00047688 File Offset: 0x00046688
		public static XmlDocument DefaultPageToHtml(HtmlExporterOptions options, CellRange range)
		{
			XmlDocument exportingXmlDocument = options.ExportingXmlDocument;
			XmlNode xmlNode = exportingXmlDocument.CreateNode(XmlNodeType.Element, "html", null);
			XmlNode xmlNode2 = exportingXmlDocument.CreateNode(XmlNodeType.Element, "head", null);
			XmlNode xmlNode3 = exportingXmlDocument.CreateNode(XmlNodeType.Element, "title", null);
			XmlNode xmlNode4 = exportingXmlDocument.CreateNode(XmlNodeType.Element, "body", null);
			XmlNode xmlNode5 = exportingXmlDocument.CreateNode(XmlNodeType.Element, "meta", null);
			cj.a(xmlNode5, exportingXmlDocument, "http-equiv", "Content-Type");
			cj.a(xmlNode5, exportingXmlDocument, "content", "text/html; charset=UTF-8");
			exportingXmlDocument.AppendChild(exportingXmlDocument.CreateXmlDeclaration("1.0", "utf-8", "yes"));
			exportingXmlDocument.XmlResolver = null;
			exportingXmlDocument.AppendChild(exportingXmlDocument.CreateDocumentType("html", "-//W3C//DTD XHTML 1.0 Strict//EN", "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd", null));
			cj.a(xmlNode, exportingXmlDocument, "xmlns", "http://www.w3.org/1999/xhtml");
			if (range != null)
			{
				ExcelFile excelFile = range.Parent.Parent.Parent;
				if (range.LastRowIndex >= excelFile.y - excelFile.z)
				{
					range = new CellRange(range.Parent, range.FirstRowIndex, range.FirstColumnIndex, excelFile.y - excelFile.z, range.LastColumnIndex);
				}
				xmlNode3.InnerText = range.Parent.Name;
				xmlNode2.AppendChild(xmlNode3);
				xmlNode2.AppendChild(xmlNode5);
				xmlNode4.AppendChild(options.MethodTableToHtml(options, range));
				if (options.ExportPictures)
				{
					List<ExcelPicture> list = bv.a(range, range.Parent.Pictures);
					if (list.Count > 0)
					{
						bv bv = new bv(list, options, range);
						bv.a(null);
						xmlNode4.AppendChild(bv.d());
						xmlNode4.AppendChild(bv.c());
					}
				}
				xmlNode.AppendChild(xmlNode2);
				xmlNode.AppendChild(xmlNode4);
			}
			exportingXmlDocument.AppendChild(xmlNode);
			return exportingXmlDocument;
		}

		// Token: 0x0400083B RID: 2107
		private static string[] a = new string[]
		{
			"top",
			"bottom",
			"left",
			"right"
		};

		// Token: 0x0400083C RID: 2108
		private static int b = 15;

		// Token: 0x0400083D RID: 2109
		private static int c = 32;

		// Token: 0x0400083E RID: 2110
		private static int d = 15;
	}
}
