using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x020000AE RID: 174
internal class a3 : ds, IDisposable
{
	// Token: 0x060005D2 RID: 1490 RVA: 0x00028D48 File Offset: 0x00027D48
	public a3(b0 A_0, ExcelFile A_1) : base(A_0, A_1)
	{
		this.h();
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x00028DBA File Offset: 0x00027DBA
	public override void a()
	{
		this.b.CellStyleCache.a();
		this.g();
		this.f();
		this.i();
		this.e();
		this.d();
		this.c();
		this.b();
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x00028DF8 File Offset: 0x00027DF8
	private new void i()
	{
		Stream stream = this.a.b("/mimetype", string.Empty);
		this.o.Add(stream);
		StreamWriter streamWriter = new StreamWriter(stream);
		streamWriter.Write("application/vnd.oasis.opendocument.spreadsheet");
		streamWriter.Flush();
	}

	// Token: 0x060005D5 RID: 1493 RVA: 0x00028E40 File Offset: 0x00027E40
	private new void h()
	{
		Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("GemBox.Spreadsheet.OpenDocument.Template.OdsWriteDirectorConfiguration.xml");
		this.f = new XmlDocument();
		this.f.Load(manifestResourceStream);
		this.g = new XmlNamespaceManager(this.f.NameTable);
		foreach (object obj in this.f.DocumentElement.Attributes)
		{
			XmlNode xmlNode = (XmlNode)obj;
			string[] array = xmlNode.Name.Split(new char[]
			{
				':'
			});
			if (array[0] == "xmlns")
			{
				this.g.AddNamespace(array[1], xmlNode.Value);
			}
		}
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x00028F1C File Offset: 0x00027F1C
	private new void g()
	{
		if (this.b.Worksheets.Count == 0)
		{
			throw new Exception("Workbook must contain at least one worksheet. Use ExcelFile.Worksheets.Add() method to create a new worksheet.");
		}
		foreach (ExcelWorksheet excelWorksheet in this.b.Worksheets)
		{
			ExcelCell excelCell = excelWorksheet.Cells[0, 0];
		}
		foreach (DefinedName definedName in this.b.DefinedNames)
		{
			if (definedName.Name == "_xlnm.Print_Titles")
			{
				string key;
				int[][] value = a3.a(definedName.Value, out key);
				this.j[key] = value;
			}
		}
		foreach (ExcelWorksheet excelWorksheet2 in this.b.Worksheets)
		{
			foreach (NamedRange namedRange in excelWorksheet2.NamedRanges)
			{
				if (namedRange.Name == "_xlnm.Print_Titles")
				{
					this.j[excelWorksheet2.Name] = a3.a(namedRange);
					break;
				}
			}
		}
		foreach (KeyValuePair<string, int[][]> keyValuePair in this.j)
		{
			int[] array = keyValuePair.Value[0];
			int[] array2 = keyValuePair.Value[1];
			ExcelWorksheet excelWorksheet3 = this.b.Worksheets[keyValuePair.Key];
			if (array != null)
			{
				ExcelRow excelRow = excelWorksheet3.Rows[array[1]];
			}
			if (array2 != null)
			{
				ExcelColumn excelColumn = excelWorksheet3.Columns[array2[1]];
			}
		}
		foreach (ExcelWorksheet excelWorksheet4 in this.b.Worksheets)
		{
			int num = a3.a(excelWorksheet4.HorizontalPageBreaks);
			if (num > -1 && num <= excelWorksheet4.Rows.Count + 100)
			{
				ExcelRow excelRow2 = excelWorksheet4.Rows[num];
			}
			num = a3.a(excelWorksheet4.VerticalPageBreaks);
			if (num >= excelWorksheet4.Columns.Count)
			{
				ExcelColumn excelColumn2 = excelWorksheet4.Columns[num];
			}
		}
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x000291E8 File Offset: 0x000281E8
	private new static int a(PageBreakCollection A_0)
	{
		int num = -1;
		foreach (object obj in A_0)
		{
			PageBreak pageBreak = (PageBreak)obj;
			if (pageBreak.a > num)
			{
				num = pageBreak.a;
			}
		}
		return num;
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00029248 File Offset: 0x00028248
	private new static int[][] a(string A_0, out string A_1)
	{
		int[][] array = new int[2][];
		a3.a(out A_1, out array[0], out array[1], A_0);
		return array;
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x00029274 File Offset: 0x00028274
	private new static int[][] a(NamedRange A_0)
	{
		int[][] array = new int[2][];
		CellRange range = A_0.Range;
		if (range.LastColumnIndex > range.LastRowIndex)
		{
			array[0] = new int[]
			{
				range.FirstRowIndex,
				range.LastRowIndex
			};
		}
		else
		{
			array[1] = new int[]
			{
				range.FirstColumnIndex,
				range.LastColumnIndex
			};
		}
		return array;
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x000292DC File Offset: 0x000282DC
	private new void f()
	{
		string defaultFontName = this.b.DefaultFontName;
		this.h.b[defaultFontName] = defaultFontName;
		ExcelWorksheetCollection worksheets = this.b.Worksheets;
		for (int i = 0; i < worksheets.Count; i++)
		{
			this.b(worksheets[i]);
		}
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x00029334 File Offset: 0x00028334
	private new void b(ExcelWorksheet A_0)
	{
		string text;
		this.a(A_0, out text);
		this.b(new ds.f(A_0)
		{
			d = 
			{
				a = text
			}
		});
		foreach (ExcelColumn a_ in A_0.Columns)
		{
			this.b(new ds.f(a_));
		}
		foreach (ExcelRow excelRow in A_0.Rows)
		{
			this.b(new ds.f(excelRow));
			this.b(new ds.f(excelRow.Style));
			this.a(excelRow);
		}
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x0002940C File Offset: 0x0002840C
	private new void a(ExcelRow A_0)
	{
		ds.f f = null;
		foreach (ExcelCell a_ in A_0.AllocatedCells)
		{
			ds.f f2 = new ds.f(a_);
			if (f == null || !f2.Equals(f))
			{
				f = f2;
				this.b(f2);
			}
		}
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x00029470 File Offset: 0x00028470
	private new void b(ds.f A_0)
	{
		if (A_0.b != null)
		{
			ExcelFont font = A_0.b.Font;
			this.h.b[font.Name] = font.Name;
		}
		if (!this.h.a.ContainsKey(A_0))
		{
			this.h.a.Add(A_0, this.m.a(A_0.a));
		}
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x000294E4 File Offset: 0x000284E4
	private new void a(ExcelWorksheet A_0, out string A_1)
	{
		Dictionary<ExcelPrintOptions, string> dictionary = this.h.c;
		ExcelPrintOptions printOptions = A_0.PrintOptions;
		if (!dictionary.ContainsKey(printOptions))
		{
			dictionary.Add(printOptions, this.m.a());
		}
		Dictionary<ds.g, string> dictionary2 = this.h.d;
		ds.g key = this.a(A_0);
		if (!dictionary2.TryGetValue(key, out A_1))
		{
			A_1 = this.m.a();
			dictionary2.Add(key, A_1);
		}
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x00029554 File Offset: 0x00028554
	private new ds.g a(ExcelWorksheet A_0)
	{
		return new ds.g
		{
			b = (A_0.HasHeadersFooters ? A_0.HeadersFooters : null),
			a = this.h.c[A_0.PrintOptions]
		};
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x0002959C File Offset: 0x0002859C
	private new void e()
	{
		XmlTextWriter xmlTextWriter = this.a("/styles.xml", "text/xml");
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteStartElement("office:document-styles");
		this.h(xmlTextWriter);
		this.g(xmlTextWriter);
		this.l(xmlTextWriter);
		this.k(xmlTextWriter);
		this.i(xmlTextWriter);
		xmlTextWriter.WriteEndElement();
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x000295F4 File Offset: 0x000285F4
	private new void l(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("office:styles");
		XmlNode xmlNode = this.a("officeStyles");
		this.a(xmlNode.SelectSingleNode("style:default-style[@style:family='table-cell']/style:text-properties", this.g));
		a3.a(A_0, xmlNode);
		A_0.WriteEndElement();
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x0002963C File Offset: 0x0002863C
	private new void a(XmlNode A_0)
	{
		A_0.RemoveAll();
		XmlAttribute xmlAttribute = this.f.CreateAttribute("style:font-name", this.g.LookupNamespace("style"));
		xmlAttribute.Value = this.h.b[this.b.DefaultFontName];
		A_0.Attributes.Append(xmlAttribute);
		XmlAttribute xmlAttribute2 = this.f.CreateAttribute("fo:font-size", this.g.LookupNamespace("fo"));
		xmlAttribute2.Value = new e2((double)this.b.DefaultFontSize, 6).b(4);
		A_0.Attributes.Append(xmlAttribute2);
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x000296EA File Offset: 0x000286EA
	private new void k(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("office:automatic-styles");
		this.j(A_0);
		A_0.WriteEndElement();
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x00029704 File Offset: 0x00028704
	private new void j(XmlTextWriter A_0)
	{
		foreach (KeyValuePair<ExcelPrintOptions, string> keyValuePair in this.h.c)
		{
			this.a(A_0, keyValuePair.Key, keyValuePair.Value);
		}
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x0002976C File Offset: 0x0002876C
	private new void a(XmlTextWriter A_0, ExcelPrintOptions A_1, string A_2)
	{
		A_0.WriteStartElement("style:page-layout");
		A_0.WriteAttributeString("style:name", A_2);
		this.b(A_0, A_1);
		this.a(A_0, A_1, true);
		this.a(A_0, A_1, false);
		A_0.WriteEndElement();
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x000297A8 File Offset: 0x000287A8
	private new void b(XmlTextWriter A_0, ExcelPrintOptions A_1)
	{
		A_0.WriteStartElement("style:page-layout-properties");
		A_0.WriteAttributeString("style:writing-mode", "lr-tb");
		if (!A_1.Portrait)
		{
			A_0.WriteAttributeString("style:print-orientation", "landscape");
		}
		e2 e;
		e2 e2;
		a3.a(A_1.PaperSize, A_1.Portrait, out e, out e2);
		if (e != null && e2 != null)
		{
			A_0.WriteAttributeString("fo:page-width", e.b(this.k));
			A_0.WriteAttributeString("fo:page-height", e2.b(this.k));
		}
		A_0.WriteAttributeString("fo:margin-top", new e2(A_1.HeaderMargin, 0).b(this.k));
		A_0.WriteAttributeString("fo:margin-bottom", new e2(A_1.FooterMargin, 0).b(this.k));
		A_0.WriteAttributeString("fo:margin-left", new e2(A_1.LeftMargin, 0).b(this.k));
		A_0.WriteAttributeString("fo:margin-right", new e2(A_1.RightMargin, 0).b(this.k));
		if (A_1.UseStartPageNumber)
		{
			A_0.WriteAttributeString("style:first-page-number", A_1.StartPageNumber.ToString(CultureInfo.InvariantCulture));
		}
		if (A_1.PrintPagesInRows)
		{
			A_0.WriteAttributeString("style:print-page-order", "ltr");
		}
		a3.a(A_0, A_1);
		if (A_1.FitWorksheetHeightToPages > 0 && A_1.FitWorksheetWidthToPages > 0)
		{
			A_0.WriteAttributeString("style:scale-to-X", A_1.FitWorksheetWidthToPages.ToString(CultureInfo.InvariantCulture));
			A_0.WriteAttributeString("style:scale-to-Y", A_1.FitWorksheetHeightToPages.ToString(CultureInfo.InvariantCulture));
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x00029954 File Offset: 0x00028954
	private new static void a(XmlTextWriter A_0, ExcelPrintOptions A_1)
	{
		string text = "charts drawings objects zero-values";
		bool flag = false;
		if (A_1.PrintCellNotes || A_1.PrintNotesSheetEnd)
		{
			flag = true;
			text += " annotations";
		}
		if (A_1.PrintHeadings)
		{
			flag = true;
			text += " headers";
		}
		if (A_1.PrintGridlines)
		{
			flag = true;
			text += " grid";
		}
		if (flag)
		{
			A_0.WriteAttributeString("style:print", text);
		}
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x000299C4 File Offset: 0x000289C4
	private new void a(XmlTextWriter A_0, ExcelPrintOptions A_1, bool A_2)
	{
		string localName = A_2 ? "style:header-style" : "style:footer-style";
		A_0.WriteStartElement(localName);
		A_0.WriteStartElement("style:header-footer-properties");
		double a_ = A_2 ? (A_1.TopMargin - A_1.HeaderMargin) : (A_1.BottomMargin - A_1.FooterMargin);
		A_0.WriteAttributeString("fo:min-height", new e2(a_, 0).b(this.k));
		A_0.WriteAttributeString("fo:margin-left", new e2().b(this.k));
		A_0.WriteAttributeString("fo:margin-right", new e2().b(this.k));
		A_0.WriteAttributeString(A_2 ? "fo:margin-bottom" : "fo:margin-top", new e2().b(this.k));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x00029A98 File Offset: 0x00028A98
	private new void i(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("office:master-styles");
		foreach (KeyValuePair<ds.g, string> keyValuePair in this.h.d)
		{
			this.a(A_0, keyValuePair.Key, keyValuePair.Value);
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x00029B10 File Offset: 0x00028B10
	private new void a(XmlTextWriter A_0, ds.g A_1, string A_2)
	{
		A_0.WriteStartElement("style:master-page");
		A_0.WriteAttributeString("style:name", A_2);
		A_0.WriteAttributeString("style:page-layout-name", A_1.a);
		SheetHeaderFooter sheetHeaderFooter = A_1.b;
		if (sheetHeaderFooter != null)
		{
			this.a(A_0, "style:header", sheetHeaderFooter.Header, sheetHeaderFooter.Header != null);
			this.a(A_0, "style:header-left", sheetHeaderFooter.EvenHeader, sheetHeaderFooter.DifferentOddEven);
			this.a(A_0, "style:footer", sheetHeaderFooter.Footer, sheetHeaderFooter.Footer != null);
			this.a(A_0, "style:footer-left", sheetHeaderFooter.EvenFooter, sheetHeaderFooter.DifferentOddEven);
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x00029BC4 File Offset: 0x00028BC4
	private new void a(XmlTextWriter A_0, string A_1, string A_2, bool A_3)
	{
		A_0.WriteStartElement(A_1);
		if (A_3 && A_2 != null)
		{
			string text = a3.a(A_2, "&L", new string[]
			{
				"&C",
				"&R"
			});
			string text2 = a3.a(A_2, "&C", new string[]
			{
				"&R"
			});
			string text3 = a3.a(A_2, "&R", new string[0]);
			if (text == null && text2 == null && text3 == null)
			{
				this.c(A_0, A_2);
			}
			else
			{
				this.a(A_0, "style:region-left", text);
				this.a(A_0, "style:region-center", text2);
				this.a(A_0, "style:region-right", text3);
			}
		}
		else
		{
			A_0.WriteAttributeString("style:display", "false");
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x00029C8C File Offset: 0x00028C8C
	private new static string a(string A_0, string A_1, params string[] A_2)
	{
		int num = A_0.IndexOf(A_1);
		if (num < 0)
		{
			return null;
		}
		A_0 = A_0.Substring(num + A_1.Length);
		if (A_2.Length != 0)
		{
			return A_0.Split(A_2, StringSplitOptions.None)[0];
		}
		return A_0;
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x00029CC8 File Offset: 0x00028CC8
	private new void a(XmlTextWriter A_0, string A_1, string A_2)
	{
		if (string.IsNullOrEmpty(A_2))
		{
			return;
		}
		A_0.WriteStartElement(A_1);
		this.c(A_0, A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x00029CE8 File Offset: 0x00028CE8
	private new void d()
	{
		XmlTextWriter xmlTextWriter = this.a("/content.xml", "text/xml");
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteStartElement("office:document-content");
		this.h(xmlTextWriter);
		this.g(xmlTextWriter);
		this.f(xmlTextWriter);
		this.e(xmlTextWriter);
		xmlTextWriter.WriteEndElement();
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00029D39 File Offset: 0x00028D39
	private new void h(XmlTextWriter A_0)
	{
		this.a(A_0, "documentDeclaration");
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00029D48 File Offset: 0x00028D48
	private new void g(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("office:font-face-decls");
		foreach (KeyValuePair<string, string> keyValuePair in this.h.b)
		{
			A_0.WriteStartElement("style:font-face");
			A_0.WriteAttributeString("style:name", keyValuePair.Value);
			A_0.WriteAttributeString("svg:font-family", keyValuePair.Key);
			A_0.WriteEndElement();
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x00029DE0 File Offset: 0x00028DE0
	private new void f(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("office:automatic-styles");
		foreach (KeyValuePair<ds.f, string> keyValuePair in this.h.a)
		{
			this.a(A_0, keyValuePair.Key, keyValuePair.Value);
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x00029E58 File Offset: 0x00028E58
	private new void a(XmlTextWriter A_0, ds.f A_1, string A_2)
	{
		A_0.WriteStartElement("style:style");
		A_0.WriteAttributeString("style:name", A_2);
		A_0.WriteAttributeString("style:family", ds.a(A_1.a));
		if (A_1.a == ds.d.b)
		{
			A_0.WriteAttributeString("style:master-page-name", A_1.d.a);
		}
		switch (A_1.a)
		{
		case ds.d.b:
			this.a(A_0, A_1.d);
			break;
		case ds.d.c:
		case ds.d.d:
			this.a(A_0, A_1.c, A_1.a == ds.d.d);
			break;
		case ds.d.e:
			if (A_1.b != null)
			{
				this.a(A_0, A_1.b.Font);
			}
			this.b(A_0, A_1.b);
			this.a(A_0, A_1.b);
			break;
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x00029F30 File Offset: 0x00028F30
	private new void a(XmlTextWriter A_0, ExcelFont A_1)
	{
		if (A_1 != null && (A_1.Color != Color.Black || A_1.Weight != 400 || A_1.Italic || A_1.UnderlineStyle != UnderlineStyle.None || A_1.Strikeout || A_1.Size != this.b.DefaultFontSize || A_1.Name != this.b.DefaultFontName))
		{
			A_0.WriteStartElement("style:text-properties");
			if (A_1.Color != Color.Black)
			{
				A_0.WriteAttributeString("fo:color", a3.a(A_1.Color));
			}
			if (A_1.Weight != 400)
			{
				string value;
				if (A_1.Weight == 700)
				{
					value = "bold";
				}
				else
				{
					value = A_1.Weight.ToString(CultureInfo.InvariantCulture);
				}
				A_0.WriteAttributeString("fo:font-weight", value);
			}
			if (A_1.Italic)
			{
				A_0.WriteAttributeString("fo:font-style", "italic");
			}
			if (A_1.UnderlineStyle != UnderlineStyle.None)
			{
				if (A_1.UnderlineStyle == UnderlineStyle.Double || A_1.UnderlineStyle == UnderlineStyle.DoubleAccounting)
				{
					A_0.WriteAttributeString("style:text-underline-type", "double");
				}
				A_0.WriteAttributeString("style:text-underline-style", "solid");
				A_0.WriteAttributeString("style:text-underline-width", "auto");
				A_0.WriteAttributeString("style:text-underline-color", "font-color");
			}
			if (A_1.Strikeout)
			{
				A_0.WriteAttributeString("style:text-line-through-style", "solid");
			}
			if (A_1.Size != this.b.DefaultFontSize)
			{
				A_0.WriteAttributeString("fo:font-size", new e2((double)A_1.Size, 6).b(4));
			}
			if (A_1.Name != this.b.DefaultFontName)
			{
				A_0.WriteAttributeString("style:font-name", this.h.b[A_1.Name]);
			}
			A_0.WriteEndElement();
		}
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x0002A11C File Offset: 0x0002911C
	private new void b(XmlTextWriter A_0, CellStyle A_1)
	{
		if (A_1 != null)
		{
			A_0.WriteStartElement("style:table-cell-properties");
			string value;
			switch (A_1.VerticalAlignment)
			{
			case VerticalAlignmentStyle.Top:
				value = "top";
				break;
			case VerticalAlignmentStyle.Center:
				value = "middle";
				break;
			default:
				value = "bottom";
				break;
			}
			A_0.WriteAttributeString("style:vertical-align", value);
			if (A_1.IsTextVertical)
			{
				A_0.WriteAttributeString("style:direction", "ttb");
			}
			ExcelFillPattern fillPattern = A_1.FillPattern;
			if (fillPattern.PatternStyle != FillPatternStyle.None)
			{
				A_0.WriteAttributeString("fo:background-color", a3.a(fillPattern.PatternForegroundColor));
			}
			this.a(A_0, A_1.Borders);
			if (A_1.WrapText)
			{
				A_0.WriteAttributeString("fo:wrap-option", "wrap");
			}
			if (A_1.Rotation != 0)
			{
				A_0.WriteAttributeString("style:rotation-angle", ((A_1.Rotation < 0) ? (A_1.Rotation + 360) : A_1.Rotation).ToString(CultureInfo.InvariantCulture));
			}
			if (A_1.FormulaHidden || !A_1.Locked)
			{
				string text = null;
				if (!A_1.FormulaHidden && !A_1.Locked)
				{
					text = "none";
				}
				else if (A_1.FormulaHidden && A_1.Locked)
				{
					text = "hidden-and-protected";
				}
				else
				{
					if (A_1.Locked)
					{
						text = "protected";
					}
					if (A_1.FormulaHidden)
					{
						text = "formula-hidden";
					}
				}
				if (text != null)
				{
					A_0.WriteAttributeString("style:cell-protect", text);
				}
			}
			if (A_1.ShrinkToFit)
			{
				A_0.WriteAttributeString("style:shrink-to-fit", "true");
			}
			A_0.WriteEndElement();
		}
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x0002A2A0 File Offset: 0x000292A0
	private new void a(XmlTextWriter A_0, CellBorders A_1)
	{
		if (A_1 != null)
		{
			CellBorder cellBorder = A_1[IndividualBorder.Left];
			CellBorder cellBorder2 = A_1[IndividualBorder.Right];
			CellBorder cellBorder3 = A_1[IndividualBorder.Top];
			CellBorder cellBorder4 = A_1[IndividualBorder.Bottom];
			if (this.a(cellBorder, cellBorder2) && this.a(cellBorder, cellBorder3) && this.a(cellBorder, cellBorder4))
			{
				this.a(A_0, "fo:border", cellBorder);
			}
			else
			{
				this.a(A_0, "fo:border-left", cellBorder);
				this.a(A_0, "fo:border-right", cellBorder2);
				this.a(A_0, "fo:border-top", cellBorder3);
				this.a(A_0, "fo:border-bottom", cellBorder4);
			}
			this.a(A_0, "style:diagonal-bl-tr", A_1[IndividualBorder.DiagonalUp]);
			this.a(A_0, "style:diagonal-tl-br", A_1[IndividualBorder.DiagonalDown]);
		}
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x0002A35A File Offset: 0x0002935A
	private new bool a(CellBorder A_0, CellBorder A_1)
	{
		return A_0.LineColor == A_1.LineColor && a3.a(A_0.LineStyle) == a3.a(A_1.LineStyle);
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x0002A38C File Offset: 0x0002938C
	private new static LineStyle a(LineStyle A_0)
	{
		if (A_0 == LineStyle.None)
		{
			return LineStyle.None;
		}
		if (A_0 != LineStyle.DoubleLine)
		{
			return LineStyle.Thin;
		}
		return LineStyle.DoubleLine;
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x0002A3AC File Offset: 0x000293AC
	private new void a(XmlTextWriter A_0, string A_1, CellBorder A_2)
	{
		if (A_2.LineStyle != LineStyle.None)
		{
			string value = this.l.b(this.k) + ((A_2.LineStyle == LineStyle.DoubleLine) ? " double " : " solid ") + a3.a(A_2.LineColor);
			A_0.WriteAttributeString(A_1, value);
		}
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x0002A400 File Offset: 0x00029400
	private new void a(XmlTextWriter A_0, CellStyle A_1)
	{
		if (A_1 != null && (A_1.Indent != 0 || (A_1.HorizontalAlignment != HorizontalAlignmentStyle.General && A_1.HorizontalAlignment != HorizontalAlignmentStyle.Distributed && A_1.HorizontalAlignment != HorizontalAlignmentStyle.Fill)))
		{
			A_0.WriteStartElement("style:paragraph-properties");
			if (A_1.HorizontalAlignment != HorizontalAlignmentStyle.General)
			{
				string text = null;
				switch (A_1.HorizontalAlignment)
				{
				case HorizontalAlignmentStyle.Left:
					text = "start";
					break;
				case HorizontalAlignmentStyle.Center:
				case HorizontalAlignmentStyle.CenterAcross:
					text = "center";
					break;
				case HorizontalAlignmentStyle.Right:
					text = "end";
					break;
				case HorizontalAlignmentStyle.Justify:
					text = "justify";
					break;
				}
				if (text != null)
				{
					A_0.WriteAttributeString("fo:text-align", text);
				}
			}
			if (A_1.Indent != 0)
			{
				A_0.WriteAttributeString("fo:margin-left", new e2((double)A_1.Indent, 7).b(this.k));
			}
			A_0.WriteEndElement();
		}
	}

	// Token: 0x060005FA RID: 1530 RVA: 0x0002A4DC File Offset: 0x000294DC
	private new void a(XmlTextWriter A_0, ds.e A_1)
	{
		if (A_1 != null)
		{
			A_0.WriteStartElement("style:table-properties");
			A_0.WriteAttributeString("table:display", A_1.b ? "true" : "false");
			A_0.WriteAttributeString("style:writing-mode", "lr-tb");
			A_0.WriteEndElement();
		}
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x0002A52C File Offset: 0x0002952C
	private new void a(XmlTextWriter A_0, ds.c A_1, bool A_2)
	{
		if (A_1 != null)
		{
			string localName = A_2 ? "style:table-row-properties" : "style:table-column-properties";
			string localName2 = A_2 ? "style:row-height" : "style:column-width";
			A_0.WriteStartElement(localName);
			A_0.WriteAttributeString(localName2, A_1.a.b(this.k));
			if (A_2 && A_1.a.a(6) == 255.0)
			{
				A_0.WriteAttributeString("style:use-optimal-row-height", "true");
			}
			A_0.WriteAttributeString("fo:break-before", A_1.b ? "page" : "auto");
			A_0.WriteEndElement();
		}
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x0002A5D0 File Offset: 0x000295D0
	private new void e(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("office:body");
		A_0.WriteStartElement("office:spreadsheet");
		if (this.b.Protected)
		{
			A_0.WriteAttributeString("table:structure-protected", "true");
		}
		ExcelWorksheetCollection worksheets = this.b.Worksheets;
		int num = worksheets.Count;
		num = Math.Min(num, 6);
		for (int i = 0; i < num; i++)
		{
			this.b(A_0, worksheets[i]);
		}
		this.d(A_0);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x0002A658 File Offset: 0x00029658
	private new void b(XmlTextWriter A_0, ExcelWorksheet A_1)
	{
		A_0.WriteStartElement("table:table");
		A_0.WriteAttributeString("table:name", A_1.Name);
		A_0.WriteAttributeString("table:style-name", this.a(new ds.f(A_1)
		{
			d = 
			{
				a = this.h.d[this.a(A_1)]
			}
		}));
		if (A_1.Protected)
		{
			A_0.WriteAttributeString("table:protected", "true");
		}
		List<ExcelPicture> list;
		List<ExcelPicture> list2;
		a3.a(A_1.Pictures, out list, out list2);
		if (list2.Count > 0)
		{
			this.a(A_0, list2);
		}
		foreach (ExcelPicture excelPicture in list)
		{
			AnchorCell topLeftCell = excelPicture.TopLeftCell;
			ExcelCell excelCell = A_1.Cells[topLeftCell.Row.Index, topLeftCell.Column.Index];
		}
		NamedRange namedRange = A_1.NamedRanges["_xlnm.Print_Area"];
		if (namedRange != null)
		{
			string text = ds.a.a(A_1.Name);
			string value = string.Concat(new object[]
			{
				text,
				'.',
				namedRange.Range.StartPosition,
				':',
				text,
				'.',
				namedRange.Range.EndPosition
			});
			A_0.WriteAttributeString("table:print-ranges", value);
		}
		int[] a_ = null;
		int[] a_2 = null;
		if (this.j.ContainsKey(A_1.Name))
		{
			int[][] array = this.j[A_1.Name];
			a_ = array[0];
			a_2 = array[1];
		}
		int num = A_1.GetUsedCellRange(false).LastColumnIndex + 1;
		if (num < A_1.Columns.Count)
		{
			num = A_1.Columns.Count;
		}
		this.a(A_0, A_1.Columns, num, null, a_2);
		this.a(A_0, A_1.Rows, num, list, a_);
		A_0.WriteEndElement();
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x0002A878 File Offset: 0x00029878
	private new static void a(out string A_0, out int[] A_1, out int[] A_2, string A_3)
	{
		int num;
		int num2;
		int num3;
		int num4;
		a3.b.a(A_3, out A_0, out num, out num2, out num3, out num4);
		if (num != -1 && num2 != -1)
		{
			A_2 = new int[]
			{
				num,
				num2
			};
		}
		else
		{
			A_2 = null;
		}
		if (num3 != -1 && num4 != -1)
		{
			A_1 = new int[]
			{
				num3,
				num4
			};
			return;
		}
		A_1 = null;
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x0002A8DC File Offset: 0x000298DC
	private new static void a(ExcelPictureCollection A_0, out List<ExcelPicture> A_1, out List<ExcelPicture> A_2)
	{
		A_1 = new List<ExcelPicture>();
		A_2 = new List<ExcelPicture>();
		foreach (ExcelPicture excelPicture in A_0)
		{
			if (excelPicture.Positioning == PositioningMode.FreeFloating)
			{
				A_2.Add(excelPicture);
			}
			else
			{
				A_1.Add(excelPicture);
			}
		}
		A_1.Sort(new a3.c());
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x0002A954 File Offset: 0x00029954
	private new void a(XmlTextWriter A_0, List<ExcelPicture> A_1)
	{
		A_0.WriteStartElement("table:shapes");
		foreach (ExcelPicture a_ in A_1)
		{
			this.a(A_0, a_, null);
		}
		A_0.WriteEndElement();
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x0002A9B8 File Offset: 0x000299B8
	private new void a(XmlTextWriter A_0, ExcelPicture A_1, string A_2)
	{
		A_0.WriteStartElement("draw:frame");
		A_0.WriteAttributeString("draw:z-index", (A_1.Index + 1).ToString(CultureInfo.InvariantCulture));
		Rectangle boundingRectangle = A_1.BoundingRectangle;
		e2 e;
		e2 e2;
		if (A_1.Positioning == PositioningMode.FreeFloating)
		{
			e = new e2((double)boundingRectangle.X, 3);
			e2 = new e2((double)boundingRectangle.Y, 3);
		}
		else
		{
			AnchorCell topLeftCell = A_1.TopLeftCell;
			e = new e2((double)topLeftCell.ColumnOffset, 9);
			e2 = new e2((double)topLeftCell.RowOffset, 9);
			AnchorCell bottomRightCell = A_1.BottomRightCell;
			A_0.WriteAttributeString("table:end-cell-address", ds.a.a(A_2, bottomRightCell));
			A_0.WriteAttributeString("table:end-x", new e2((double)bottomRightCell.ColumnOffset, 9).b(this.k));
			A_0.WriteAttributeString("table:end-y", new e2((double)bottomRightCell.RowOffset, 9).b(this.k));
		}
		A_0.WriteAttributeString("svg:width", new e2((double)boundingRectangle.Width, 3).b(this.k));
		A_0.WriteAttributeString("svg:height", new e2((double)boundingRectangle.Height, 3).b(this.k));
		A_0.WriteAttributeString("svg:x", e.b(this.k));
		A_0.WriteAttributeString("svg:y", e2.b(this.k));
		this.a(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x0002AB34 File Offset: 0x00029B34
	private new void a(XmlTextWriter A_0, ExcelPicture A_1)
	{
		A_0.WriteStartElement("draw:image");
		A_0.WriteAttributeString("xlink:href", this.a(A_1));
		A_0.WriteAttributeString("xlink:type", "simple");
		A_0.WriteAttributeString("xlink:show", "embed");
		A_0.WriteAttributeString("xlink:actuate", "onLoad");
		A_0.WriteEndElement();
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x0002AB94 File Offset: 0x00029B94
	private new string a(ds.f A_0)
	{
		return this.h.a[A_0];
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x0002ABA8 File Offset: 0x00029BA8
	private new void a(XmlTextWriter A_0, ExcelRowColumnCollectionBase A_1, int A_2, List<ExcelPicture> A_3, int[] A_4)
	{
		int num = A_1.Count;
		int num2 = 0;
		int num3 = Math.Min(A_1.Count, this.b.y - this.b.z);
		num = ((A_1 is ExcelRowCollection) ? num3 : A_1.Count);
		A_2 = Math.Min(A_2, num3);
		for (int i = 0; i < num; i++)
		{
			ExcelColumnRowBase item = A_1.GetItem(i);
			ExcelRow excelRow = item as ExcelRow;
			if (A_4 != null && A_4[0] == i)
			{
				A_0.WriteStartElement((excelRow != null) ? "table:table-header-rows" : "table:table-header-columns");
			}
			this.a(A_0, item, 1, A_3, ref num2, A_2);
			if (A_4 != null && A_4[1] == i)
			{
				A_0.WriteEndElement();
			}
		}
		for (int j = 0; j < num2; j++)
		{
			A_0.WriteEndElement();
		}
		if (A_1 is ExcelColumnCollection && A_2 > A_1.Count)
		{
			this.a(A_0, null, A_2 - A_1.Count, A_3, ref num2, A_2);
		}
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x0002AC98 File Offset: 0x00029C98
	private new void a(XmlTextWriter A_0, ExcelColumnRowBase A_1, int A_2, List<ExcelPicture> A_3, ref int A_4, int A_5)
	{
		ExcelRow excelRow = A_1 as ExcelRow;
		bool flag = false;
		if (A_1 != null && A_1.OutlineLevel != A_4)
		{
			if (A_1.OutlineLevel > A_4)
			{
				string localName = (excelRow != null) ? "table:table-row-group" : "table:table-column-group";
				for (int i = A_4; i < A_1.OutlineLevel; i++)
				{
					A_0.WriteStartElement(localName);
				}
				if (A_1.Hidden)
				{
					A_0.WriteAttributeString("table:display", "false");
				}
			}
			else
			{
				flag = true;
				for (int j = A_1.OutlineLevel; j < A_4; j++)
				{
					A_0.WriteEndElement();
				}
			}
			A_4 = A_1.OutlineLevel;
		}
		string localName2 = (excelRow != null) ? "table:table-row" : "table:table-column";
		A_0.WriteStartElement(localName2);
		if (A_2 > 1)
		{
			A_0.WriteAttributeString((excelRow != null) ? "table:number-rows-repeated" : "table:number-columns-repeated", A_2.ToString(CultureInfo.InvariantCulture));
		}
		if (A_1 != null)
		{
			A_0.WriteAttributeString("table:style-name", this.h.a[new ds.f(A_1)]);
			if (A_1.Hidden)
			{
				A_0.WriteAttributeString("table:visibility", "collapse");
			}
			else if (A_1.Collapsed)
			{
				ExcelColumnRowBase excelColumnRowBase = this.a(A_1);
				if (excelColumnRowBase != null && excelColumnRowBase.OutlineLevel != A_1.OutlineLevel)
				{
					flag = true;
				}
				if (!flag)
				{
					A_0.WriteAttributeString("table:visibility", "filter");
				}
			}
			if (excelRow != null)
			{
				this.a(A_0, excelRow, A_5, A_3);
			}
		}
		A_0.WriteEndElement();
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x0002AE03 File Offset: 0x00029E03
	private new ExcelColumnRowBase a(ExcelColumnRowBase A_0)
	{
		if (A_0.Index + 1 < A_0.Parent.Count)
		{
			return ((ExcelRowColumnCollectionBase)A_0.Parent).GetItem(A_0.Index + 1);
		}
		return null;
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x0002AE34 File Offset: 0x00029E34
	private new static bool a(ExcelCell A_0, CellStyle A_1)
	{
		return A_0.Formula == null && !A_0.HasComment && !A_0.HasHyperlink && A_0.MergedRange == null && A_0.Value == null && (A_1 == null || A_0.Style.Element.Equals(A_1.Element));
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x0002AE88 File Offset: 0x00029E88
	private new void a(XmlTextWriter A_0, ExcelRow A_1, int A_2, List<ExcelPicture> A_3)
	{
		ExcelCellCollection allocatedCells = A_1.AllocatedCells;
		int num = 0;
		ExcelCell excelCell = null;
		for (int i = 0; i < allocatedCells.Count; i++)
		{
			ExcelCell excelCell2 = allocatedCells[i];
			if (a3.a(excelCell2, (excelCell == null) ? null : excelCell.Style) && !a3.a(A_1.Index, i, A_3))
			{
				num++;
				excelCell = excelCell2;
			}
			else
			{
				if (num > 0)
				{
					this.a(A_0, excelCell, A_1.Index, -1, num, A_3, null);
					num = 0;
					excelCell = null;
				}
				i += this.a(A_0, excelCell2, A_1.Index, i, 1, A_3, null) - 1;
			}
		}
		if (num > 0)
		{
			this.a(A_0, excelCell, A_1.Index, -1, num, A_3, null);
		}
		this.a(A_0, null, A_1.Index, -1, A_2 - allocatedCells.Count, A_3, A_1.Style);
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x0002AF58 File Offset: 0x00029F58
	private new static bool a(int A_0, int A_1, List<ExcelPicture> A_2)
	{
		AnchorCell anchorCell = (A_2.Count > 0) ? A_2[0].TopLeftCell : null;
		return anchorCell != null && anchorCell.Row.Index == A_0 && anchorCell.Column.Index == A_1;
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x0002AFA8 File Offset: 0x00029FA8
	private new int a(XmlTextWriter A_0, ExcelCell A_1, int A_2, int A_3, int A_4, List<ExcelPicture> A_5, CellStyle A_6)
	{
		if (A_4 == 0)
		{
			return 0;
		}
		bool flag = true;
		int num = 1;
		CellRange cellRange = null;
		if (A_1 != null)
		{
			cellRange = A_1.MergedRange;
			if (cellRange != null)
			{
				num = cellRange.Width;
				flag = (A_2 == cellRange.FirstRowIndex);
			}
		}
		if (flag)
		{
			A_0.WriteStartElement("table:table-cell");
			if (A_4 > 1)
			{
				A_0.WriteAttributeString("table:number-columns-repeated", A_4.ToString(CultureInfo.InvariantCulture));
			}
			if (A_1 != null)
			{
				if (cellRange != null)
				{
					int height = cellRange.Height;
					A_0.WriteAttributeString("table:number-columns-spanned", num.ToString(CultureInfo.InvariantCulture));
					A_0.WriteAttributeString("table:number-rows-spanned", height.ToString(CultureInfo.InvariantCulture));
				}
				A_0.WriteAttributeString("table:style-name", this.h.a[new ds.f(A_1)]);
				if (A_1.Formula != null)
				{
					A_0.WriteAttributeString("table:formula", "of:" + A_1.Formula);
				}
				string text = null;
				if (A_1.Value != null)
				{
					string value;
					string text2;
					a3.a(A_1.Value, out value, out text2, out text);
					if (!string.IsNullOrEmpty(text))
					{
						A_0.WriteAttributeString("office:value-type", value);
						if (text2 != null)
						{
							A_0.WriteAttributeString(text2, text);
						}
					}
				}
				this.a(A_0, A_1, text, A_2, A_3, A_5);
			}
			else if (A_6 != null)
			{
				A_0.WriteAttributeString("table:style-name", this.h.a[new ds.f(A_6)]);
			}
			A_0.WriteEndElement();
		}
		int num2 = num - (flag ? 1 : 0);
		if (num2 > 0)
		{
			A_0.WriteStartElement("table:covered-table-cell");
			if (num2 > 1)
			{
				A_0.WriteAttributeString("table:number-columns-repeated", num2.ToString(CultureInfo.InvariantCulture));
			}
			A_0.WriteEndElement();
		}
		return num;
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x0002B14C File Offset: 0x0002A14C
	private new static void a(object A_0, out string A_1, out string A_2, out string A_3)
	{
		string fullName;
		if ((fullName = A_0.GetType().FullName) == null)
		{
			goto IL_22B;
		}
		if (ep.ah == null)
		{
			ep.ah = new Dictionary<string, int>(13)
			{
				{
					"System.Int64",
					0
				},
				{
					"System.Byte",
					1
				},
				{
					"System.SByte",
					2
				},
				{
					"System.Int16",
					3
				},
				{
					"System.UInt16",
					4
				},
				{
					"System.UInt32",
					5
				},
				{
					"System.Int32",
					6
				},
				{
					"System.Single",
					7
				},
				{
					"System.Double",
					8
				},
				{
					"System.Decimal",
					9
				},
				{
					"System.Boolean",
					10
				},
				{
					"System.String",
					11
				},
				{
					"System.DateTime",
					12
				}
			};
		}
		int num;
		if (ep.ah.TryGetValue(fullName, out num))
		{
			switch (num)
			{
			case 0:
			{
				long num2 = (long)A_0;
				if (num2 < -999999999999997L || num2 > 999999999999997L)
				{
					goto IL_22B;
				}
				break;
			}
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
				break;
			case 7:
				A_2 = "office:value";
				A_1 = "float";
				A_3 = ((float)A_0).ToString(CultureInfo.InvariantCulture);
				return;
			case 8:
				A_2 = "office:value";
				A_1 = "float";
				A_3 = ((double)A_0).ToString("G17", CultureInfo.InvariantCulture);
				return;
			case 9:
				A_2 = "office:value";
				A_1 = "float";
				A_3 = ((decimal)A_0).ToString(CultureInfo.InvariantCulture);
				return;
			case 10:
				A_2 = "office:boolean-value";
				A_1 = "boolean";
				A_3 = (((bool)A_0) ? "true" : "false");
				return;
			case 11:
				goto IL_1F3;
			case 12:
				A_2 = "office:date-value";
				A_1 = "date";
				A_3 = ((DateTime)A_0).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");
				return;
			default:
				goto IL_22B;
			}
			A_2 = "office:value";
			A_1 = "float";
			A_3 = A_0.ToString();
			return;
		}
		goto IL_22B;
		IL_1F3:
		A_2 = null;
		A_1 = "string";
		A_3 = (string)A_0;
		return;
		IL_22B:
		A_0 = A_0.ToString();
		goto IL_1F3;
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x0002B390 File Offset: 0x0002A390
	private new void a(XmlTextWriter A_0, ExcelCell A_1, string A_2, int A_3, int A_4, List<ExcelPicture> A_5)
	{
		if (A_1.HasComment)
		{
			this.a(A_0, A_1.Comment);
		}
		if (!string.IsNullOrEmpty(A_2))
		{
			A_0.WriteStartElement("text:p");
			bool hasHyperlink = A_1.HasHyperlink;
			if (hasHyperlink)
			{
				A_0.WriteStartElement("text:a");
				A_0.WriteAttributeString("xlink:href", a3.a(A_1.Hyperlink));
			}
			A_0.WriteString(A_2);
			if (hasHyperlink)
			{
				A_0.WriteEndElement();
			}
			A_0.WriteEndElement();
		}
		while (a3.a(A_3, A_4, A_5))
		{
			ExcelPicture a_ = A_5[0];
			this.a(A_0, a_, A_1.Parent.Name);
			A_5.RemoveAt(0);
		}
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x0002B43C File Offset: 0x0002A43C
	private new void a(XmlTextWriter A_0, ExcelComment A_1)
	{
		A_0.WriteStartElement("office:annotation");
		if (A_1.IsVisible)
		{
			A_0.WriteAttributeString("office:display", "true");
		}
		A_0.WriteStartElement("dc:creator");
		A_0.WriteString(A_1.Author);
		A_0.WriteEndElement();
		this.c(A_0, A_1.Text);
		A_0.WriteEndElement();
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x0002B49C File Offset: 0x0002A49C
	private new void c(XmlTextWriter A_0, string A_1)
	{
		for (;;)
		{
			int num = A_1.IndexOf("\r\n");
			if (num == -1)
			{
				break;
			}
			this.b(A_0, A_1.Substring(0, num));
			A_1 = A_1.Substring(num + 2);
		}
		this.b(A_0, A_1);
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x0002B4DD File Offset: 0x0002A4DD
	private new void b(XmlTextWriter A_0, string A_1)
	{
		if (!string.IsNullOrEmpty(A_1))
		{
			A_0.WriteStartElement("text:p");
			A_0.WriteString(A_1);
			A_0.WriteEndElement();
		}
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x0002B500 File Offset: 0x0002A500
	private new static string a(SpreadsheetHyperlink A_0)
	{
		string text = A_0.Location;
		if (A_0.IsExternal)
		{
			if (!text.Contains("//") && !text.Contains("mailto:"))
			{
				text = "../" + text;
			}
		}
		else if (text.Contains("!"))
		{
			string[] array = text.Split(new char[]
			{
				'!'
			});
			text = "#" + ds.a.a(array[0]) + "." + array[1];
		}
		else
		{
			text = "#" + text;
		}
		return text;
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x0002B590 File Offset: 0x0002A590
	private new void d(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("table:named-expressions");
		foreach (ExcelWorksheet excelWorksheet in this.b.Worksheets)
		{
			foreach (NamedRange a_ in excelWorksheet.NamedRanges)
			{
				this.a(A_0, a_);
			}
		}
		A_0.WriteEndElement();
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x0002B62C File Offset: 0x0002A62C
	private new void a(XmlTextWriter A_0, NamedRange A_1)
	{
		A_0.WriteStartElement("table:named-range");
		A_0.WriteAttributeString("table:name", A_1.Name);
		string[] array = ds.a.a(A_1.Range);
		A_0.WriteAttributeString("table:base-cell-address", array[0]);
		A_0.WriteAttributeString("table:cell-range-address", array[1]);
		A_0.WriteEndElement();
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x0002B684 File Offset: 0x0002A684
	private new void c()
	{
		XmlTextWriter xmlTextWriter = this.a("/settings.xml", "text/xml");
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteStartElement("office:document-settings");
		this.a(xmlTextWriter, "settingsDeclaration");
		xmlTextWriter.WriteStartElement("office:settings");
		this.c(xmlTextWriter);
		xmlTextWriter.WriteStartElement("config:config-item-set");
		xmlTextWriter.WriteAttributeString("config:name", "ooo:configuration-settings");
		this.a(xmlTextWriter);
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x0002B708 File Offset: 0x0002A708
	private new XmlTextWriter a(string A_0, string A_1)
	{
		Stream w = this.a.b(A_0, A_1);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w, new UTF8Encoding(false));
		this.n.Add(xmlTextWriter);
		return xmlTextWriter;
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x0002B740 File Offset: 0x0002A740
	private new void c(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("config:config-item-set");
		A_0.WriteAttributeString("config:name", "ooo:view-settings");
		this.a(A_0, "VisibleAreaTop", typeof(int), 0);
		this.a(A_0, "VisibleAreaLeft", typeof(int), 0);
		this.a(A_0, "VisibleAreaWidth", typeof(int), 2258);
		this.a(A_0, "VisibleAreaHeight", typeof(int), 451);
		this.b(A_0);
		A_0.WriteEndElement();
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x0002B7F0 File Offset: 0x0002A7F0
	private new void b(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("config:config-item-map-indexed");
		A_0.WriteAttributeString("config:name", "Views");
		A_0.WriteStartElement("config:config-item-map-entry");
		this.a(A_0, "ViewId", typeof(string), "View1");
		A_0.WriteStartElement("config:config-item-map-named");
		A_0.WriteAttributeString("config:name", "Tables");
		ExcelWorksheetCollection worksheets = this.b.Worksheets;
		int num = worksheets.Count;
		num = Math.Min(num, 6);
		for (int i = 0; i < num; i++)
		{
			this.a(A_0, worksheets[i]);
		}
		A_0.WriteEndElement();
		this.a(A_0, "ActiveTable", typeof(string), this.b.Worksheets.ActiveWorksheet.Name);
		this.a(A_0, "IsOutlineSymbolsSet", typeof(bool), this.b.Worksheets.ActiveWorksheet.ViewOptions.ShowOutlineSymbols);
		a3.a(A_0, this.a("settingsView"));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x0002B914 File Offset: 0x0002A914
	private new void a(XmlTextWriter A_0, ExcelWorksheet A_1)
	{
		A_0.WriteStartElement("config:config-item-map-entry");
		A_0.WriteAttributeString("config:name", A_1.Name);
		ExcelViewOptions viewOptions = A_1.ViewOptions;
		WorksheetPanes panes = A_1.Panes;
		int num = a3.a(panes);
		PanePosition a_ = PanePosition.BottomLeft;
		int num2 = 0;
		int num3 = 0;
		int num4 = A_1.k;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		if (num == 0)
		{
			num7 = A_1.j;
		}
		else
		{
			num6 = A_1.j;
			CellRange.PositionToRowColumn(panes.TopLeftCell, out num7, out num5);
			num2 = ((panes.State == PanesState.Split) ? ((int)new e2((double)(panes.XSplit / 20f), 4).a(3)) : ((int)(panes.XSplit + (float)num4)));
			num3 = ((panes.State == PanesState.Split) ? ((int)new e2((double)(panes.YSplit / 20f), 4).a(3)) : ((int)(panes.YSplit + (float)num6)));
		}
		this.a(A_0, "CursorPositionX", typeof(int), 0);
		this.a(A_0, "CursorPositionY", typeof(int), 0);
		this.a(A_0, "HorizontalSplitMode", typeof(short), num);
		this.a(A_0, "VerticalSplitMode", typeof(short), num);
		this.a(A_0, "HorizontalSplitPosition", typeof(int), num2);
		this.a(A_0, "VerticalSplitPosition", typeof(int), num3);
		this.a(A_0, "ActiveSplitRange", typeof(short), a3.a(a_));
		this.a(A_0, "PositionLeft", typeof(int), num4);
		this.a(A_0, "PositionRight", typeof(int), num5);
		this.a(A_0, "PositionTop", typeof(int), num6);
		this.a(A_0, "PositionBottom", typeof(int), num7);
		this.a(A_0, "ZoomType", typeof(short), 0);
		this.a(A_0, "ZoomValue", typeof(int), viewOptions.Zoom);
		this.a(A_0, "PageViewZoomValue", typeof(int), viewOptions.PageBreakViewZoom);
		A_0.WriteEndElement();
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x0002BB96 File Offset: 0x0002AB96
	private new static int a(WorksheetPanes A_0)
	{
		if (A_0 == null)
		{
			return 0;
		}
		if (A_0.State == PanesState.Split)
		{
			return 1;
		}
		return 2;
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x0002BBAC File Offset: 0x0002ABAC
	private new static int a(PanePosition A_0)
	{
		switch (A_0)
		{
		case PanePosition.TopRight:
			return 1;
		case PanePosition.BottomLeft:
			return 2;
		case PanePosition.TopLeft:
			return 0;
		default:
			return 3;
		}
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x0002BBD8 File Offset: 0x0002ABD8
	private new void a(XmlTextWriter A_0)
	{
		ExcelViewOptions viewOptions = this.b.Worksheets.ActiveWorksheet.ViewOptions;
		this.a(A_0, "ShowZeroValues", typeof(bool), viewOptions.ShowZeroValues ? "true" : "false");
		this.a(A_0, "HasColumnRowHeaders", typeof(bool), viewOptions.ShowSheetHeaders ? "true" : "false");
		this.a(A_0, "ShowGrid", typeof(bool), viewOptions.ShowGridLines ? "true" : "false");
		a3.a(A_0, this.a("configurationSettings"));
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x0002BC8C File Offset: 0x0002AC8C
	private new void a(XmlTextWriter A_0, string A_1, Type A_2, object A_3)
	{
		A_0.WriteStartElement("config:config-item");
		A_0.WriteAttributeString("config:name", A_1);
		A_0.WriteAttributeString("config:type", a3.a(A_2));
		string text = (A_2 == typeof(bool)) ? A_3.ToString().ToLower() : A_3.ToString();
		A_0.WriteString(text);
		A_0.WriteEndElement();
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0002BCF4 File Offset: 0x0002ACF4
	private new static string a(Type A_0)
	{
		string name;
		if ((name = A_0.Name) != null)
		{
			if (name == "Int32")
			{
				return "int";
			}
			if (name == "Int16")
			{
				return "short";
			}
			if (name == "String")
			{
				return "string";
			}
			if (name == "Boolean")
			{
				return "boolean";
			}
		}
		throw new SpreadsheetException("Type " + A_0.Name + " has no proper name.");
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x0002BD74 File Offset: 0x0002AD74
	private new void b()
	{
		aw aw = this.b.ac as aw;
		XmlDocument xmlDocument;
		if (aw == null)
		{
			xmlDocument = new XmlDocument();
			xmlDocument.Load(Assembly.GetExecutingAssembly().GetManifestResourceStream("GemBox.Spreadsheet.OpenDocument.Template.meta.xml"));
		}
		else
		{
			xmlDocument = aw.a;
		}
		Stream stream = this.a.b("/meta.xml", "text/xml");
		this.o.Add(stream);
		this.a(xmlDocument);
		XmlWriter xmlWriter = XmlWriter.Create(stream, new XmlWriterSettings
		{
			CloseOutput = false,
			Encoding = Encoding.Unicode,
			Indent = false
		});
		xmlDocument.Save(xmlWriter);
		xmlWriter.Close();
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x0002BE1C File Offset: 0x0002AE1C
	private new void a(XmlDocument A_0)
	{
		XmlNode xmlNode = null;
		foreach (object obj in A_0.DocumentElement.ChildNodes)
		{
			XmlNode xmlNode2 = (XmlNode)obj;
			if (xmlNode2.Name == "office:meta")
			{
				xmlNode = xmlNode2;
			}
		}
		XmlNodeList childNodes = xmlNode.ChildNodes;
		for (int i = childNodes.Count - 1; i >= 0; i--)
		{
			XmlNode xmlNode3 = childNodes[i];
			string name;
			switch (name = xmlNode3.Name)
			{
			case "meta:initial-creator":
			case "dc:creator":
			case "dc:title":
			case "dc:subject":
			case "meta:keyword":
			case "dc:description":
			case "meta:user-defined":
				xmlNode.RemoveChild(xmlNode3);
				break;
			}
		}
		foreach (KeyValuePair<BuiltInDocumentProperties, string> keyValuePair in this.b.DocumentProperties.BuiltIn)
		{
			switch (keyValuePair.Key)
			{
			case BuiltInDocumentProperties.Title:
				this.a(A_0, xmlNode, "dc", "title", keyValuePair.Value);
				break;
			case BuiltInDocumentProperties.Author:
				this.a(A_0, xmlNode, "meta", "initial-creator", keyValuePair.Value);
				break;
			case BuiltInDocumentProperties.Subject:
				this.a(A_0, xmlNode, "dc", "subject", keyValuePair.Value);
				break;
			case BuiltInDocumentProperties.Comments:
				this.a(A_0, xmlNode, "dc", "description", keyValuePair.Value);
				break;
			case BuiltInDocumentProperties.Keywords:
			{
				string value = keyValuePair.Value;
				if (!string.IsNullOrEmpty(value))
				{
					foreach (string a_ in value.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						this.a(A_0, xmlNode, "meta", "keyword", a_);
					}
				}
				break;
			}
			case BuiltInDocumentProperties.LastSavedBy:
				this.a(A_0, xmlNode, "dc", "creator", keyValuePair.Value);
				break;
			}
		}
		foreach (KeyValuePair<string, object> keyValuePair2 in this.b.DocumentProperties.Custom)
		{
			if (keyValuePair2.Value is string)
			{
				XmlElement xmlElement = A_0.CreateElement("meta", "user-defined", "urn:oasis:names:tc:opendocument:xmlns:meta:1.0");
				XmlAttribute xmlAttribute = A_0.CreateAttribute("meta", "name", "urn:oasis:names:tc:opendocument:xmlns:meta:1.0");
				xmlAttribute.Value = keyValuePair2.Key;
				xmlElement.Attributes.Append(xmlAttribute);
				xmlElement.AppendChild(A_0.CreateTextNode((string)keyValuePair2.Value));
				xmlNode.AppendChild(xmlElement);
			}
		}
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x0002C1C8 File Offset: 0x0002B1C8
	private new void a(XmlDocument A_0, XmlNode A_1, string A_2, string A_3, string A_4)
	{
		if (!string.IsNullOrEmpty(A_4))
		{
			string namespaceURI = (A_2 == "meta") ? "urn:oasis:names:tc:opendocument:xmlns:meta:1.0" : "http://purl.org/dc/elements/1.1/";
			XmlElement xmlElement = A_0.CreateElement(A_2, A_3, namespaceURI);
			xmlElement.AppendChild(A_0.CreateTextNode(A_4));
			A_1.AppendChild(xmlElement);
		}
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x0002C21C File Offset: 0x0002B21C
	public new void k()
	{
		if (!this.p)
		{
			for (int i = 0; i < this.n.Count; i++)
			{
				this.n[i].Flush();
			}
			this.a.a(false);
			for (int j = 0; j < this.n.Count; j++)
			{
				this.n[j].Close();
			}
			for (int k = 0; k < this.o.Count; k++)
			{
				this.o[k].Close();
			}
			this.p = true;
		}
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x0002C2BC File Offset: 0x0002B2BC
	protected virtual void j()
	{
		try
		{
			this.k();
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x0002C2E8 File Offset: 0x0002B2E8
	private new static void a(int A_0, bool A_1, out e2 A_2, out e2 A_3)
	{
		int[,] array = ds.l;
		for (int i = 0; i < array.GetLength(0); i++)
		{
			if (array[i, 2] == A_0)
			{
				int num = array[i, 0];
				int num2 = array[i, 1];
				if (!A_1)
				{
					cj.Swap<int>(ref num, ref num2);
				}
				A_2 = new e2((double)num, 1);
				A_3 = new e2((double)num2, 1);
				return;
			}
		}
		A_2 = null;
		A_3 = null;
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x0002C351 File Offset: 0x0002B351
	private new static string a(Color A_0)
	{
		return "#" + cj.a(A_0).Substring(2);
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x0002C369 File Offset: 0x0002B369
	private new XmlNode a(string A_0)
	{
		return this.f.SelectSingleNode("configuration/" + A_0);
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x0002C384 File Offset: 0x0002B384
	private new void a(XmlTextWriter A_0, string A_1)
	{
		XmlNode firstChild = this.a(A_1).FirstChild;
		XmlAttributeCollection attributes = firstChild.Attributes;
		foreach (object obj in attributes)
		{
			XmlNode xmlNode = (XmlNode)obj;
			A_0.WriteAttributeString(xmlNode.Name, xmlNode.Value);
		}
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x0002C3FC File Offset: 0x0002B3FC
	private new static void a(XmlWriter A_0, XmlNode A_1)
	{
		XmlNodeList childNodes = A_1.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			A_0.WriteNode(new XmlNodeReader(childNodes[i]), true);
		}
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x0002C434 File Offset: 0x0002B434
	private new string a(ExcelPicture A_0)
	{
		MemoryStream imageStream = A_0.ImageStream;
		string text;
		if (this.i.ContainsKey(imageStream))
		{
			text = this.i[imageStream];
		}
		else
		{
			text = "Pictures/" + this.m.a() + "." + A_0.PictureFormat.ToString().ToLower();
			this.i[imageStream] = text;
			string extension = Path.GetExtension(text);
			imageStream.Seek(0L, SeekOrigin.Begin);
			Stream stream = this.a.b("/" + text, "image/" + extension.Substring(1));
			try
			{
				cj.b(imageStream, stream);
			}
			finally
			{
				this.o.Add(stream);
			}
		}
		return text;
	}

	// Token: 0x040003F8 RID: 1016
	private new const string a = ".OpenDocument.Template.OdsWriteDirectorConfiguration.xml";

	// Token: 0x040003F9 RID: 1017
	private new const string b = ".OpenDocument.Template.meta.xml";

	// Token: 0x040003FA RID: 1018
	private new const int c = 100;

	// Token: 0x040003FB RID: 1019
	private new const long d = 999999999999997L;

	// Token: 0x040003FC RID: 1020
	private new const long e = -999999999999997L;

	// Token: 0x040003FD RID: 1021
	private new XmlDocument f;

	// Token: 0x040003FE RID: 1022
	private new XmlNamespaceManager g;

	// Token: 0x040003FF RID: 1023
	private new a3.a h = new a3.a();

	// Token: 0x04000400 RID: 1024
	private new Dictionary<MemoryStream, string> i = new Dictionary<MemoryStream, string>();

	// Token: 0x04000401 RID: 1025
	private new Dictionary<string, int[][]> j = new Dictionary<string, int[][]>();

	// Token: 0x04000402 RID: 1026
	private new int k;

	// Token: 0x04000403 RID: 1027
	private new e2 l = new e2(0.0008, 0);

	// Token: 0x04000404 RID: 1028
	private a3.d m = new a3.d();

	// Token: 0x04000405 RID: 1029
	private List<XmlTextWriter> n = new List<XmlTextWriter>();

	// Token: 0x04000406 RID: 1030
	private List<Stream> o = new List<Stream>();

	// Token: 0x04000407 RID: 1031
	private bool p;

	// Token: 0x020000AF RID: 175
	private new class a
	{
		// Token: 0x04000408 RID: 1032
		public Dictionary<ds.f, string> a = new Dictionary<ds.f, string>();

		// Token: 0x04000409 RID: 1033
		public Dictionary<string, string> b = new Dictionary<string, string>();

		// Token: 0x0400040A RID: 1034
		public Dictionary<ExcelPrintOptions, string> c = new Dictionary<ExcelPrintOptions, string>();

		// Token: 0x0400040B RID: 1035
		public Dictionary<ds.g, string> d = new Dictionary<ds.g, string>();
	}

	// Token: 0x020000B0 RID: 176
	private new class c : IComparer<ExcelPicture>
	{
		// Token: 0x06000629 RID: 1577 RVA: 0x0002C53C File Offset: 0x0002B53C
		public int a(ExcelPicture A_0, ExcelPicture A_1)
		{
			AnchorCell topLeftCell = A_0.TopLeftCell;
			AnchorCell topLeftCell2 = A_1.TopLeftCell;
			if (topLeftCell.Row.Index > topLeftCell2.Row.Index)
			{
				return 1;
			}
			if (topLeftCell.Row.Index < topLeftCell2.Row.Index)
			{
				return -1;
			}
			return topLeftCell.Column.Index - topLeftCell2.Column.Index;
		}
	}

	// Token: 0x020000B2 RID: 178
	private new class d
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x0002CC88 File Offset: 0x0002BC88
		public string a(ds.d A_0)
		{
			this.a[(int)A_0]++;
			return this.b[(int)A_0] + this.a[(int)A_0].ToString();
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0002CCD0 File Offset: 0x0002BCD0
		public string a()
		{
			string str = "GemName";
			int num = ++this.c;
			return str + num.ToString();
		}

		// Token: 0x0400041A RID: 1050
		private int[] a = new int[4];

		// Token: 0x0400041B RID: 1051
		private string[] b = new string[]
		{
			"ta",
			"co",
			"ro",
			"ce"
		};

		// Token: 0x0400041C RID: 1052
		private int c;
	}

	// Token: 0x020000B3 RID: 179
	private new class b
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x0002CD4D File Offset: 0x0002BD4D
		private b(string A_0)
		{
			this.c = A_0;
			this.a = this.b();
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0002CD68 File Offset: 0x0002BD68
		public static void a(string A_0, out string A_1, out int A_2, out int A_3, out int A_4, out int A_5)
		{
			a3.b b = new a3.b(A_0);
			A_1 = b.a;
			b.b++;
			A_2 = -1;
			A_3 = -1;
			A_4 = -1;
			A_5 = -1;
			a3.b.a(b, ref A_2, ref A_3, ref A_4, ref A_5);
			if (b.b < b.c.Length && b.c[b.b] == ',')
			{
				b.b++;
				b.b();
				b.b++;
				a3.b.a(b, ref A_2, ref A_3, ref A_4, ref A_5);
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0002CE04 File Offset: 0x0002BE04
		private static void a(a3.b A_0, ref int A_1, ref int A_2, ref int A_3, ref int A_4)
		{
			int num;
			int num2;
			bool flag;
			a3.b.a(A_0, out num, out num2, out flag);
			if (flag)
			{
				A_3 = num;
				A_4 = num2;
				return;
			}
			A_1 = num;
			A_2 = num2;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0002CE30 File Offset: 0x0002BE30
		private static void a(a3.b A_0, out int A_1, out int A_2, out bool A_3)
		{
			string a_ = A_0.a();
			A_1 = a3.b.a(a_, out A_3);
			A_0.b++;
			a_ = A_0.a();
			A_2 = a3.b.a(a_, out A_3);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0002CE6C File Offset: 0x0002BE6C
		private static int a(string A_0, out bool A_1)
		{
			if (char.IsDigit(A_0[0]))
			{
				A_1 = true;
				return Convert.ToInt32(A_0, CultureInfo.InvariantCulture) - 1;
			}
			A_1 = false;
			int num;
			int result;
			CellRange.PositionToRowColumn(A_0 + "1", out num, out result);
			return result;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0002CEB0 File Offset: 0x0002BEB0
		private string b()
		{
			return ds.a(this.c, '!', ref this.b);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0002CEC8 File Offset: 0x0002BEC8
		private string a()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.b < this.c.Length && this.c[this.b] == '$')
			{
				this.b++;
			}
			while (this.b < this.c.Length && char.IsLetterOrDigit(this.c[this.b]))
			{
				stringBuilder.Append(this.c[this.b]);
				this.b++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400041D RID: 1053
		private string a;

		// Token: 0x0400041E RID: 1054
		private int b;

		// Token: 0x0400041F RID: 1055
		private string c;
	}
}
