using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x020000BB RID: 187
internal class o : eu
{
	// Token: 0x060006CE RID: 1742 RVA: 0x0002F09D File Offset: 0x0002E09D
	[CompilerGenerated]
	public new XlsxSaveOptions h()
	{
		return this.o;
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x0002F0A5 File Offset: 0x0002E0A5
	[CompilerGenerated]
	private new void a(XlsxSaveOptions A_0)
	{
		this.o = A_0;
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x0002F0B0 File Offset: 0x0002E0B0
	public o(b0 A_0, ExcelFile A_1, XlsxSaveOptions A_2) : base(A_0, A_1)
	{
		this.a(A_2 ?? new XlsxSaveOptions());
		A_1.CellStyleCache.a();
		d0 a_ = new d0(A_1.CellStyleCache, false, A_1.DefaultFontName, A_1.DefaultFontSize);
		this.a(a_);
		this.h.Add(new d2(FillPatternStyle.Gray12, Color.Black, Color.White));
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		this.l = new StreamReader(executingAssembly.GetManifestResourceStream("GemBox.Spreadsheet.OpenXml.DrawingParts.VmlDrawingBegining.txt")).ReadToEnd();
		this.m = executingAssembly.GetManifestResourceStream("GemBox.Spreadsheet.OpenXml.DrawingParts.VmlDrawingShape.txt");
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x0002F1A8 File Offset: 0x0002E1A8
	public override void a()
	{
		this.c = (Hashtable)this.b.ab.a.Clone();
		this.g();
		this.e();
		this.d();
		this.c();
		this.b();
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x0002F1E8 File Offset: 0x0002E1E8
	private new void g()
	{
		ExcelWorksheetCollection worksheets = this.b.Worksheets;
		int num = worksheets.Count;
		num = Math.Min(num, 6);
		string[] array = new string[num];
		b1 b = new b1();
		b.a("/xl/workbook.xml", this.b.ab);
		b.c("http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet");
		foreach (ExcelWorksheet excelWorksheet in worksheets)
		{
			cz cz = excelWorksheet.z as cz;
			if (cz != null)
			{
				cz.c = cz.b;
			}
		}
		for (int i = 0; i < num; i++)
		{
			string text = "worksheets/sheet" + (i + 1) + ".xml";
			array[i] = b.a("http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet", text, null);
			this.b(worksheets[i], "/xl/" + text);
		}
		this.a("application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml", true);
		this.a("image/", false);
		this.a("application/vnd.openxmlformats-officedocument.spreadsheetml.comments+xml", true);
		this.a("application/vnd.openxmlformats-officedocument.vmlDrawing", true);
		this.a("application/vnd.openxmlformats-officedocument.drawing+xml", true);
		this.a("application/vnd.openxmlformats-officedocument.spreadsheetml.calcChain+xml", true);
		this.a(worksheets, array);
		if (b.f("http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings") == null)
		{
			b.a("http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings", "/xl/sharedStrings.xml", null);
		}
		b.b("/xl/workbook.xml", this.a);
		this.c.Remove(b1.a("/xl/workbook.xml"));
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x0002F384 File Offset: 0x0002E384
	private new void b(ExcelWorksheet A_0, string A_1)
	{
		Stream w = this.a.b(A_1, "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml");
		b1 b = new b1();
		cz cz = A_0.z as cz;
		if (cz != null && cz.d != null)
		{
			b.a(cz.d, this.b.ab);
		}
		b.c("http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing");
		b.c("http://schemas.openxmlformats.org/officeDocument/2006/relationships/vmlDrawing");
		b.c("http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments");
		b.c("http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink");
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w, new UTF8Encoding(false));
		try
		{
			xmlTextWriter.WriteStartDocument(true);
			xmlTextWriter.WriteStartElement("worksheet");
			xmlTextWriter.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			xmlTextWriter.WriteAttributeString("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			this.e(A_0, xmlTextWriter);
			this.c(A_0, xmlTextWriter);
			this.d(A_0, xmlTextWriter);
			this.b(A_0, xmlTextWriter);
			this.a(A_0, xmlTextWriter);
			this.h(A_0, xmlTextWriter);
			this.b(cz, xmlTextWriter);
			global::o.a(A_0.MergedRanges.a(), xmlTextWriter);
			this.c(cz, xmlTextWriter);
			this.g(A_0, xmlTextWriter);
			this.a(A_0, xmlTextWriter, b);
			this.c(A_0.PrintOptions, xmlTextWriter);
			this.b(A_0.PrintOptions, xmlTextWriter);
			this.a(A_0.PrintOptions, xmlTextWriter);
			this.f(A_0, xmlTextWriter);
			this.a(A_0.HorizontalPageBreaks, xmlTextWriter, "rowBreaks");
			this.a(A_0.VerticalPageBreaks, xmlTextWriter, "colBreaks");
			if (A_0.Pictures.Count > 0 || (cz != null && cz.a != null))
			{
				string a_ = this.a("/xl/drawings/", "GemDrawing", "xml");
				xmlTextWriter.WriteStartElement("drawing");
				xmlTextWriter.WriteAttributeString("r:id", b.a("http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing", a_, null));
				xmlTextWriter.WriteEndElement();
				this.a(A_0, a_);
			}
			this.a(A_0, b, xmlTextWriter);
			this.a(b, cz, xmlTextWriter);
			if (cz != null)
			{
				cj.a(cz.i, xmlTextWriter);
				if (cz.l != null)
				{
					xmlTextWriter.WriteRaw(cz.l);
				}
			}
			xmlTextWriter.WriteEndElement();
			b.b(A_1, this.a);
			string text = b1.a(A_1);
			this.c.Remove(text);
			this.c.Remove(text.Replace("/xl/worksheets/_rels/sheet", "/xl/worksheets/_rels/Sheet"));
		}
		finally
		{
			xmlTextWriter.Close();
		}
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x0002F5F8 File Offset: 0x0002E5F8
	private new void c(ExcelPrintOptions A_0, XmlTextWriter A_1)
	{
		if (A_0.VerticalCentered || A_0.HorizontalCentered || A_0.PrintGridlines || A_0.PrintHeadings)
		{
			A_1.WriteStartElement("printOptions");
			if (A_0.HorizontalCentered)
			{
				A_1.WriteAttributeString("horizontalCentered", "1");
			}
			if (A_0.VerticalCentered)
			{
				A_1.WriteAttributeString("verticalCentered", "1");
			}
			if (A_0.PrintHeadings)
			{
				A_1.WriteAttributeString("headings", "1");
			}
			if (A_0.PrintGridlines)
			{
				A_1.WriteAttributeString("gridLines", "1");
			}
			A_1.WriteEndElement();
		}
	}

	// Token: 0x060006D5 RID: 1749 RVA: 0x0002F698 File Offset: 0x0002E698
	private new void a(PageBreakCollection A_0, XmlTextWriter A_1, string A_2)
	{
		int count = A_0.Count;
		if (count > 0)
		{
			A_1.WriteStartElement(A_2);
			A_1.WriteAttributeString("count", count.ToString());
			A_1.WriteAttributeString("manualBreakCount", count.ToString());
			foreach (object obj in A_0)
			{
				PageBreak pageBreak = (PageBreak)obj;
				A_1.WriteStartElement("brk");
				A_1.WriteAttributeString("id", pageBreak.a.ToString());
				A_1.WriteAttributeString("min", pageBreak.b.ToString());
				A_1.WriteAttributeString("max", pageBreak.c.ToString());
				A_1.WriteAttributeString("man", "1");
				A_1.WriteEndElement();
			}
			A_1.WriteEndElement();
		}
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x0002F788 File Offset: 0x0002E788
	private new void a(ExcelWorksheet A_0, b1 A_1, XmlTextWriter A_2)
	{
		string text = this.a("/xl/drawings/", "GemVmlDrawing", "vml");
		string text2 = this.a("/xl/", "GemComments", "xml");
		this.a(A_0, text, text2);
		if (this.a.a.Contains(text))
		{
			A_2.WriteStartElement("legacyDrawing");
			A_2.WriteAttributeString("r:id", A_1.a("http://schemas.openxmlformats.org/officeDocument/2006/relationships/vmlDrawing", text, null));
			A_2.WriteEndElement();
		}
		if (this.a.a.Contains(text2))
		{
			this.j.Clear();
			A_1.a("http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments", text2, null);
		}
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x0002F834 File Offset: 0x0002E834
	private new void a(b1 A_0, cz A_1, XmlTextWriter A_2)
	{
		if (A_1 != null && A_1.e != null && this.c.Contains(A_1.e))
		{
			string text = this.a("/xl/drawings/", "GemVmlDrawing", "vml");
			b1 b = new b1();
			using (Stream stream = this.a.b(text, "application/vnd.openxmlformats-officedocument.vmlDrawing"))
			{
				b.a(A_1.e, this.b.ab);
				cj.b(this.b.ab.a(A_1.e), stream);
			}
			A_2.WriteStartElement("legacyDrawingHF");
			A_2.WriteAttributeString("r:id", A_0.a("http://schemas.openxmlformats.org/officeDocument/2006/relationships/vmlDrawing", text, null));
			A_2.WriteEndElement();
			this.a(b);
			b.b(text, this.a);
		}
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x0002F924 File Offset: 0x0002E924
	private new void h(ExcelWorksheet A_0, XmlTextWriter A_1)
	{
		if (!A_0.Protected)
		{
			return;
		}
		A_1.WriteStartElement("sheetProtection");
		WorksheetProtection protectionSettings = A_0.ProtectionSettings;
		if (protectionSettings.PasswordHash != 0)
		{
			A_1.WriteAttributeString("password", ((ushort)protectionSettings.PasswordHash).ToString("X4", CultureInfo.InvariantCulture));
		}
		A_1.WriteAttributeString("sheet", "1");
		if (!protectionSettings.AllowEditingObjects)
		{
			A_1.WriteAttributeString("objects", "1");
		}
		if (!protectionSettings.AllowEditingScenarios)
		{
			A_1.WriteAttributeString("scenarios", "1");
		}
		if (protectionSettings.AllowFormattingCells)
		{
			A_1.WriteAttributeString("formatCells", "0");
		}
		if (protectionSettings.AllowFormattingColumns)
		{
			A_1.WriteAttributeString("formatColumns", "0");
		}
		if (protectionSettings.AllowFormattingRows)
		{
			A_1.WriteAttributeString("formatRows", "0");
		}
		if (protectionSettings.AllowInsertingColumns)
		{
			A_1.WriteAttributeString("insertColumns", "0");
		}
		if (protectionSettings.AllowInsertingRows)
		{
			A_1.WriteAttributeString("insertRows", "0");
		}
		if (protectionSettings.AllowInsertingHyperlinks)
		{
			A_1.WriteAttributeString("insertHyperlinks", "0");
		}
		if (protectionSettings.AllowDeletingColumns)
		{
			A_1.WriteAttributeString("deleteColumns", "0");
		}
		if (protectionSettings.AllowDeletingRows)
		{
			A_1.WriteAttributeString("deleteRows", "0");
		}
		if (!protectionSettings.AllowSelectingLockedCells)
		{
			A_1.WriteAttributeString("selectLockedCells", "1");
		}
		if (protectionSettings.AllowSorting)
		{
			A_1.WriteAttributeString("sort", "0");
		}
		if (protectionSettings.AllowUsingAutoFilter)
		{
			A_1.WriteAttributeString("autoFilter", "0");
		}
		if (protectionSettings.AllowUsingPivotTableReports)
		{
			A_1.WriteAttributeString("pivotTables", "0");
		}
		if (!protectionSettings.AllowSelectingUnlockedCells)
		{
			A_1.WriteAttributeString("selectUnlockedCells", "1");
		}
		A_1.WriteEndElement();
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x0002FAF6 File Offset: 0x0002EAF6
	private new void g(ExcelWorksheet A_0, XmlTextWriter A_1)
	{
		if (A_0.HasDataValidations)
		{
			DataValidationCollection.a.a(A_1, A_0.DataValidations, this.b.Use1904DateSystem);
		}
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x0002FB18 File Offset: 0x0002EB18
	private new void f(ExcelWorksheet A_0, XmlTextWriter A_1)
	{
		if (A_0.HasHeadersFooters)
		{
			SheetHeaderFooter headersFooters = A_0.HeadersFooters;
			A_1.WriteStartElement("headerFooter");
			if (!headersFooters.AlignWithMargins)
			{
				A_1.WriteAttributeString("alignWithMargins", "0");
			}
			if (!headersFooters.ScaleWithDoc)
			{
				A_1.WriteAttributeString("scaleWithDoc", "0");
			}
			if (headersFooters.DifferentFirst)
			{
				A_1.WriteAttributeString("differentFirst", "1");
			}
			if (headersFooters.DifferentOddEven)
			{
				A_1.WriteAttributeString("differentOddEven", "1");
			}
			if (headersFooters.Header != null)
			{
				A_1.WriteElementString("oddHeader", headersFooters.Header);
			}
			if (headersFooters.Footer != null)
			{
				A_1.WriteElementString("oddFooter", headersFooters.Footer);
			}
			if (headersFooters.EvenHeader != null)
			{
				A_1.WriteElementString("evenHeader", headersFooters.EvenHeader);
			}
			if (headersFooters.EvenFooter != null)
			{
				A_1.WriteElementString("evenFooter", headersFooters.EvenFooter);
			}
			if (headersFooters.FirstHeader != null)
			{
				A_1.WriteElementString("firstHeader", headersFooters.FirstHeader);
			}
			if (headersFooters.FirstFooter != null)
			{
				A_1.WriteElementString("firstFooter", headersFooters.FirstFooter);
			}
			A_1.WriteEndElement();
		}
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x0002FC40 File Offset: 0x0002EC40
	private new void c(cz A_0, XmlTextWriter A_1)
	{
		if (A_0 != null && A_0.g != null)
		{
			foreach (string a_ in A_0.g)
			{
				cj.a(a_, A_1);
			}
		}
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x0002FCA0 File Offset: 0x0002ECA0
	private new void b(cz A_0, XmlTextWriter A_1)
	{
		if (A_0 != null)
		{
			cj.a(A_0.f, A_1);
		}
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x0002FCB4 File Offset: 0x0002ECB4
	private new void e(ExcelWorksheet A_0, XmlTextWriter A_1)
	{
		cz cz = A_0.z as cz;
		if ((cz != null && (cz.j != null || cz.k != null)) || !A_0.ViewOptions.OutlineRowButtonsBelow || !A_0.ViewOptions.OutlineColumnButtonsRight || A_0.PrintOptions.FitToPage)
		{
			A_1.WriteStartElement("sheetPr");
			if (cz != null && cz.j != null)
			{
				A_1.WriteAttributeString("codeName", cz.j);
			}
			if (cz != null && cz.k != null)
			{
				A_1.WriteRaw(cz.k);
			}
			if (!A_0.ViewOptions.OutlineRowButtonsBelow || !A_0.ViewOptions.OutlineColumnButtonsRight)
			{
				A_1.WriteStartElement("outlinePr");
				if (!A_0.ViewOptions.OutlineRowButtonsBelow)
				{
					A_1.WriteAttributeString("summaryBelow", "0");
				}
				if (!A_0.ViewOptions.OutlineColumnButtonsRight)
				{
					A_1.WriteAttributeString("summaryRight", "0");
				}
				A_1.WriteEndElement();
			}
			if (A_0.PrintOptions.FitToPage)
			{
				A_1.WriteStartElement("pageSetUpPr");
				A_1.WriteAttributeString("fitToPage", "1");
				A_1.WriteEndElement();
			}
			A_1.WriteEndElement();
		}
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x0002FDE4 File Offset: 0x0002EDE4
	private new void d(ExcelWorksheet A_0, XmlTextWriter A_1)
	{
		A_1.WriteStartElement("sheetFormatPr");
		A_1.WriteAttributeString("defaultRowHeight", ((double)A_0.DefaultRowHeight / 20.0).ToString("G17", CultureInfo.InvariantCulture));
		if (A_0.DefaultColumnWidth != 2340)
		{
			A_1.WriteAttributeString("defaultColWidth", ((double)A_0.DefaultColumnWidth / 256.0).ToString("G17", CultureInfo.InvariantCulture));
		}
		if (A_0.Rows.a > 0)
		{
			A_1.WriteAttributeString("outlineLevelRow", A_0.Rows.a.ToString());
		}
		if (A_0.Columns.a > 0)
		{
			A_1.WriteAttributeString("outlineLevelCol", A_0.Rows.a.ToString());
		}
		A_1.WriteEndElement();
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x0002FEC0 File Offset: 0x0002EEC0
	private new string a(string A_0, string A_1, string A_2)
	{
		A_2 = A_2.ToLower();
		for (int i = 0; i < 1000; i++)
		{
			string text = Path.Combine(A_0, A_1 + this.k.Next(10000).ToString() + "." + A_2);
			if (!this.c.Contains(text) && !this.a.a.Contains(text))
			{
				return text;
			}
		}
		throw new SpreadsheetException("Internal: FileName could not be assigned!");
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x0002FF40 File Offset: 0x0002EF40
	private new void a(ExcelWorksheet A_0, XmlTextWriter A_1, b1 A_2)
	{
		SpreadsheetHyperlinkCollection hyperlinks = A_0.Hyperlinks;
		if (hyperlinks.Count > 0)
		{
			A_1.WriteStartElement("hyperlinks");
			foreach (SpreadsheetHyperlink spreadsheetHyperlink in hyperlinks)
			{
				A_1.WriteStartElement("hyperlink");
				CellRange mergedRange = A_0.Cells[spreadsheetHyperlink.Row, spreadsheetHyperlink.Column].MergedRange;
				string value = (mergedRange == null) ? CellRange.RowColumnToPosition(spreadsheetHyperlink.Row, spreadsheetHyperlink.Column) : (mergedRange.StartPosition + ":" + mergedRange.EndPosition);
				A_1.WriteAttributeString("ref", value);
				if (!spreadsheetHyperlink.IsExternal)
				{
					A_1.WriteAttributeString("location", spreadsheetHyperlink.Location);
				}
				else
				{
					A_1.WriteAttributeString("r:id", A_2.a("http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink", spreadsheetHyperlink.Location, "External"));
				}
				if (spreadsheetHyperlink.ToolTip != string.Empty)
				{
					A_1.WriteAttributeString("tooltip", spreadsheetHyperlink.ToolTip);
				}
				A_1.WriteEndElement();
			}
			A_1.WriteEndElement();
		}
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x00030078 File Offset: 0x0002F078
	private new void a(cz A_0, XmlTextWriter A_1, string A_2)
	{
		XmlDocument xmlDocument = new XmlDocument();
		if (this.c.Contains(A_0.h))
		{
			xmlDocument.Load(this.b.ab.a(A_0.h));
			XmlNode xmlNode = xmlDocument.GetElementsByTagName("xml")[0];
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("x", "urn:schemas-microsoft-com:office:excel");
			foreach (object obj in xmlNode.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				if ((!(xmlNode2.Name == "v:shapetype") || !(xmlNode2.Attributes["id"].Value == "GemComType")) && xmlNode2.SelectSingleNode("child::x:ClientData[attribute::ObjectType=\"Note\"]", xmlNamespaceManager) == null && xmlNode2.Name != "o:shapelayout")
				{
					xmlNode2.WriteTo(A_1);
				}
			}
		}
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x00030194 File Offset: 0x0002F194
	private new void a(ExcelWorksheet A_0, string A_1, string A_2)
	{
		XmlTextWriter xmlTextWriter = null;
		XmlTextWriter xmlTextWriter2 = null;
		int num = 0;
		cz cz = A_0.z as cz;
		b1 b = new b1();
		try
		{
			using (IEnumerator enumerator = A_0.Shapes.d())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					a8 a = (a8)obj;
					if (a is dk)
					{
						if (xmlTextWriter == null)
						{
							Stream w = this.a.b(A_2, "application/vnd.openxmlformats-officedocument.spreadsheetml.comments+xml");
							xmlTextWriter2 = new XmlTextWriter(w, new UTF8Encoding(false));
							xmlTextWriter = this.d(A_1);
							this.o(xmlTextWriter);
							this.n(xmlTextWriter);
							this.m(xmlTextWriter);
							xmlTextWriter2.WriteStartDocument(true);
							xmlTextWriter2.WriteStartElement("comments");
							xmlTextWriter2.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
							this.p(xmlTextWriter2);
							xmlTextWriter2.WriteStartElement("commentList");
						}
						num++;
						this.a(xmlTextWriter, (dk)a, num);
						this.b(xmlTextWriter2, (dk)a, num);
					}
				}
			}
			if (cz != null && cz.h != null)
			{
				b.a(cz.h, this.b.ab);
				if (xmlTextWriter == null)
				{
					xmlTextWriter = this.d(A_1);
					this.o(xmlTextWriter);
					this.n(xmlTextWriter);
				}
				this.a(cz, xmlTextWriter, A_1);
			}
			if (xmlTextWriter != null)
			{
				xmlTextWriter.WriteEndElement();
			}
			if (xmlTextWriter2 != null)
			{
				xmlTextWriter2.WriteEndElement();
				xmlTextWriter2.WriteEndElement();
			}
			this.a(b);
			if (xmlTextWriter != null)
			{
				b.b(A_1, this.a);
			}
		}
		finally
		{
			if (xmlTextWriter != null)
			{
				xmlTextWriter.Close();
			}
			if (xmlTextWriter2 != null)
			{
				xmlTextWriter2.Close();
			}
		}
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x00030360 File Offset: 0x0002F360
	private new void a(b1 A_0)
	{
		foreach (object obj in A_0.e("http://schemas.openxmlformats.org/officeDocument/2006/relationships/image"))
		{
			string path = (string)obj;
			string text = Path.Combine("/xl/media/", Path.GetFileName(path));
			string a_ = (string)this.c[text];
			if (!this.a.a.Contains(text))
			{
				using (Stream stream = this.a.b(text, a_))
				{
					cj.b(this.b.ab.a(text), stream);
				}
			}
		}
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x00030434 File Offset: 0x0002F434
	private new XmlTextWriter d(string A_0)
	{
		Stream w = this.a.b(A_0, "application/vnd.openxmlformats-officedocument.vmlDrawing");
		return new XmlTextWriter(w, new UTF8Encoding(false));
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x00030460 File Offset: 0x0002F460
	private new void p(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("authors");
		foreach (object obj in this.j)
		{
			string text = (string)obj;
			A_0.WriteStartElement("author");
			A_0.WriteString(text);
			A_0.WriteEndElement();
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x000304DC File Offset: 0x0002F4DC
	private new void b(XmlTextWriter A_0, dk A_1, int A_2)
	{
		A_0.WriteStartElement("comment");
		A_0.WriteAttributeString("ref", CellRange.RowColumnToPosition(A_1.f(), A_1.i()));
		A_0.WriteAttributeString("authorId", this.j.IndexOf(A_1.g()).ToString());
		A_0.WriteStartElement("text");
		A_0.WriteStartElement("r");
		A_0.WriteStartElement("t");
		A_0.WriteString(A_1.e());
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x00030579 File Offset: 0x0002F579
	private new void o(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("xml");
		A_0.WriteAttributeString("xmlns:v", "urn:schemas-microsoft-com:vml");
		A_0.WriteAttributeString("xmlns:o", "urn:schemas-microsoft-com:office:office");
		A_0.WriteAttributeString("xmlns:x", "urn:schemas-microsoft-com:office:excel");
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x000305B8 File Offset: 0x0002F5B8
	private new void n(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("o:shapelayout");
		A_0.WriteAttributeString("v:ext", "edit");
		A_0.WriteStartElement("o:idmap");
		A_0.WriteAttributeString("v:ext", "edit");
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x00030607 File Offset: 0x0002F607
	private new void m(XmlTextWriter A_0)
	{
		A_0.WriteRaw(this.l);
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x00030618 File Offset: 0x0002F618
	private new void a(XmlTextWriter A_0, dk A_1, int A_2)
	{
		this.m.Seek(0L, SeekOrigin.Begin);
		XmlTextReader xmlTextReader = new XmlTextReader(this.m);
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.Name != "xml")
			{
				if (xmlTextReader.Name == "v:shape" && xmlTextReader.NodeType == XmlNodeType.Element)
				{
					A_0.WriteStartElement("v:shape");
					A_0.WriteAttributeString("id", xmlTextReader.GetAttribute("id") + A_2.ToString());
					A_0.WriteAttributeString("type", xmlTextReader.GetAttribute("type"));
					string text = xmlTextReader.GetAttribute("style");
					if (A_1.h())
					{
						text = text.Replace("hidden", "visible");
					}
					A_0.WriteAttributeString("style", text);
					A_0.WriteAttributeString("fillcolor", xmlTextReader.GetAttribute("fillcolor"));
					A_0.WriteAttributeString("o:insetmode", xmlTextReader.GetAttribute("o:insetmode"));
				}
				else if (xmlTextReader.Name == "x:Row" || xmlTextReader.Name == "x:Column")
				{
					int a_;
					if (xmlTextReader.Name == "x:Row")
					{
						a_ = A_1.f();
					}
					else
					{
						a_ = A_1.i();
					}
					this.a(A_0, a_, xmlTextReader.Name);
					xmlTextReader.Read();
					xmlTextReader.Read();
				}
				else if (xmlTextReader.Name == "x:AutoFill" && xmlTextReader.NodeType == XmlNodeType.Element)
				{
					this.a(A_0, A_1);
					global::o.a(xmlTextReader, A_0, string.Empty);
				}
				else if (xmlTextReader.Name == "x:ClientData")
				{
					if (A_1.h())
					{
						A_0.WriteStartElement("x:Visible");
						A_0.WriteEndElement();
					}
					global::o.a(xmlTextReader, A_0, string.Empty);
				}
				else
				{
					global::o.a(xmlTextReader, A_0, string.Empty);
				}
			}
		}
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x00030808 File Offset: 0x0002F808
	private new void a(XmlTextWriter A_0, dk A_1)
	{
		if (!A_1.j)
		{
			A_1.j(15);
			A_1.g(10);
			A_1.k(15);
			A_1.h(4);
			if (A_1.i() < 16384)
			{
				A_1.i(A_1.i() + 1);
			}
			else
			{
				A_1.i(16384);
			}
			if (A_1.j() <= 16382)
			{
				A_1.m(A_1.j() + 2);
			}
			else
			{
				A_1.m(16384);
			}
			if (A_1.f() > 0)
			{
				A_1.l(A_1.f() - 1);
			}
			else
			{
				A_1.l(0);
			}
			if (A_1.r() <= 1048572)
			{
				A_1.f(A_1.r() + 4);
			}
			else
			{
				A_1.f(1048576);
			}
		}
		string text = string.Concat(new string[]
		{
			A_1.j().ToString(),
			", ",
			A_1.k().ToString(),
			", ",
			A_1.r().ToString(),
			", ",
			A_1.p().ToString(),
			", ",
			A_1.n().ToString(),
			", ",
			A_1.q().ToString(),
			", ",
			A_1.s().ToString(),
			", ",
			A_1.l().ToString()
		});
		A_0.WriteStartElement("x:Anchor");
		A_0.WriteString(text);
		A_0.WriteEndElement();
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x000309CA File Offset: 0x0002F9CA
	private new void a(XmlTextWriter A_0, int A_1, string A_2)
	{
		A_0.WriteStartElement(A_2);
		A_0.WriteString(A_1.ToString());
		A_0.WriteEndElement();
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x000309E8 File Offset: 0x0002F9E8
	private new void a(cz A_0, XmlTextWriter A_1)
	{
		if (A_0 != null && A_0.a != null && this.c.Contains(A_0.a))
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(this.b.ab.a(A_0.a));
			XmlNode xmlNode = xmlDocument.GetElementsByTagName("xdr:wsDr")[0];
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("xdr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
			foreach (object obj in xmlNode.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				if (xmlNode2.SelectSingleNode("child::xdr:pic", xmlNamespaceManager) == null)
				{
					xmlNode2.WriteTo(A_1);
				}
			}
		}
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x00030AD0 File Offset: 0x0002FAD0
	private new void a(ExcelWorksheet A_0, string A_1)
	{
		int num = 2;
		int num2 = 1;
		b1 b = new b1();
		cz cz = A_0.z as cz;
		ExcelPictureCollection pictures = A_0.Pictures;
		if (this.n == null && pictures.Count > 0)
		{
			this.n = new Dictionary<Stream, string>();
		}
		Stream w = this.a.b(A_1, "application/vnd.openxmlformats-officedocument.drawing+xml");
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w, new UTF8Encoding(false));
		try
		{
			xmlTextWriter.WriteStartDocument(true);
			xmlTextWriter.WriteStartElement("xdr:wsDr");
			xmlTextWriter.WriteAttributeString("xmlns:xdr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
			xmlTextWriter.WriteAttributeString("xmlns:a", "http://schemas.openxmlformats.org/drawingml/2006/main");
			if (cz != null && cz.a != null)
			{
				b.a(cz.a, this.b.ab);
				b.c("http://schemas.openxmlformats.org/officeDocument/2006/relationships/image");
				this.c.Remove(b1.a(cz.a));
			}
			foreach (ExcelPicture excelPicture in pictures)
			{
				PositioningMode positioning = excelPicture.Positioning;
				string value = "";
				if (excelPicture.TopLeftCell == null || excelPicture.BottomRightCell == null)
				{
					excelPicture.b();
				}
				bool flag = false;
				string text;
				if (!this.n.TryGetValue(excelPicture.ImageStream, out text))
				{
					text = this.a("/xl/media/", "GemImage", excelPicture.PictureFormat.ToString());
					this.n.Add(excelPicture.ImageStream, text);
					flag = true;
				}
				xmlTextWriter.WriteStartElement("xdr:twoCellAnchor");
				switch (positioning)
				{
				case PositioningMode.FreeFloating:
					value = "absolute";
					break;
				case PositioningMode.Move:
					value = "oneCell";
					break;
				case PositioningMode.MoveAndSize:
					value = "twoCell";
					break;
				}
				xmlTextWriter.WriteAttributeString("editAs", value);
				xmlTextWriter.WriteStartElement("xdr:from");
				this.a(excelPicture.TopLeftCell, xmlTextWriter);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("xdr:to");
				this.a(excelPicture.BottomRightCell, xmlTextWriter);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("xdr:pic");
				xmlTextWriter.WriteStartElement("xdr:nvPicPr");
				xmlTextWriter.WriteStartElement("xdr:cNvPr");
				xmlTextWriter.WriteAttributeString("id", num.ToString());
				xmlTextWriter.WriteAttributeString("name", "Picture " + num2.ToString());
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("xdr:cNvPicPr");
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("xdr:blipFill");
				xmlTextWriter.WriteStartElement("a:blip");
				xmlTextWriter.WriteAttributeString("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
				xmlTextWriter.WriteAttributeString("r:embed", b.a("http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", text, null));
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("a:stretch");
				xmlTextWriter.WriteStartElement("a:fillRect");
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("xdr:spPr");
				xmlTextWriter.WriteStartElement("a:prstGeom");
				xmlTextWriter.WriteAttributeString("prst", "rect");
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("xdr:clientData");
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				num2++;
				num++;
				if (flag)
				{
					this.a(excelPicture, text);
				}
			}
			this.a(cz, xmlTextWriter);
			if (cz != null && cz.a != null && --cz.c == 0)
			{
				this.c.Remove(cz.a);
			}
			xmlTextWriter.WriteEndElement();
			b.b(A_1, this.a);
		}
		finally
		{
			xmlTextWriter.Close();
		}
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x00030ED8 File Offset: 0x0002FED8
	private new void a(AnchorCell A_0, XmlTextWriter A_1)
	{
		A_1.WriteStartElement("xdr:col");
		A_1.WriteString(A_0.Column.Index.ToString());
		A_1.WriteEndElement();
		A_1.WriteStartElement("xdr:colOff");
		A_1.WriteString(A_0.ColumnOffset.ToString());
		A_1.WriteEndElement();
		A_1.WriteStartElement("xdr:row");
		A_1.WriteString(A_0.Row.Index.ToString());
		A_1.WriteEndElement();
		A_1.WriteStartElement("xdr:rowOff");
		A_1.WriteString(A_0.RowOffset.ToString());
		A_1.WriteEndElement();
	}

	// Token: 0x060006F0 RID: 1776 RVA: 0x00030F84 File Offset: 0x0002FF84
	private new void a(ExcelPicture A_0, string A_1)
	{
		string extension = Path.GetExtension(A_1);
		A_0.ImageStream.Seek(0L, SeekOrigin.Begin);
		Stream stream = this.a.b(A_1, "image/" + extension.Substring(1));
		try
		{
			cj.b(A_0.ImageStream, stream);
		}
		finally
		{
			stream.Close();
		}
	}

	// Token: 0x060006F1 RID: 1777 RVA: 0x00030FEC File Offset: 0x0002FFEC
	private new void b(ExcelPrintOptions A_0, XmlTextWriter A_1)
	{
		A_1.WriteStartElement("pageMargins");
		A_1.WriteAttributeString("left", A_0.LeftMargin.ToString("G17", CultureInfo.InvariantCulture));
		A_1.WriteAttributeString("right", A_0.RightMargin.ToString("G17", CultureInfo.InvariantCulture));
		A_1.WriteAttributeString("top", A_0.TopMargin.ToString("G17", CultureInfo.InvariantCulture));
		A_1.WriteAttributeString("bottom", A_0.BottomMargin.ToString("G17", CultureInfo.InvariantCulture));
		A_1.WriteAttributeString("header", A_0.HeaderMargin.ToString("G17", CultureInfo.InvariantCulture));
		A_1.WriteAttributeString("footer", A_0.FooterMargin.ToString("G17", CultureInfo.InvariantCulture));
		A_1.WriteEndElement();
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x000310E0 File Offset: 0x000300E0
	private new void a(ExcelPrintOptions A_0, XmlTextWriter A_1)
	{
		A_1.WriteStartElement("pageSetup");
		if (A_0.PrintBlackWhite)
		{
			A_1.WriteAttributeString("blackAndWhite", "1");
		}
		if (A_0.DraftQuality)
		{
			A_1.WriteAttributeString("draft", "1");
		}
		if (A_0.UseStartPageNumber)
		{
			A_1.WriteAttributeString("useFirstPageNumber", "1");
		}
		if (A_0.Portrait)
		{
			A_1.WriteAttributeString("orientation", "portrait");
		}
		else
		{
			A_1.WriteAttributeString("orientation", "landscape");
		}
		if (A_0.PrintCellNotes)
		{
			if (A_0.PrintNotesSheetEnd)
			{
				A_1.WriteAttributeString("cellComments", "atEnd");
			}
			else
			{
				A_1.WriteAttributeString("cellComments", "asDisplayed");
			}
		}
		if (A_0.PrintPagesInRows)
		{
			A_1.WriteAttributeString("pageOrder", "overThenDown");
		}
		A_1.WriteAttributeString("scale", A_0.AutomaticPageBreakScalingFactor.ToString());
		A_1.WriteAttributeString("paperSize", A_0.PaperSize.ToString());
		A_1.WriteAttributeString("firstPageNumber", A_0.StartPageNumber.ToString());
		A_1.WriteAttributeString("fitToWidth", A_0.FitWorksheetWidthToPages.ToString());
		A_1.WriteAttributeString("fitToHeight", A_0.FitWorksheetHeightToPages.ToString());
		A_1.WriteAttributeString("horizontalDpi", A_0.PrintResolution.ToString());
		A_1.WriteAttributeString("verticalDpi", A_0.VerticalPrintResolution.ToString());
		A_1.WriteAttributeString("copies", A_0.NumberOfCopies.ToString());
		A_1.WriteEndElement();
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x00031288 File Offset: 0x00030288
	private new void c(ExcelWorksheet A_0, XmlTextWriter A_1)
	{
		A_1.WriteStartElement("sheetViews");
		A_1.WriteStartElement("sheetView");
		if (A_0 == this.b.Worksheets.ActiveWorksheet)
		{
			A_1.WriteAttributeString("tabSelected", "1");
		}
		A_1.WriteAttributeString("workbookViewId", "0");
		A_1.WriteAttributeString("topLeftCell", CellRange.RowColumnToPosition(A_0.ViewOptions.FirstVisibleRow, A_0.ViewOptions.FirstVisibleColumn));
		A_1.WriteAttributeString("zoomScaleNormal", A_0.ViewOptions.Zoom.ToString());
		A_1.WriteAttributeString("zoomScaleSheetLayoutView", A_0.ViewOptions.PageBreakViewZoom.ToString());
		if (A_0.ViewOptions.ShowFormulas)
		{
			A_1.WriteAttributeString("showFormulas", "1");
		}
		if (!A_0.ViewOptions.ShowGridLines)
		{
			A_1.WriteAttributeString("showGridLines", "0");
		}
		if (!A_0.ViewOptions.ShowSheetHeaders)
		{
			A_1.WriteAttributeString("showRowColHeaders", "0");
		}
		if (!A_0.ViewOptions.ShowZeroValues)
		{
			A_1.WriteAttributeString("showZeros", "0");
		}
		if (A_0.ViewOptions.ShowColumnsFromRightToLeft)
		{
			A_1.WriteAttributeString("rightToLeft", "1");
		}
		if (!A_0.ViewOptions.ShowOutlineSymbols)
		{
			A_1.WriteAttributeString("showOutlineSymbols", "0");
		}
		if (A_0.ViewOptions.ShowInPageBreakPreview)
		{
			A_1.WriteAttributeString("zoomScale", A_0.ViewOptions.PageBreakViewZoom.ToString());
			A_1.WriteAttributeString("view", "pageBreakPreview");
		}
		else
		{
			A_1.WriteAttributeString("zoomScale", A_0.ViewOptions.Zoom.ToString());
			A_1.WriteAttributeString("view", "normal");
		}
		if (A_0.HasSplitOrFreezePanes)
		{
			WorksheetPanes panes = A_0.Panes;
			A_1.WriteStartElement("pane");
			if (panes.XSplit != 0f)
			{
				A_1.WriteAttributeString("xSplit", panes.XSplit.ToString());
			}
			if (panes.YSplit != 0f)
			{
				A_1.WriteAttributeString("ySplit", panes.YSplit.ToString());
			}
			if (panes.TopLeftCell != null)
			{
				A_1.WriteAttributeString("topLeftCell", panes.TopLeftCell);
			}
			A_1.WriteAttributeString("activePane", global::o.c(panes.ActivePane.ToString()));
			A_1.WriteAttributeString("state", global::o.c(panes.State.ToString()));
			A_1.WriteEndElement();
		}
		A_1.WriteEndElement();
		A_1.WriteEndElement();
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x00031530 File Offset: 0x00030530
	private new static void a(ICollection A_0, XmlTextWriter A_1)
	{
		if (A_0.Count > 0)
		{
			A_1.WriteStartElement("mergeCells");
			A_1.WriteAttributeString("count", A_0.Count.ToString());
			foreach (object obj in A_0)
			{
				d5 d = (d5)obj;
				string value = d.StartPosition + ":" + d.EndPosition;
				A_1.WriteStartElement("mergeCell");
				A_1.WriteAttributeString("ref", value);
				A_1.WriteEndElement();
			}
			A_1.WriteEndElement();
		}
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x000315EC File Offset: 0x000305EC
	private new void a(string A_0, bool A_1)
	{
		Hashtable hashtable = new Hashtable();
		foreach (object obj in this.c)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			string key = (string)dictionaryEntry.Key;
			string text = (string)dictionaryEntry.Value;
			if (text != A_0 && (A_1 || !text.StartsWith(A_0)))
			{
				hashtable.Add(key, text);
			}
		}
		this.c = hashtable;
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x0003168C File Offset: 0x0003068C
	private new void b(ExcelWorksheet A_0, XmlTextWriter A_1)
	{
		int count = A_0.Columns.Count;
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < count; i++)
		{
			ExcelColumn excelColumn = A_0.Columns[i];
			if (excelColumn.Width != A_0.DefaultColumnWidth || excelColumn.OutlineLevel > 0 || excelColumn.Collapsed || excelColumn.Hidden || !excelColumn.IsStyleDefault)
			{
				arrayList.Add(i);
			}
		}
		if (arrayList.Count > 0)
		{
			A_1.WriteStartElement("cols");
			foreach (object obj in arrayList)
			{
				int num = (int)obj;
				ExcelColumn excelColumn2 = A_0.Columns[num];
				A_1.WriteStartElement("col");
				string value = (num + 1).ToString();
				A_1.WriteAttributeString("min", value);
				A_1.WriteAttributeString("max", value);
				A_1.WriteAttributeString("width", ((float)excelColumn2.Width / 256f).ToString(CultureInfo.InvariantCulture));
				A_1.WriteAttributeString("customWidth", "1");
				global::o.a(A_1, excelColumn2, A_0.ViewOptions, A_0.Columns.a);
				if (!excelColumn2.IsStyleDefault)
				{
					this.a("style", excelColumn2.Style, A_1);
				}
				A_1.WriteEndElement();
			}
			A_1.WriteEndElement();
		}
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x00031820 File Offset: 0x00030820
	private new void a(ExcelWorksheet A_0, XmlTextWriter A_1)
	{
		A_1.WriteStartElement("sheetData");
		int num = A_0.Rows.Count;
		num = Math.Min(num, this.b.y - this.b.z);
		for (int i = 0; i < num; i++)
		{
			ExcelRow excelRow = A_0.Rows[i];
			ExcelCellCollection allocatedCells = excelRow.AllocatedCells;
			int count = allocatedCells.Count;
			A_1.WriteStartElement("row");
			A_1.WriteAttributeString("r", ExcelRowCollection.RowIndexToName(i));
			if (excelRow.Height != A_0.DefaultRowHeight)
			{
				A_1.WriteAttributeString("ht", ((float)excelRow.Height / 20f).ToString(CultureInfo.InvariantCulture));
				A_1.WriteAttributeString("customHeight", "1");
			}
			global::o.a(A_1, excelRow, A_0.ViewOptions, A_0.Rows.a);
			if (!excelRow.IsStyleDefault)
			{
				A_1.WriteAttributeString("customFormat", "1");
				this.a("s", excelRow.Style, A_1);
			}
			for (int j = 0; j < count; j++)
			{
				if (allocatedCells[j].HasComment)
				{
					dk dk = allocatedCells[j].Comment.Shape;
					string text = dk.g();
					dk.c(i);
					dk.d(j);
					if (!this.j.Contains(text))
					{
						this.j.Add(text);
					}
				}
				if (allocatedCells[j].HasHyperlink)
				{
					SpreadsheetHyperlink hyperlink = allocatedCells[j].Hyperlink;
					hyperlink.Row = i;
					hyperlink.Column = j;
				}
				this.a(allocatedCells[j], i, j, A_1);
			}
			A_1.WriteEndElement();
		}
		A_1.WriteEndElement();
	}

	// Token: 0x060006F8 RID: 1784 RVA: 0x000319F0 File Offset: 0x000309F0
	private new static void a(XmlTextWriter A_0, ExcelColumnRowBase A_1, ExcelViewOptions A_2, int A_3)
	{
		if (A_1.OutlineLevel > 0)
		{
			A_0.WriteAttributeString("outlineLevel", A_1.OutlineLevel.ToString());
		}
		if (A_1.Collapsed)
		{
			A_0.WriteAttributeString("collapsed", "1");
		}
		if (A_1.Hidden)
		{
			A_0.WriteAttributeString("hidden", "1");
		}
	}

	// Token: 0x060006F9 RID: 1785 RVA: 0x00031A50 File Offset: 0x00030A50
	private new void a(ExcelCell A_0, int A_1, int A_2, XmlTextWriter A_3)
	{
		d5 d = (d5)A_0.MergedRange;
		object obj;
		string text;
		CellStyle cellStyle;
		if (d != null)
		{
			if (A_1 == d.FirstRowIndex && A_2 == d.FirstColumnIndex)
			{
				obj = d.Value;
				text = d.Formula;
			}
			else
			{
				obj = null;
				text = null;
			}
			cellStyle = d.c(A_1, A_2);
		}
		else
		{
			obj = A_0.Value;
			if (A_0.IsStyleDefault)
			{
				cellStyle = null;
			}
			else
			{
				cellStyle = A_0.Style;
			}
			text = A_0.Formula;
		}
		cellStyle = CellStyle.a(A_0.Parent, A_1, A_2, d, obj, cellStyle);
		if (cellStyle != null || obj != null || text != null)
		{
			A_3.WriteStartElement("c");
			A_3.WriteAttributeString("r", CellRange.RowColumnToPosition(A_1, A_2));
			if (cellStyle != null)
			{
				this.a("s", cellStyle, A_3);
			}
			string text2 = null;
			if (obj != null)
			{
				string text3;
				this.a(obj, out text3, out text2);
				if (text3 != null)
				{
					A_3.WriteAttributeString("t", text3);
				}
			}
			if (text != null)
			{
				this.a(A_0.FormulaInternal, A_3);
			}
			if (text2 != null)
			{
				A_3.WriteElementString("v", text2);
			}
			A_3.WriteEndElement();
		}
	}

	// Token: 0x060006FA RID: 1786 RVA: 0x00031B58 File Offset: 0x00030B58
	private new void a(string A_0, CellStyle A_1, XmlTextWriter A_2)
	{
		A_2.WriteAttributeString(A_0, this.a(A_1).ToString());
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x00031B7C File Offset: 0x00030B7C
	private new int a(CellStyle A_0)
	{
		d0 d = A_0.Element;
		if (d.a == null)
		{
			this.a(d);
		}
		return d.a.a;
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x00031BAC File Offset: 0x00030BAC
	private new void a(d0 A_0)
	{
		fi fi = new fi();
		fi.a = this.e.Add(A_0);
		fi.b = this.f.Add(A_0.n);
		if (A_0.m.Length == 0)
		{
			fi.f = 0;
		}
		else
		{
			fi.f = this.g.Add(A_0.m);
		}
		d2 value = new d2(A_0.d, A_0.f, A_0.e);
		fi.g = this.h.Add(value);
		ff value2 = new ff(A_0.o, A_0.p, A_0.q);
		fi.h = this.i.Add(value2);
		A_0.a = fi;
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x00031C70 File Offset: 0x00030C70
	private new void a(object A_0, out string A_1, out string A_2)
	{
		A_1 = null;
		string fullName;
		if ((fullName = A_0.GetType().FullName) == null)
		{
			goto IL_1FE;
		}
		if (ep.aj == null)
		{
			ep.aj = new Dictionary<string, int>(13)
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
		if (ep.aj.TryGetValue(fullName, out num))
		{
			switch (num)
			{
			case 0:
			{
				long num2 = (long)A_0;
				if (num2 < -1000000000000000L || num2 > 1000000000000000L)
				{
					goto IL_1FE;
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
				A_2 = ((float)A_0).ToString(CultureInfo.InvariantCulture);
				return;
			case 8:
				goto IL_166;
			case 9:
				A_2 = ((decimal)A_0).ToString(CultureInfo.InvariantCulture);
				return;
			case 10:
				A_1 = "b";
				if ((bool)A_0)
				{
					A_2 = "1";
					return;
				}
				A_2 = "0";
				return;
			case 11:
				goto IL_1B8;
			case 12:
				A_0 = bd.a((DateTime)A_0, this.b.Use1904DateSystem);
				goto IL_166;
			default:
				goto IL_1FE;
			}
			A_2 = A_0.ToString();
			return;
			IL_166:
			A_2 = ((double)A_0).ToString("G17", CultureInfo.InvariantCulture);
			return;
		}
		goto IL_1FE;
		IL_1B8:
		A_1 = "s";
		A_2 = this.d.Add((string)A_0).ToString();
		return;
		IL_1FE:
		A_0 = A_0.ToString();
		goto IL_1B8;
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x00031E84 File Offset: 0x00030E84
	private new void a(a1 A_0, XmlTextWriter A_1)
	{
		string text = A_0.e().Substring(1);
		A_1.WriteStartElement("f");
		A_1.WriteAttributeString("ca", "1");
		A_1.WriteString(text);
		A_1.WriteEndElement();
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x00031EC8 File Offset: 0x00030EC8
	private new static void a(XmlReader A_0, XmlWriter A_1, string A_2)
	{
		switch (A_0.NodeType)
		{
		case XmlNodeType.Element:
		{
			A_1.WriteStartElement((A_0.NamespaceURI == A_2) ? string.Empty : A_0.Prefix, A_0.LocalName, A_0.NamespaceURI);
			bool isEmptyElement = A_0.IsEmptyElement;
			while (A_0.MoveToNextAttribute())
			{
				if (A_0.Value == A_2 && A_0.Prefix == "xmlns")
				{
					A_1.WriteAttributeString("xmlns", A_2);
				}
				else
				{
					A_1.WriteAttributeString(A_0.LocalName, A_0.NamespaceURI, A_0.Value);
				}
			}
			if (isEmptyElement)
			{
				A_1.WriteEndElement();
				return;
			}
			break;
		}
		case XmlNodeType.Attribute:
		case XmlNodeType.Entity:
		case XmlNodeType.Document:
		case XmlNodeType.DocumentFragment:
		case XmlNodeType.Notation:
		case XmlNodeType.EndEntity:
			break;
		case XmlNodeType.Text:
			A_1.WriteString(A_0.Value);
			return;
		case XmlNodeType.CDATA:
			A_1.WriteCData(A_0.Value);
			return;
		case XmlNodeType.EntityReference:
			A_1.WriteEntityRef(A_0.Name);
			return;
		case XmlNodeType.ProcessingInstruction:
		case XmlNodeType.XmlDeclaration:
			A_1.WriteProcessingInstruction(A_0.Name, A_0.Value);
			return;
		case XmlNodeType.Comment:
			A_1.WriteComment(A_0.Value);
			return;
		case XmlNodeType.DocumentType:
			A_1.WriteDocType(A_0.Name, A_0.GetAttribute("PUBLIC"), A_0.GetAttribute("SYSTEM"), A_0.Value);
			return;
		case XmlNodeType.Whitespace:
		case XmlNodeType.SignificantWhitespace:
			A_1.WriteWhitespace(A_0.Value);
			return;
		case XmlNodeType.EndElement:
			A_1.WriteFullEndElement();
			break;
		default:
			return;
		}
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x00032040 File Offset: 0x00031040
	private new void a(ExcelWorksheetCollection A_0, string[] A_1)
	{
		string text = "/xl/workbook.xml";
		Stream w = this.a.b(text, this.f());
		this.c.Remove(text);
		Stream input = this.b.ab.a(text);
		using (XmlTextReader xmlTextReader = new XmlTextReader(input))
		{
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(w, new UTF8Encoding(false)))
			{
				bool flag = false;
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.NodeType == XmlNodeType.Element)
					{
						string localName;
						if ((localName = xmlTextReader.LocalName) != null)
						{
							if (localName == "sheets")
							{
								global::o.a(A_0, A_1, xmlTextReader, xmlTextWriter);
								continue;
							}
							if (localName == "workbookView")
							{
								xmlTextWriter.WriteStartElement("workbookView");
								int num = global::o.a(A_0);
								if (num > 0)
								{
									xmlTextWriter.WriteAttributeString("firstSheet", num.ToString());
								}
								xmlTextWriter.WriteAttributeString("activeTab", A_0.d().ToString());
								xmlTextWriter.WriteEndElement();
								continue;
							}
							if (localName == "definedNames")
							{
								global::o.a(A_0, xmlTextReader, xmlTextWriter, false);
								flag = true;
								continue;
							}
							if (localName == "workbookPr")
							{
								xmlTextWriter.WriteStartElement("workbookPr");
								if (this.b.Use1904DateSystem)
								{
									xmlTextWriter.WriteAttributeString("date1904", "1");
								}
								while (xmlTextReader.MoveToNextAttribute())
								{
									if (xmlTextReader.Name != "date1904")
									{
										xmlTextWriter.WriteAttributeString(xmlTextReader.LocalName, xmlTextReader.NamespaceURI, xmlTextReader.Value);
									}
								}
								xmlTextWriter.WriteEndElement();
								continue;
							}
						}
						if (!flag && global::o.a(xmlTextReader))
						{
							global::o.a(A_0, xmlTextReader, xmlTextWriter, true);
							flag = true;
						}
						global::o.a(xmlTextReader, xmlTextWriter, "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
					}
					else
					{
						if (xmlTextReader.NodeType == XmlNodeType.EndElement && xmlTextReader.LocalName == "workbook" && !flag)
						{
							global::o.a(A_0, xmlTextReader, xmlTextWriter, true);
							flag = true;
						}
						global::o.a(xmlTextReader, xmlTextWriter, "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
					}
				}
				if (!flag)
				{
					global::o.a(A_0, xmlTextReader, xmlTextWriter, true);
				}
			}
		}
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x000322A0 File Offset: 0x000312A0
	private new string f()
	{
		XlsxType valueOrDefault = this.h().Type.GetValueOrDefault();
		XlsxType? xlsxType;
		if (xlsxType != null)
		{
			switch (valueOrDefault)
			{
			case XlsxType.Xlsx:
				return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml";
			case XlsxType.Xlsm:
				return "application/vnd.ms-excel.sheet.macroEnabled.main+xml";
			case XlsxType.Xltx:
				return "application/vnd.openxmlformats-officedocument.spreadsheetml.template.main+xml";
			case XlsxType.Xltm:
				return "application/vnd.ms-excel.template.macroEnabled.main+xml";
			}
		}
		cy cy = this.b.ac as cy;
		string text = (cy != null && cy.b != null) ? cy.b : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml";
		if (text.IndexOf(".template.") != -1)
		{
			text = text.Replace(".template.", ".sheet.");
		}
		return text;
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x00032344 File Offset: 0x00031344
	private new static bool a(XmlTextReader A_0)
	{
		string name;
		switch (name = A_0.Name)
		{
		case "calcPr":
		case "oleSize":
		case "customWorkbookViews":
		case "pivotCaches":
		case "smartTagPr":
		case "smartTagTypes":
		case "webPublishing":
		case "fileRecoveryPr":
		case "webPublishObjects":
		case "extLst":
			return true;
		}
		return false;
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x00032438 File Offset: 0x00031438
	private new static int a(ExcelWorksheetCollection A_0)
	{
		int num = 0;
		int num2 = 0;
		while (num2 < A_0.Count && A_0[num2].Visibility != SheetVisibility.Visible)
		{
			num++;
			num2++;
		}
		if (num >= A_0.Count)
		{
			return -1;
		}
		return num;
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x00032478 File Offset: 0x00031478
	private new static void a(ExcelWorksheetCollection A_0, string[] A_1, XmlTextReader A_2, XmlTextWriter A_3)
	{
		A_3.WriteStartElement("sheets");
		while (A_2.Read() && (A_2.NodeType != XmlNodeType.EndElement || !(A_2.Name == "sheets")))
		{
		}
		for (int i = 0; i < A_1.Length; i++)
		{
			ExcelWorksheet excelWorksheet = A_0[i];
			A_3.WriteStartElement("sheet");
			A_3.WriteAttributeString("name", A_0[i].Name);
			A_3.WriteAttributeString("sheetId", (i + 1).ToString());
			A_3.WriteAttributeString("r:id", A_1[i]);
			if (excelWorksheet.Visibility != SheetVisibility.Visible)
			{
				A_3.WriteAttributeString("state", (excelWorksheet.Visibility == SheetVisibility.Hidden) ? "hidden" : "veryHidden");
			}
			A_3.WriteEndElement();
		}
		A_3.WriteEndElement();
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x0003254C File Offset: 0x0003154C
	private new static void a(ExcelWorksheetCollection A_0, XmlTextReader A_1, XmlTextWriter A_2, bool A_3)
	{
		int num = 0;
		if (!A_3)
		{
			while (A_1.Read() && (A_1.NodeType != XmlNodeType.EndElement || !(A_1.Name == "definedNames")))
			{
			}
		}
		A_2.WriteStartElement("definedNames");
		foreach (ExcelWorksheet excelWorksheet in A_0)
		{
			foreach (NamedRange namedRange in excelWorksheet.NamedRanges)
			{
				string a_ = string.Concat(new string[]
				{
					"'",
					namedRange.Range.Parent.Name.Replace("'", "''"),
					"'!$",
					ExcelColumnCollection.ColumnIndexToName(namedRange.Range.FirstColumnIndex),
					"$",
					ExcelRowCollection.RowIndexToName(namedRange.Range.FirstRowIndex),
					":$",
					ExcelColumnCollection.ColumnIndexToName(namedRange.Range.LastColumnIndex),
					"$",
					ExcelRowCollection.RowIndexToName(namedRange.Range.LastRowIndex)
				});
				global::o.a(A_2, a_, num, namedRange.Name, namedRange.GlobalName);
			}
			num++;
		}
		foreach (DefinedName definedName in A_0.Parent.DefinedNames)
		{
			bool flag = true;
			int localSheetIndex = definedName.LocalSheetIndex;
			if (definedName.LocalSheetIndex != -1)
			{
				flag = false;
			}
			if (flag || localSheetIndex <= A_0.Count)
			{
				global::o.a(A_2, definedName.Value, definedName.LocalSheetIndex, definedName.Name, flag);
			}
		}
		A_2.WriteEndElement();
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x00032788 File Offset: 0x00031788
	private new static void a(XmlTextWriter A_0, string A_1, int A_2, string A_3, bool A_4)
	{
		A_0.WriteStartElement("definedName");
		A_0.WriteAttributeString("name", A_3);
		if (!A_4)
		{
			A_0.WriteAttributeString("localSheetId", A_2.ToString());
		}
		A_0.WriteString(A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x000327C4 File Offset: 0x000317C4
	private new void e()
	{
		Stream w = this.a.b("/xl/sharedStrings.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml");
		this.c.Remove("/xl/sharedStrings.xml");
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w, new UTF8Encoding(false));
		try
		{
			xmlTextWriter.WriteStartDocument(true);
			xmlTextWriter.WriteStartElement("sst");
			xmlTextWriter.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			string value = this.d.Count.ToString();
			xmlTextWriter.WriteAttributeString("count", value);
			xmlTextWriter.WriteAttributeString("uniqueCount", value);
			foreach (object obj in this.d)
			{
				string a_ = (string)obj;
				xmlTextWriter.WriteStartElement("si");
				string text = global::o.b(a_);
				xmlTextWriter.WriteStartElement("t");
				if (text.Length > 0 && (char.IsWhiteSpace(text, 0) || char.IsWhiteSpace(text, text.Length - 1)))
				{
					xmlTextWriter.WriteAttributeString("xml:space", "preserve");
				}
				xmlTextWriter.WriteString(text);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
		}
		finally
		{
			xmlTextWriter.Close();
		}
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x00032924 File Offset: 0x00031924
	private new void d()
	{
		Stream w = this.a.b("/xl/styles.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml");
		this.c.Remove("/xl/styles.xml");
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w, new UTF8Encoding(false));
		try
		{
			xmlTextWriter.WriteStartDocument(true);
			xmlTextWriter.WriteStartElement("styleSheet");
			xmlTextWriter.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			this.j(xmlTextWriter);
			this.i(xmlTextWriter);
			this.h(xmlTextWriter);
			this.g(xmlTextWriter);
			this.f(xmlTextWriter);
			this.d(xmlTextWriter);
			this.c(xmlTextWriter);
			this.k(xmlTextWriter);
			this.b(xmlTextWriter);
			this.a(xmlTextWriter);
			this.l(xmlTextWriter);
			xmlTextWriter.WriteEndElement();
		}
		finally
		{
			xmlTextWriter.Close();
		}
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x000329F4 File Offset: 0x000319F4
	private new void l(XmlTextWriter A_0)
	{
		cy cy = this.b.ac as cy;
		if (cy != null)
		{
			cj.a(cy.d, A_0);
		}
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x00032A24 File Offset: 0x00031A24
	private new void k(XmlTextWriter A_0)
	{
		cy cy = this.b.ac as cy;
		if (cy != null && cy.a != null)
		{
			cj.a(cy.a, A_0);
		}
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x00032A5C File Offset: 0x00031A5C
	private new void j(XmlTextWriter A_0)
	{
		int num = this.g.Count - 164;
		if (num <= 0)
		{
			return;
		}
		A_0.WriteStartElement("numFmts");
		A_0.WriteAttributeString("count", num.ToString());
		for (int i = 164; i < this.g.Count; i++)
		{
			string value = (string)this.g[i];
			A_0.WriteStartElement("numFmt");
			A_0.WriteAttributeString("numFmtId", i.ToString());
			A_0.WriteAttributeString("formatCode", value);
			A_0.WriteEndElement();
		}
		A_0.WriteEndElement();
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x00032B00 File Offset: 0x00031B00
	private new void i(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("fonts");
		A_0.WriteAttributeString("count", this.f.Count.ToString());
		foreach (object obj in this.f)
		{
			c7 c = (c7)obj;
			A_0.WriteStartElement("font");
			if (c.e == 700)
			{
				A_0.WriteStartElement("b");
				A_0.WriteEndElement();
			}
			if (c.f)
			{
				A_0.WriteStartElement("i");
				A_0.WriteEndElement();
			}
			if (c.g)
			{
				A_0.WriteStartElement("strike");
				A_0.WriteEndElement();
			}
			if (c.i != UnderlineStyle.None)
			{
				A_0.WriteStartElement("u");
				if (c.i != UnderlineStyle.Single)
				{
					A_0.WriteAttributeString("val", global::o.c(c.i.ToString()));
				}
				A_0.WriteEndElement();
			}
			if (c.h != ScriptPosition.Normal)
			{
				A_0.WriteStartElement("vertAlign");
				A_0.WriteAttributeString("val", global::o.c(c.h.ToString()));
				A_0.WriteEndElement();
			}
			A_0.WriteStartElement("sz");
			A_0.WriteAttributeString("val", ((double)c.c / 20.0).ToString(CultureInfo.InvariantCulture));
			A_0.WriteEndElement();
			this.a(A_0, "color", c.d, Color.Black);
			A_0.WriteStartElement("name");
			A_0.WriteAttributeString("val", c.b);
			A_0.WriteEndElement();
			A_0.WriteEndElement();
		}
		A_0.WriteEndElement();
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x00032CE8 File Offset: 0x00031CE8
	private new void a(XmlTextWriter A_0, string A_1, Color A_2, Color A_3)
	{
		if (A_2.ToArgb() != A_3.ToArgb())
		{
			A_0.WriteStartElement(A_1);
			A_0.WriteAttributeString("rgb", cj.a(A_2));
			A_0.WriteEndElement();
		}
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x00032D18 File Offset: 0x00031D18
	private new void h(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("fills");
		A_0.WriteAttributeString("count", this.h.Count.ToString());
		foreach (object obj in this.h)
		{
			d2 d = (d2)obj;
			A_0.WriteStartElement("fill");
			A_0.WriteStartElement("patternFill");
			A_0.WriteAttributeString("patternType", global::o.a(d.a));
			if (d.a != FillPatternStyle.None)
			{
				this.a(A_0, "fgColor", d.b, Color.Black);
				if (d.a != FillPatternStyle.Solid)
				{
					this.a(A_0, "bgColor", d.c, Color.White);
				}
			}
			A_0.WriteEndElement();
			A_0.WriteEndElement();
		}
		A_0.WriteEndElement();
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x00032E18 File Offset: 0x00031E18
	private new void g(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("borders");
		A_0.WriteAttributeString("count", this.i.Count.ToString());
		foreach (object obj in this.i)
		{
			ff ff = (ff)obj;
			A_0.WriteStartElement("border");
			if ((ff.c & MultipleBorders.DiagonalUp) != MultipleBorders.None)
			{
				A_0.WriteAttributeString("diagonalUp", "1");
			}
			if ((ff.c & MultipleBorders.DiagonalDown) != MultipleBorders.None)
			{
				A_0.WriteAttributeString("diagonalDown", "1");
			}
			for (int i = 0; i < 4; i++)
			{
				int num = (i + 2) % 4;
				IndividualBorder individualBorder = (IndividualBorder)num;
				if ((ff.c & CellBorder.b(individualBorder)) != MultipleBorders.None)
				{
					this.a(A_0, individualBorder.ToString().ToLower(), ff.b[num], ff.a[num]);
				}
			}
			if ((ff.c & MultipleBorders.Diagonal) != MultipleBorders.None)
			{
				this.a(A_0, "diagonal", ff.b[4], ff.a[4]);
			}
			A_0.WriteEndElement();
		}
		A_0.WriteEndElement();
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x00032F74 File Offset: 0x00031F74
	private new void a(XmlTextWriter A_0, string A_1, LineStyle A_2, Color A_3)
	{
		A_0.WriteStartElement(A_1);
		A_0.WriteAttributeString("style", global::o.c(A_2.ToString()));
		this.a(A_0, "color", A_3, Color.Black);
		A_0.WriteEndElement();
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x00032FB1 File Offset: 0x00031FB1
	private new void f(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("cellStyleXfs");
		A_0.WriteAttributeString("count", "1");
		this.e(A_0);
		A_0.WriteEndElement();
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x00032FDC File Offset: 0x00031FDC
	private new void e(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("xf");
		A_0.WriteAttributeString("numFmtId", "0");
		A_0.WriteAttributeString("fontId", "0");
		A_0.WriteAttributeString("fillId", "0");
		A_0.WriteAttributeString("borderId", "0");
		A_0.WriteEndElement();
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x0003303C File Offset: 0x0003203C
	private new void a(XmlTextWriter A_0, d0 A_1)
	{
		fi fi = A_1.a;
		A_0.WriteStartElement("xf");
		A_0.WriteAttributeString("numFmtId", fi.f.ToString());
		A_0.WriteAttributeString("fontId", fi.b.ToString());
		A_0.WriteAttributeString("fillId", fi.g.ToString());
		A_0.WriteAttributeString("borderId", fi.h.ToString());
		if (fi.f > 0)
		{
			A_0.WriteAttributeString("applyNumberFormat", "1");
		}
		if (fi.b > 0)
		{
			A_0.WriteAttributeString("applyFont", "1");
		}
		if (fi.g > 0)
		{
			A_0.WriteAttributeString("applyFill", "1");
		}
		if (fi.h > 0)
		{
			A_0.WriteAttributeString("applyBorder", "1");
		}
		A_0.WriteAttributeString("applyProtection", "1");
		if (A_1.b != HorizontalAlignmentStyle.General || A_1.c != VerticalAlignmentStyle.Bottom || A_1.g != 0 || A_1.h != 0 || A_1.k || A_1.l)
		{
			A_0.WriteAttributeString("applyAlignment", "1");
			A_0.WriteStartElement("alignment");
			if (A_1.b != HorizontalAlignmentStyle.General)
			{
				string value = global::o.c(A_1.b.ToString());
				if (value == "centerAcross")
				{
					value = "centerContinuous";
				}
				A_0.WriteAttributeString("horizontal", value);
			}
			if (A_1.c != VerticalAlignmentStyle.Bottom)
			{
				A_0.WriteAttributeString("vertical", global::o.c(A_1.c.ToString()));
			}
			if (A_1.g != 0)
			{
				A_0.WriteAttributeString("indent", A_1.g.ToString());
			}
			if (A_1.h != 0)
			{
				int num = A_1.h % 256;
				if (num < 0)
				{
					num = 90 - num;
				}
				A_0.WriteAttributeString("textRotation", num.ToString());
			}
			if (A_1.k)
			{
				A_0.WriteAttributeString("wrapText", "1");
			}
			if (A_1.l)
			{
				A_0.WriteAttributeString("shrinkToFit", "1");
			}
			A_0.WriteEndElement();
		}
		A_0.WriteStartElement("protection");
		if (!A_1.i)
		{
			A_0.WriteAttributeString("locked", "0");
		}
		if (A_1.j)
		{
			A_0.WriteAttributeString("hidden", "1");
		}
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x000332A8 File Offset: 0x000322A8
	private new void d(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("cellXfs");
		A_0.WriteAttributeString("count", this.e.Count.ToString());
		foreach (object obj in this.e)
		{
			d0 d = (d0)obj;
			this.a(A_0, d);
			d.a = null;
		}
		A_0.WriteEndElement();
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x00033338 File Offset: 0x00032338
	private new void c(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("cellStyles");
		A_0.WriteAttributeString("count", "1");
		A_0.WriteStartElement("cellStyle");
		A_0.WriteAttributeString("name", "Normal");
		A_0.WriteAttributeString("xfId", "0");
		A_0.WriteAttributeString("builtinId", "0");
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x000333A8 File Offset: 0x000323A8
	private new void b(XmlTextWriter A_0)
	{
		A_0.WriteStartElement("tableStyles");
		A_0.WriteAttributeString("count", "0");
		A_0.WriteAttributeString("defaultTableStyle", "TableStyleMedium9");
		A_0.WriteAttributeString("defaultPivotStyle", "PivotStyleLight16");
		A_0.WriteEndElement();
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x000333F8 File Offset: 0x000323F8
	private new void a(XmlTextWriter A_0)
	{
		cy cy = this.b.ac as cy;
		if (cy != null && cy.c != null)
		{
			A_0.WriteStartElement("colors");
			A_0.WriteStartElement("indexedColors");
			Color[] array = cy.c;
			for (int i = 0; i < array.Length; i++)
			{
				A_0.WriteStartElement("rgbColor");
				A_0.WriteAttributeString("rgb", cj.b(array[i]));
				A_0.WriteEndElement();
			}
			A_0.WriteEndElement();
			A_0.WriteEndElement();
		}
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x00033488 File Offset: 0x00032488
	private new static string a(FillPatternStyle A_0)
	{
		return ((XlsxFillStyle)A_0).ToString();
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x000334A4 File Offset: 0x000324A4
	private new static string c(string A_0)
	{
		char[] array = A_0.ToCharArray();
		array[0] = char.ToLower(array[0]);
		return new string(array);
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x000334CC File Offset: 0x000324CC
	private new void c()
	{
		b1 b = new b1();
		b.a(string.Empty, this.b.ab);
		b.c("http://schemas.openxmlformats.org/package/2006/relationships/metadata/thumbnail");
		XmlDocument xmlDocument;
		using (Stream stream = this.a("/docProps/app.xml", "/docProps/app.xml", "application/vnd.openxmlformats-officedocument.extended-properties+xml", ".OpenXml.Template.docProps.app.xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties", b, out xmlDocument))
		{
			global::o.a(xmlDocument, this.b.DocumentProperties, false);
			xmlDocument.Save(stream);
		}
		using (Stream stream2 = this.a(eu.a(this.b.ab), "/docProps/core.xml", "application/vnd.openxmlformats-package.core-properties+xml", ".OpenXml.Template.docProps.core.xml", "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties", b, out xmlDocument))
		{
			global::o.a(xmlDocument, this.b.DocumentProperties, true);
			xmlDocument.Save(stream2);
		}
		if (this.b.DocumentProperties.Custom.Count > 0)
		{
			using (Stream stream3 = this.a("/docProps/custom.xml", "/docProps/custom.xml", "application/vnd.openxmlformats-officedocument.custom-properties+xml", ".OpenXml.Template.docProps.custom.xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties", b, out xmlDocument))
			{
				global::o.a(xmlDocument, this.b.DocumentProperties);
				xmlDocument.Save(stream3);
				goto IL_140;
			}
		}
		this.c.Remove("/docProps/custom.xml");
		b.c("http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties");
		IL_140:
		b.b(string.Empty, this.a);
		this.c.Remove(b1.a(string.Empty));
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x00033668 File Offset: 0x00032668
	private new Stream a(string A_0, string A_1, string A_2, string A_3, string A_4, b1 A_5, out XmlDocument A_6)
	{
		Stream inStream = null;
		if (this.b.ab.a.ContainsKey(A_0))
		{
			inStream = this.b.ab.a(A_0);
			this.c.Remove(A_0);
			if (!(A_0 != A_1))
			{
				goto IL_B9;
			}
			using (IEnumerator enumerator = A_5.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					d1 d = (d1)obj;
					if (d.c == A_0)
					{
						d.c = A_1.Substring(1);
						break;
					}
				}
				goto IL_B9;
			}
		}
		inStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("GemBox.Spreadsheet" + A_3);
		A_5.a(A_4, A_1.Remove(0, 1), null);
		IL_B9:
		A_6 = new XmlDocument();
		A_6.Load(inStream);
		return this.a.b(A_1, A_2);
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x0003375C File Offset: 0x0003275C
	private new static void a(XmlDocument A_0, DocumentProperties A_1, bool A_2)
	{
		XmlNodeList childNodes = A_0.DocumentElement.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			if (cl.a(childNodes[i].LocalName, childNodes[i].NamespaceURI, A_2) != null)
			{
				A_0.DocumentElement.RemoveChild(childNodes[i]);
				i--;
			}
		}
		foreach (KeyValuePair<BuiltInDocumentProperties, string> keyValuePair in A_1.BuiltIn)
		{
			c2 c = cl.a(keyValuePair.Key);
			if (c.d() == A_2)
			{
				XmlElement xmlElement = A_0.CreateElement(A_0.DocumentElement.GetPrefixOfNamespace(c.c()), c.b(), c.c());
				xmlElement.AppendChild(A_0.CreateTextNode(keyValuePair.Value));
				A_0.DocumentElement.AppendChild(xmlElement);
			}
		}
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x00033860 File Offset: 0x00032860
	private new static void a(XmlDocument A_0, DocumentProperties A_1)
	{
		XmlNodeList childNodes = A_0.DocumentElement.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			if (er.n(childNodes[i].FirstChild.LocalName) != null)
			{
				A_0.DocumentElement.RemoveChild(childNodes[i]);
				i--;
			}
		}
		int num = global::o.a(A_0);
		foreach (KeyValuePair<string, object> keyValuePair in A_1.Custom)
		{
			fl fl = er.a(keyValuePair.Value.GetType());
			if (fl != null)
			{
				XmlElement xmlElement = A_0.CreateElement(A_0.DocumentElement.GetPrefixOfNamespace("http://schemas.openxmlformats.org/officeDocument/2006/custom-properties"), "property", "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties");
				XmlAttribute xmlAttribute = A_0.CreateAttribute("fmtid");
				XmlAttribute xmlAttribute2 = A_0.CreateAttribute("pid");
				XmlAttribute xmlAttribute3 = A_0.CreateAttribute("name");
				xmlAttribute.Value = "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}";
				xmlAttribute2.Value = num.ToString();
				num++;
				xmlAttribute3.Value = keyValuePair.Key;
				xmlElement.Attributes.Append(xmlAttribute);
				xmlElement.Attributes.Append(xmlAttribute2);
				xmlElement.Attributes.Append(xmlAttribute3);
				XmlElement xmlElement2 = A_0.CreateElement(A_0.DocumentElement.GetPrefixOfNamespace("http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes"), fl.d()(keyValuePair.Value), "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
				xmlElement2.AppendChild(A_0.CreateTextNode(fl.e()(keyValuePair.Value)));
				xmlElement.AppendChild(xmlElement2);
				A_0.DocumentElement.AppendChild(xmlElement);
			}
		}
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x00033A38 File Offset: 0x00032A38
	private new static int a(XmlDocument A_0)
	{
		if (A_0 == null || A_0.DocumentElement.LastChild == null)
		{
			return 2;
		}
		return int.Parse(A_0.DocumentElement.LastChild.Attributes["pid"].Value, CultureInfo.InvariantCulture) + 1;
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x00033A78 File Offset: 0x00032A78
	private new void b()
	{
		foreach (object obj in this.c)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			string a_ = (string)dictionaryEntry.Key;
			string a_2 = (string)dictionaryEntry.Value;
			if (!(a_ == "/[Content_Types].xml"))
			{
				using (Stream stream = this.b.ab.a(a_))
				{
					using (Stream stream2 = this.a.b(a_, a_2))
					{
						cj.b(stream, stream2);
					}
				}
			}
		}
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x00033B54 File Offset: 0x00032B54
	internal new static string b(string A_0)
	{
		if (cj.a(A_0) || cj.b(A_0))
		{
			return global::o.a(A_0);
		}
		return A_0;
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x00033B70 File Offset: 0x00032B70
	private new static string a(string A_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = A_0.Length - 6;
		int i;
		for (i = 0; i < num; i++)
		{
			if (cj.a(A_0, i))
			{
				stringBuilder.Append("_x005F_");
				stringBuilder.Append(A_0.Substring(i + 1, 5));
				i += 5;
			}
			else
			{
				global::o.a(A_0[i], stringBuilder);
			}
		}
		while (i < A_0.Length)
		{
			global::o.a(A_0[i], stringBuilder);
			i++;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x00033BF4 File Offset: 0x00032BF4
	private new static void a(char A_0, StringBuilder A_1)
	{
		if (!cj.a(A_0))
		{
			A_1.Append("_x");
			int num = (int)A_0;
			A_1.Append(num.ToString("X4"));
			A_1.Append("_");
			return;
		}
		A_1.Append(A_0);
	}

	// Token: 0x0400043D RID: 1085
	private new const long a = 1000000000000000L;

	// Token: 0x0400043E RID: 1086
	private new const long b = -1000000000000000L;

	// Token: 0x0400043F RID: 1087
	private new Hashtable c;

	// Token: 0x04000440 RID: 1088
	private new cr d = new cr();

	// Token: 0x04000441 RID: 1089
	private new ArrayList e = new ArrayList();

	// Token: 0x04000442 RID: 1090
	private new cr f = new cr();

	// Token: 0x04000443 RID: 1091
	private new dw g = new dw(false);

	// Token: 0x04000444 RID: 1092
	private new cr h = new cr();

	// Token: 0x04000445 RID: 1093
	private new cr i = new cr();

	// Token: 0x04000446 RID: 1094
	private new ArrayList j = new ArrayList();

	// Token: 0x04000447 RID: 1095
	private new Random k = new Random();

	// Token: 0x04000448 RID: 1096
	private new string l;

	// Token: 0x04000449 RID: 1097
	private new Stream m;

	// Token: 0x0400044A RID: 1098
	private new Dictionary<Stream, string> n;

	// Token: 0x0400044B RID: 1099
	[CompilerGenerated]
	private new XlsxSaveOptions o;
}
