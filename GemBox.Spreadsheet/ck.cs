using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x02000034 RID: 52
internal class ck : ds
{
	// Token: 0x060001F7 RID: 503 RVA: 0x0000F0F1 File Offset: 0x0000E0F1
	public ck(b0 A_0, ExcelFile A_1, bool A_2, bool A_3) : base(A_0, A_1)
	{
		this.b = A_2;
		this.c = A_3;
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000F12C File Offset: 0x0000E12C
	public override void a()
	{
		if (this.b)
		{
			aw aw = new aw();
			this.b.ac = aw;
			this.a(aw);
		}
		this.e();
		this.d();
		this.c();
		this.b();
		this.e.a(this.b.Worksheets);
		this.b.CellStyleCache.a();
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000F198 File Offset: 0x0000E198
	private new void e()
	{
		Stream a_ = this.a.a("/styles.xml");
		using (eb eb = new eb(a_))
		{
			while (eb.c("office:document-styles"))
			{
				string name;
				if ((name = eb.Name) != null)
				{
					if (!(name == "office:font-face-decls"))
					{
						if (!(name == "office:styles"))
						{
							if (!(name == "office:automatic-styles"))
							{
								if (name == "office:master-styles")
								{
									this.n(eb);
								}
							}
							else
							{
								this.o(eb);
							}
						}
						else
						{
							this.q(eb);
						}
					}
					else
					{
						this.j(eb);
					}
				}
			}
		}
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000F24C File Offset: 0x0000E24C
	private void q(eb A_0)
	{
		while (A_0.c("office:styles"))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (!(name == "style:default-style"))
				{
					if (name == "style:style")
					{
						this.k(A_0);
					}
				}
				else
				{
					this.p(A_0);
				}
			}
		}
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000F2A0 File Offset: 0x0000E2A0
	private void p(eb A_0)
	{
		string attribute = A_0.GetAttribute("style:family");
		if (attribute != null && attribute == "table-cell")
		{
			while (A_0.c("style:default-style"))
			{
				if (A_0.Name == "style:text-properties")
				{
					CellStyle cellStyle = new CellStyle(this.b);
					this.d(A_0, cellStyle);
					ExcelFont font = cellStyle.Font;
					this.b.DefaultFontName = font.Name;
					this.b.DefaultFontSize = font.Size;
				}
			}
		}
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000F328 File Offset: 0x0000E328
	private void o(eb A_0)
	{
		while (A_0.c("office:automatic-styles"))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (!(name == "style:style"))
				{
					if (name == "style:page-layout")
					{
						this.l(A_0);
					}
				}
				else
				{
					this.k(A_0);
				}
			}
		}
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000F37A File Offset: 0x0000E37A
	private void n(eb A_0)
	{
		while (A_0.c("office:master-styles"))
		{
			if (A_0.Name == "style:master-page")
			{
				this.m(A_0);
			}
		}
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000F3A4 File Offset: 0x0000E3A4
	private void m(eb A_0)
	{
		string text = cj.f(A_0, "style:name");
		ck.a a = new ck.a(text, this.d);
		a.a = A_0.GetAttribute("style:page-layout-name");
		SheetHeaderFooter sheetHeaderFooter = new SheetHeaderFooter();
		while (A_0.c("style:master-page"))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (!(name == "style:header"))
				{
					if (!(name == "style:header-left"))
					{
						if (!(name == "style:footer"))
						{
							if (name == "style:footer-left")
							{
								string attribute = A_0.GetAttribute("style:display");
								if (attribute != "false")
								{
									if (!sheetHeaderFooter.DifferentOddEven)
									{
										sheetHeaderFooter.DifferentOddEven = true;
										sheetHeaderFooter.EvenHeader = sheetHeaderFooter.Footer;
									}
									sheetHeaderFooter.EvenFooter = ck.b(A_0, "style:footer-left");
								}
							}
						}
						else
						{
							string attribute2 = A_0.GetAttribute("style:display");
							if (attribute2 == "false")
							{
								if (a.a() != null)
								{
									ExcelPrintOptions excelPrintOptions = a.a();
									excelPrintOptions.BottomMargin = excelPrintOptions.FooterMargin;
								}
							}
							else
							{
								sheetHeaderFooter.Footer = ck.b(A_0, "style:footer");
							}
							if (sheetHeaderFooter.DifferentOddEven)
							{
								sheetHeaderFooter.EvenFooter = sheetHeaderFooter.Footer;
							}
						}
					}
					else
					{
						string attribute3 = A_0.GetAttribute("style:display");
						if (attribute3 != "false")
						{
							sheetHeaderFooter.DifferentOddEven = true;
							sheetHeaderFooter.EvenHeader = ck.b(A_0, "style:header-left");
						}
					}
				}
				else
				{
					string attribute4 = A_0.GetAttribute("style:display");
					if (attribute4 == "false")
					{
						if (a.a() != null)
						{
							ExcelPrintOptions excelPrintOptions2 = a.a();
							excelPrintOptions2.TopMargin = excelPrintOptions2.HeaderMargin;
						}
					}
					else
					{
						sheetHeaderFooter.Header = ck.b(A_0, "style:header");
					}
				}
			}
		}
		a.b = sheetHeaderFooter;
		this.d.c.Add(text, a);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000F59C File Offset: 0x0000E59C
	private new static string b(eb A_0, string A_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		while (A_0.c(A_1))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (name == "style:region-left")
				{
					stringBuilder.Append("&L");
					stringBuilder.Append(ck.a(A_0, "style:region-left", "\r\n"));
					continue;
				}
				if (name == "style:region-center")
				{
					stringBuilder.Append("&C");
					stringBuilder.Append(ck.a(A_0, "style:region-center", "\r\n"));
					continue;
				}
				if (name == "style:region-right")
				{
					stringBuilder.Append("&R");
					stringBuilder.Append(ck.a(A_0, "style:region-right", "\r\n"));
					continue;
				}
			}
			if (A_0.Name == "text:p")
			{
				if (flag)
				{
					stringBuilder.AppendLine();
				}
				else
				{
					flag = true;
				}
			}
			stringBuilder.Append(ck.a(A_0, A_0.Name, string.Empty));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000F6A8 File Offset: 0x0000E6A8
	private new static string a(eb A_0, string A_1, string A_2)
	{
		if (A_0.a(A_1))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		while (A_0.Read() && !A_0.a(A_1))
		{
			if (A_0.NodeType == XmlNodeType.Element && A_0.Name == "text:p")
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(A_2);
				}
			}
			if (A_0.HasValue)
			{
				stringBuilder.Append(A_0.Value);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000F724 File Offset: 0x0000E724
	private new void l(eb A_0)
	{
		string key = A_0.b("style:name");
		ExcelPrintOptions excelPrintOptions = new ExcelPrintOptions();
		bool flag = true;
		double a_ = 0.0;
		double a_2 = 0.0;
		double a_3 = 0.0;
		double a_4 = 0.0;
		while (A_0.c("style:page-layout"))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (!(name == "style:page-layout-properties"))
				{
					if (!(name == "style:header-style"))
					{
						if (!(name == "style:footer-style"))
						{
							if (name == "style:header-footer-properties")
							{
								double num = ck.a(A_0, "fo:min-height", 0.0, 0);
								if (flag)
								{
									a_3 = num;
								}
								else
								{
									a_4 = num;
								}
							}
						}
						else
						{
							flag = false;
						}
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					ck.a(A_0, excelPrintOptions, out a_, out a_2);
				}
			}
		}
		ck.a(a_, a_2, a_3, a_4, excelPrintOptions);
		this.d.d.Add(key, excelPrintOptions);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000F820 File Offset: 0x0000E820
	private new static void a(eb A_0, ExcelPrintOptions A_1, out double A_2, out double A_3)
	{
		string attribute = A_0.GetAttribute("style:print-orientation");
		if (attribute != null)
		{
			A_1.Portrait = (attribute != "landscape");
		}
		string attribute2 = A_0.GetAttribute("fo:page-width");
		string attribute3 = A_0.GetAttribute("fo:page-height");
		if (attribute2 != null && attribute3 != null)
		{
			A_1.PaperSize = ck.a(new e2(attribute2), new e2(attribute3));
		}
		A_2 = ck.a(A_0, "fo:margin-top", 0.0, 0);
		A_3 = ck.a(A_0, "fo:margin-bottom", 0.0, 0);
		A_1.LeftMargin = ck.a(A_0, "fo:margin-left", A_1.LeftMargin, 0);
		A_1.RightMargin = ck.a(A_0, "fo:margin-right", A_1.RightMargin, 0);
		string attribute4 = A_0.GetAttribute("style:first-page-number");
		if (attribute4 != null && attribute4 != "continue")
		{
			A_1.UseStartPageNumber = true;
			A_1.StartPageNumber = Convert.ToInt32(attribute4, CultureInfo.InvariantCulture);
		}
		string attribute5 = A_0.GetAttribute("style:print-page-order");
		if (attribute5 != null)
		{
			A_1.PrintPagesInRows = (attribute5 == "ltr");
		}
		string attribute6 = A_0.GetAttribute("style:print");
		if (attribute6 != null)
		{
			if (attribute6.Contains("annotations"))
			{
				A_1.PrintCellNotes = (A_1.PrintNotesSheetEnd = true);
			}
			if (attribute6.Contains("grid"))
			{
				A_1.PrintGridlines = true;
			}
			if (attribute6.Contains("headers"))
			{
				A_1.PrintHeadings = true;
			}
		}
		string attribute7 = A_0.GetAttribute("style:scale-to-X");
		string attribute8 = A_0.GetAttribute("style:scale-to-Y");
		if (attribute7 != null && attribute8 != null)
		{
			A_1.FitWorksheetHeightToPages = Convert.ToInt32(attribute8, CultureInfo.InvariantCulture);
			A_1.FitWorksheetWidthToPages = Convert.ToInt32(attribute7, CultureInfo.InvariantCulture);
		}
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000F9D8 File Offset: 0x0000E9D8
	private new static double a(eb A_0, string A_1, double A_2, int A_3)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute != null)
		{
			return new e2(attribute).a(A_3);
		}
		return A_2;
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000F9FE File Offset: 0x0000E9FE
	private new static void a(double A_0, double A_1, double A_2, double A_3, ExcelPrintOptions A_4)
	{
		A_4.HeaderMargin = A_0;
		A_4.TopMargin = A_0 + A_2;
		A_4.FooterMargin = A_1;
		A_4.BottomMargin = A_1 + A_3;
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0000FA24 File Offset: 0x0000EA24
	private new void k(eb A_0)
	{
		string str = A_0.b("style:name");
		string text = A_0.b("style:family");
		ds.d d = ds.a(text);
		if (d == ds.d.a)
		{
			return;
		}
		ds.f f = new ds.f(d);
		string attribute = A_0.GetAttribute("style:master-page-name");
		if (attribute != null)
		{
			if (f.d == null)
			{
				f.d = new ds.e();
			}
			f.d.a = attribute;
		}
		while (A_0.c("style:style"))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (!(name == "style:text-properties"))
				{
					if (!(name == "style:table-cell-properties"))
					{
						if (!(name == "style:paragraph-properties"))
						{
							if (!(name == "style:table-column-properties"))
							{
								if (!(name == "style:table-row-properties"))
								{
									if (name == "style:table-properties")
									{
										ck.a(A_0, f);
									}
								}
								else
								{
									f.c = ck.a(A_0, true);
								}
							}
							else
							{
								f.c = ck.a(A_0, false);
							}
						}
						else
						{
							if (f.b == null)
							{
								f.b = new CellStyle(this.b);
							}
							ck.b(A_0, f.b);
						}
					}
					else
					{
						if (f.b == null)
						{
							f.b = new CellStyle(this.b);
						}
						this.c(A_0, f.b);
					}
				}
				else
				{
					if (f.b == null)
					{
						f.b = new CellStyle(this.b);
					}
					this.d(A_0, f.b);
				}
			}
		}
		this.d.a.Add(text + ":" + str, f);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000FBD4 File Offset: 0x0000EBD4
	private new void d(eb A_0, CellStyle A_1)
	{
		ExcelFont font = A_1.Font;
		string attribute = A_0.GetAttribute("fo:color");
		if (attribute != null)
		{
			font.Color = ck.a(attribute);
		}
		string attribute2 = A_0.GetAttribute("fo:font-weight");
		if (attribute2 != null)
		{
			if (attribute2 == "normal")
			{
				font.Weight = 400;
			}
			else if (attribute2 == "bold")
			{
				font.Weight = 700;
			}
			else
			{
				font.Weight = Convert.ToInt32(attribute2, CultureInfo.InvariantCulture);
			}
		}
		string attribute3 = A_0.GetAttribute("fo:font-style");
		if (attribute3 != null)
		{
			font.Italic = (attribute3 == "italic" || attribute3 == "oblique");
		}
		string attribute4 = A_0.GetAttribute("style:text-underline-style");
		if (attribute4 != null)
		{
			if (attribute4 == "none")
			{
				font.UnderlineStyle = UnderlineStyle.None;
			}
			else
			{
				string attribute5 = A_0.GetAttribute("style:text-underline-width");
				string attribute6 = A_0.GetAttribute("style:text-underline-type");
				font.UnderlineStyle = ((attribute5 == "bold" || attribute6 == "double") ? UnderlineStyle.Double : UnderlineStyle.Single);
			}
		}
		string attribute7 = A_0.GetAttribute("style:text-line-through-style");
		if (attribute7 != null)
		{
			font.Strikeout = (attribute7 != "none");
		}
		string attribute8 = A_0.GetAttribute("fo:font-size");
		if (attribute8 != null)
		{
			font.Size = (int)new e2(attribute8).a(6);
		}
		string attribute9 = A_0.GetAttribute("style:font-name");
		if (attribute9 != null)
		{
			font.Name = this.d.b[attribute9];
		}
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000FD64 File Offset: 0x0000ED64
	private new CellStyle c(eb A_0, CellStyle A_1)
	{
		string attribute = A_0.GetAttribute("style:vertical-align");
		string text;
		if (attribute != null && (text = attribute) != null)
		{
			if (!(text == "top"))
			{
				if (!(text == "middle"))
				{
					if (text == "bottom")
					{
						A_1.VerticalAlignment = VerticalAlignmentStyle.Bottom;
					}
				}
				else
				{
					A_1.VerticalAlignment = VerticalAlignmentStyle.Center;
				}
			}
			else
			{
				A_1.VerticalAlignment = VerticalAlignmentStyle.Top;
			}
		}
		string attribute2 = A_0.GetAttribute("style:direction");
		if (attribute2 != null)
		{
			A_1.IsTextVertical = (attribute2 == "ttb");
		}
		string attribute3 = A_0.GetAttribute("fo:background-color");
		if (attribute3 != null && attribute3 != "transparent")
		{
			A_1.FillPattern.SetSolid(ck.a(attribute3));
		}
		ck.a(A_0, A_1);
		string attribute4 = A_0.GetAttribute("fo:wrap-option");
		if (attribute4 != null)
		{
			A_1.WrapText = (attribute4 == "wrap");
		}
		string attribute5 = A_0.GetAttribute("style:rotation-angle");
		if (attribute5 != null)
		{
			int num = Convert.ToInt32(attribute5, CultureInfo.InvariantCulture);
			int rotation;
			if (num >= 270)
			{
				rotation = num - 360;
			}
			else if (num > 180)
			{
				rotation = -90;
			}
			else if (num > 90)
			{
				rotation = 90;
			}
			else
			{
				rotation = num;
			}
			A_1.Rotation = rotation;
		}
		string attribute6 = A_0.GetAttribute("style:cell-protect");
		if (attribute6 != null)
		{
			if (attribute6 == "none")
			{
				A_1.FormulaHidden = (A_1.Locked = false);
			}
			if (attribute6 == "hidden-and-protected")
			{
				A_1.FormulaHidden = (A_1.Locked = true);
			}
			else
			{
				A_1.FormulaHidden = (A_1.Locked = false);
				if (attribute6.Contains("protected"))
				{
					A_1.Locked = true;
				}
				if (attribute6.Contains("formula-hidden"))
				{
					A_1.FormulaHidden = true;
				}
			}
		}
		string attribute7 = A_0.GetAttribute("style:shrink-to-fit");
		if (attribute7 != null)
		{
			A_1.ShrinkToFit = Convert.ToBoolean(attribute7, CultureInfo.InvariantCulture);
		}
		return A_1;
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000FF50 File Offset: 0x0000EF50
	private new static CellStyle b(eb A_0, CellStyle A_1)
	{
		string attribute = A_0.GetAttribute("fo:text-align");
		string text;
		if (attribute != null && (text = attribute) != null)
		{
			if (!(text == "start") && !(text == "left"))
			{
				if (!(text == "center"))
				{
					if (!(text == "end") && !(text == "right"))
					{
						if (text == "justify")
						{
							A_1.HorizontalAlignment = HorizontalAlignmentStyle.Justify;
						}
					}
					else
					{
						A_1.HorizontalAlignment = HorizontalAlignmentStyle.Right;
					}
				}
				else
				{
					A_1.HorizontalAlignment = HorizontalAlignmentStyle.Center;
				}
			}
			else
			{
				A_1.HorizontalAlignment = HorizontalAlignmentStyle.Left;
			}
		}
		string attribute2 = A_0.GetAttribute("fo:margin-left");
		if (attribute2 != null)
		{
			A_1.Indent = (int)new e2(attribute2).a(7);
		}
		return A_1;
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00010008 File Offset: 0x0000F008
	private new static void a(eb A_0, ds.f A_1)
	{
		string attribute = A_0.GetAttribute("table:display");
		if (attribute != null)
		{
			if (A_1.d == null)
			{
				A_1.d = new ds.e();
			}
			A_1.d.b = Convert.ToBoolean(attribute, CultureInfo.InvariantCulture);
		}
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00010050 File Offset: 0x0000F050
	private new static ds.c a(eb A_0, bool A_1)
	{
		ds.c c = new ds.c();
		string name = A_1 ? "style:row-height" : "style:column-width";
		string attribute = A_0.GetAttribute(name);
		if (attribute != null)
		{
			c.a = new e2(attribute);
		}
		string attribute2 = A_0.GetAttribute("fo:break-before");
		if (attribute2 == "page")
		{
			c.b = true;
		}
		return c;
	}

	// Token: 0x0600020B RID: 523 RVA: 0x000100AC File Offset: 0x0000F0AC
	private new static void a(eb A_0, CellStyle A_1)
	{
		string attribute = A_0.GetAttribute("fo:border");
		if (attribute != null && attribute != "none")
		{
			A_1.Borders.SetBorders(MultipleBorders.Outside, ck.c(attribute), ck.d(attribute));
		}
		else
		{
			ck.a(A_1, IndividualBorder.Top, A_0.GetAttribute("fo:border-top"));
			ck.a(A_1, IndividualBorder.Bottom, A_0.GetAttribute("fo:border-bottom"));
			ck.a(A_1, IndividualBorder.Left, A_0.GetAttribute("fo:border-left"));
			ck.a(A_1, IndividualBorder.Right, A_0.GetAttribute("fo:border-right"));
		}
		ck.a(A_1, IndividualBorder.DiagonalUp, A_0.GetAttribute("style:diagonal-bl-tr"));
		ck.a(A_1, IndividualBorder.DiagonalDown, A_0.GetAttribute("style:diagonal-tl-br"));
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0001015C File Offset: 0x0000F15C
	private new static void a(CellStyle A_0, IndividualBorder A_1, string A_2)
	{
		if (A_2 != null && A_2 != "none")
		{
			CellBorder cellBorder = A_0.Borders[A_1];
			cellBorder.LineStyle = ck.d(A_2);
			cellBorder.LineColor = ck.c(A_2);
		}
	}

	// Token: 0x0600020D RID: 525 RVA: 0x000101A0 File Offset: 0x0000F1A0
	private new static LineStyle d(string A_0)
	{
		if (A_0.Split(new char[]
		{
			' '
		})[1] == "double")
		{
			return LineStyle.DoubleLine;
		}
		return LineStyle.Thin;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x000101D4 File Offset: 0x0000F1D4
	private new static Color c(string A_0)
	{
		return ck.a(A_0.Split(new char[]
		{
			' '
		})[2]);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x000101FC File Offset: 0x0000F1FC
	private new void j(eb A_0)
	{
		while (A_0.c("office:font-face-decls"))
		{
			if (A_0.Name == "style:font-face")
			{
				string attribute = A_0.GetAttribute("style:name");
				string text = A_0.GetAttribute("svg:font-family");
				if (text != null && text.Length > 1 && (text[0] == '\'' || text[0] == '"') && (text[text.Length - 1] == '\'' || text[text.Length - 1] == '"'))
				{
					text = text.Substring(1, text.Length - 2);
				}
				if (attribute != null && text != null)
				{
					this.d.b.Add(attribute, text);
				}
			}
		}
	}

	// Token: 0x06000210 RID: 528 RVA: 0x000102BC File Offset: 0x0000F2BC
	private new ds.f a(eb A_0, ds.d A_1)
	{
		string attribute = A_0.GetAttribute("table:style-name");
		if (attribute != null)
		{
			return this.a(A_1, attribute);
		}
		return null;
	}

	// Token: 0x06000211 RID: 529 RVA: 0x000102E4 File Offset: 0x0000F2E4
	private new ds.f i(eb A_0)
	{
		string attribute = A_0.GetAttribute("table:default-cell-style-name");
		return this.a(ds.d.e, attribute);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00010305 File Offset: 0x0000F305
	private new ds.f a(ds.d A_0, string A_1)
	{
		if (A_1 != null)
		{
			return this.d.a[ds.a(A_0) + ":" + A_1];
		}
		return null;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00010330 File Offset: 0x0000F330
	private new void d()
	{
		Stream a_ = this.a.a("/content.xml");
		using (eb eb = new eb(a_))
		{
			while (eb.c("office:document-content"))
			{
				string name;
				if ((name = eb.Name) != null)
				{
					if (!(name == "office:automatic-styles"))
					{
						if (name == "office:body")
						{
							this.h(eb);
						}
					}
					else
					{
						this.o(eb);
					}
				}
			}
		}
	}

	// Token: 0x06000214 RID: 532 RVA: 0x000103B8 File Offset: 0x0000F3B8
	private new void h(eb A_0)
	{
		while (A_0.c("office:body"))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (!(name == "office:spreadsheet"))
				{
					if (!(name == "table:table"))
					{
						if (name == "table:named-expressions")
						{
							this.e(A_0);
						}
					}
					else
					{
						this.f(A_0);
					}
				}
				else
				{
					this.g(A_0);
				}
			}
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00010420 File Offset: 0x0000F420
	private new void g(eb A_0)
	{
		string attribute = A_0.GetAttribute("table:structure-protected");
		if (attribute != null)
		{
			this.b.Protected = Convert.ToBoolean(attribute, CultureInfo.InvariantCulture);
		}
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00010454 File Offset: 0x0000F454
	private new void f(eb A_0)
	{
		string worksheetName = A_0.b("table:name");
		ExcelWorksheet excelWorksheet = this.b.Worksheets.Add(worksheetName);
		if (this.b.Worksheets.Count > 5)
		{
			return;
		}
		string attribute = A_0.GetAttribute("table:style-name");
		if (attribute != null)
		{
			ds.f f = this.d.a["table:" + attribute];
			if (f.d != null)
			{
				excelWorksheet.Visibility = (f.d.b ? SheetVisibility.Visible : SheetVisibility.Hidden);
				if (f.d.a != null)
				{
					ck.a a = this.d.c[f.d.a];
					excelWorksheet.x = a.a();
					excelWorksheet.HeadersFooters = a.b;
				}
			}
		}
		string attribute2 = A_0.GetAttribute("table:protected");
		if (attribute2 != null)
		{
			excelWorksheet.Protected = Convert.ToBoolean(attribute2, CultureInfo.InvariantCulture);
		}
		string attribute3 = A_0.GetAttribute("table:print-ranges");
		if (attribute3 != null)
		{
			ds.b b = new ds.b(attribute3);
			excelWorksheet.NamedRanges.Add("_xlnm.Print_Area", excelWorksheet.Cells.GetSubrange(b.c(), b.a()), false);
		}
		if (A_0.IsEmptyElement)
		{
			return;
		}
		List<ck.d> list = new List<ck.d>();
		int num = 0;
		int num2 = 0;
		int num3 = 1;
		int num4 = -1;
		int columnIndex = -1;
		int num5 = -1;
		int num6 = -1;
		int num7 = 0;
		while (A_0.Read() && A_0.Name != "table:table")
		{
			string name2;
			if (A_0.NodeType == XmlNodeType.Element)
			{
				string name;
				switch (name = A_0.Name)
				{
				case "table:shapes":
					this.a(A_0, excelWorksheet, list);
					break;
				case "table:table-column":
					num2 += this.a(A_0, false, excelWorksheet.Columns, excelWorksheet.VerticalPageBreaks, num2, num7);
					break;
				case "table:table-row":
					num3 = this.a(A_0, true, excelWorksheet.Rows, excelWorksheet.HorizontalPageBreaks, num, num7);
					num += num3;
					num2 = 0;
					break;
				case "table:table-cell":
					if (num > this.b.y - this.b.z)
					{
						num2 += cj.a(A_0, "table:number-columns-repeated", 1);
					}
					else
					{
						num2 += this.a(A_0, excelWorksheet, num - num3, num - 1, num2, list);
					}
					break;
				case "table:covered-table-cell":
					num2 += cj.a(A_0, "table:number-columns-repeated", 1);
					break;
				case "table:table-column-group":
					if (num2 > 1)
					{
						excelWorksheet.Columns[num2 - 1].Collapsed = true;
					}
					num7++;
					break;
				case "table:table-row-group":
					if (num > 1)
					{
						excelWorksheet.Rows[num - 1].Collapsed = true;
					}
					num7++;
					break;
				case "table:table-header-columns":
					num4 = num2;
					break;
				case "table:table-header-rows":
					num5 = num;
					break;
				}
			}
			else if (A_0.NodeType == XmlNodeType.EndElement && (name2 = A_0.Name) != null)
			{
				if (!(name2 == "table:table-column-group") && !(name2 == "table:table-row-group"))
				{
					if (!(name2 == "table:table-header-columns"))
					{
						if (name2 == "table:table-header-rows")
						{
							num6 = num - 1;
						}
					}
					else
					{
						columnIndex = num2 - 1;
					}
				}
				else
				{
					num7--;
				}
			}
		}
		string text = "";
		string text2 = ds.a.a(excelWorksheet.Name);
		if (num4 != -1)
		{
			text = string.Concat(new string[]
			{
				text2,
				"!$",
				ExcelColumnCollection.ColumnIndexToName(num4),
				":$",
				ExcelColumnCollection.ColumnIndexToName(columnIndex)
			});
		}
		if (num5 != -1)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ",";
			}
			string text3 = text;
			text = string.Concat(new string[]
			{
				text3,
				text2,
				"!$",
				(num5 + 1).ToString(CultureInfo.InvariantCulture),
				":$",
				(num6 + 1).ToString(CultureInfo.InvariantCulture)
			});
		}
		if (!string.IsNullOrEmpty(text))
		{
			this.b.DefinedNames.AddDefinedName("_xlnm.Print_Titles", text, this.b.Worksheets.Count - 1);
		}
		foreach (ck.d d in list)
		{
			if (d.d == null)
			{
				excelWorksheet.Pictures.Add(d.a, d.b, d.c);
			}
			else
			{
				AnchorCell a_ = d.d;
				Rectangle rectangle = d.b;
				int width = rectangle.Width;
				Rectangle rectangle2 = d.b;
				AnchorCell bottomRightCell = ck.a(a_, width, rectangle2.Height);
				excelWorksheet.Pictures.Add(d.a, PositioningMode.Move, d.d, bottomRightCell, d.c);
			}
		}
		for (int i = 0; i < excelWorksheet.Rows.Count; i++)
		{
			excelWorksheet.Rows[i].Style = new CellStyle(this.b);
		}
		for (int j = 0; j < excelWorksheet.Columns.Count; j++)
		{
			excelWorksheet.Columns[j].Style = new CellStyle(this.b);
		}
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00010A60 File Offset: 0x0000FA60
	private new static AnchorCell a(AnchorCell A_0, int A_1, int A_2)
	{
		ExcelWorksheet excelWorksheet = A_0.Column.Parent.Parent;
		ExcelColumnCollection columns = excelWorksheet.Columns;
		ExcelRowCollection rows = excelWorksheet.Rows;
		int index;
		int num;
		ck.a(A_1 + (int)new e2((double)A_0.ColumnOffset, 9).a(3), columns, A_0.Column.Index, 260.044922, 16384, out index, out num);
		int index2;
		int num2;
		ck.a(A_2 + (int)new e2((double)A_0.RowOffset, 9).a(3), rows, A_0.Row.Index, 630.5, 1048576, out index2, out num2);
		return new AnchorCell(columns[index], rows[index2], (long)num, (long)num2);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00010B1C File Offset: 0x0000FB1C
	private new static void a(int A_0, ExcelRowColumnCollectionBase A_1, int A_2, double A_3, int A_4, out int A_5, out int A_6)
	{
		int num = 0;
		e2 e = new e2((double)A_0, 3);
		int num2 = (int)(e.a((A_1 is ExcelRowCollection) ? 6 : 8) * A_3);
		for (A_5 = A_2; A_5 < A_4; A_5++)
		{
			int num3 = A_1.GetItem(A_5).Extent * (int)A_3;
			if (num + num3 >= num2)
			{
				break;
			}
			num += num3;
		}
		A_6 = num2 - num;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00010B80 File Offset: 0x0000FB80
	private new void a(eb A_0, ExcelWorksheet A_1, List<ck.d> A_2)
	{
		while (A_0.c("table:shapes"))
		{
			if (A_0.Name == "draw:frame")
			{
				this.a(A_0, A_1, -1, -1, A_2);
			}
		}
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00010BB0 File Offset: 0x0000FBB0
	private new int a(eb A_0, bool A_1, ExcelRowColumnCollectionBase A_2, PageBreakCollection A_3, int A_4, int A_5)
	{
		string name = A_1 ? "table:number-rows-repeated" : "table:number-columns-repeated";
		string attribute = A_0.GetAttribute(name);
		int num = (attribute == null) ? 1 : Convert.ToInt32(attribute, CultureInfo.InvariantCulture);
		if (num > 100)
		{
			num = 2;
		}
		if (A_4 >= this.g)
		{
			this.g = A_4 + 1;
		}
		if (A_4 >= this.b.y - this.b.z)
		{
			return num;
		}
		ds.f f = this.i(A_0);
		string attribute2 = A_0.GetAttribute("table:visibility");
		ds.d a_ = A_1 ? ds.d.d : ds.d.c;
		ds.f f2 = this.a(A_0, a_);
		ds.c c = (f2 == null) ? null : f2.c;
		int num2 = ck.a(A_1, A_4, num);
		for (int i = A_4; i < A_4 + num2; i++)
		{
			ExcelColumnRowBase item = A_2.GetItem(i);
			if (f != null && f.b != null)
			{
				item.Style = f.b;
			}
			string text;
			if (attribute2 != null && (text = attribute2) != null)
			{
				if (!(text == "collapse"))
				{
					if (text == "filter")
					{
						item.Collapsed = true;
					}
				}
				else
				{
					item.Hidden = true;
				}
			}
			if (c != null)
			{
				if (c.a != null)
				{
					if (A_1)
					{
						((ExcelRow)item).Height = (int)c.a.a(6);
					}
					else
					{
						((ExcelColumn)item).Width = (int)c.a.a(8);
					}
				}
				if (c.b)
				{
					if (A_1)
					{
						((HorizontalPageBreakCollection)A_3).Add(A_4);
					}
					else
					{
						((VerticalPageBreakCollection)A_3).Add(A_4);
					}
				}
			}
			item.OutlineLevel = A_5;
		}
		return num;
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00010D58 File Offset: 0x0000FD58
	private new int a(eb A_0, ExcelWorksheet A_1, int A_2, int A_3, int A_4, List<ck.d> A_5)
	{
		ds.f f = this.a(A_0, ds.d.e);
		int num = cj.a(A_0, "table:number-columns-repeated", 1);
		int num2 = ck.a(false, A_4, num);
		int num3 = cj.a(A_0, "table:number-columns-spanned", 1);
		int num4 = cj.a(A_0, "table:number-rows-spanned", 1);
		if (num3 > 1 || num4 > 1)
		{
			if (A_2 - A_3 > 0 || num > 1)
			{
				throw new SpreadsheetException("An unknown scenario has happened. Unable to parse file.");
			}
			A_1.Cells.GetSubrangeRelative(A_2, A_4, num3, num4).Merged = true;
		}
		ExcelCell excelCell = null;
		for (int i = A_2; i <= A_3; i++)
		{
			for (int j = A_4; j < A_4 + num2; j++)
			{
				ExcelCell excelCell2 = A_1.Cells[i, j];
				if (f != null)
				{
					if (f.b != null)
					{
						excelCell2.Style = f.b;
					}
				}
				else if (!A_1.Rows[i].IsStyleDefault)
				{
					excelCell2.Style = A_1.Rows[i].Style;
				}
				else if (!A_1.Columns[j].IsStyleDefault)
				{
					excelCell2.Style = A_1.Columns[j].Style;
				}
				if (excelCell == null)
				{
					excelCell = excelCell2;
					string attribute = A_0.GetAttribute("table:formula");
					if (!string.IsNullOrEmpty(attribute))
					{
						excelCell2.Formula = attribute.Substring(attribute.IndexOf('='));
					}
					string attribute2 = A_0.GetAttribute("office:value-type");
					bool flag = this.c || attribute2 == null || attribute2 == "string";
					if (!flag)
					{
						excelCell2.Value = ck.a(A_0, attribute2);
					}
					this.a(A_0, excelCell2, A_2, A_4, flag, A_5, A_1);
				}
				else
				{
					excelCell2.Value = excelCell.Value;
					if (excelCell.HasHyperlink)
					{
						excelCell2.Hyperlink = excelCell.Hyperlink;
					}
					if (excelCell.HasComment)
					{
						excelCell2.Comment = excelCell.Comment;
					}
					if (excelCell.Formula != null)
					{
						excelCell2.Formula = excelCell.Formula;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00010F70 File Offset: 0x0000FF70
	private new void a(eb A_0, ExcelCell A_1, int A_2, int A_3, bool A_4, List<ck.d> A_5, ExcelWorksheet A_6)
	{
		bool flag = false;
		string text = string.Empty;
		while (A_0.c("table:table-cell"))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (!(name == "office:annotation"))
				{
					if (!(name == "text:p"))
					{
						if (name == "draw:frame")
						{
							this.a(A_0, A_1.Parent, A_2, A_3, A_5);
						}
					}
					else if (A_4)
					{
						if (flag)
						{
							text += "\r\n";
						}
						else
						{
							flag = true;
						}
						text += this.b(A_0, A_1);
					}
				}
				else
				{
					A_1.Comment = this.a(A_0, A_6);
				}
			}
		}
		if (A_4 && !string.IsNullOrEmpty(text))
		{
			A_1.Value = text;
		}
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00011028 File Offset: 0x00010028
	private new void a(eb A_0, ExcelWorksheet A_1, int A_2, int A_3, List<ck.d> A_4)
	{
		AnchorCell anchorCell = null;
		AnchorCell anchorCell2 = null;
		Rectangle rectangle = default(Rectangle);
		rectangle.Width = (int)ck.a(A_0, "svg:width", 0.0, 3);
		rectangle.Height = (int)ck.a(A_0, "svg:height", 0.0, 3);
		if (A_2 != -1 && A_3 != -1)
		{
			rectangle.X = (int)ck.a(A_0, "svg:x", 0.0, 9);
			rectangle.Y = (int)ck.a(A_0, "svg:y", 0.0, 9);
			anchorCell = new AnchorCell(A_1.Columns[A_3], A_1.Rows[A_2], (long)rectangle.X, (long)rectangle.Y);
			string attribute = A_0.GetAttribute("table:end-cell-address");
			if (attribute != null)
			{
				double num = ck.a(A_0, "table:end-x", 0.0, 9);
				double num2 = ck.a(A_0, "table:end-y", 0.0, 9);
				ds.b b = new ds.b(attribute);
				int index;
				int index2;
				CellRange.PositionToRowColumn(b.c(), out index, out index2);
				anchorCell2 = new AnchorCell(A_1.Columns[index2], A_1.Rows[index], (long)((int)num), (long)((int)num2));
			}
		}
		else
		{
			string attribute2 = A_0.GetAttribute("draw:transform");
			if (attribute2 != null)
			{
				rectangle = ck.a(rectangle, attribute2);
			}
			else
			{
				rectangle.X = (int)ck.a(A_0, "svg:x", 0.0, 3);
				rectangle.Y = (int)ck.a(A_0, "svg:y", 0.0, 3);
			}
		}
		while (A_0.c("draw:frame"))
		{
			if (A_0.Name == "draw:image")
			{
				string attribute3 = A_0.GetAttribute("xlink:href");
				if (attribute3 != null)
				{
					MemoryStream memoryStream;
					if (this.f.ContainsKey(attribute3))
					{
						memoryStream = this.f[attribute3];
					}
					else
					{
						Stream a_ = this.a.a("/" + attribute3);
						memoryStream = cj.a(a_);
						this.f.Add(attribute3, memoryStream);
					}
					if (A_2 != -1 && A_3 != -1)
					{
						if (anchorCell2 != null)
						{
							A_1.Pictures.Add(memoryStream, PositioningMode.Move, anchorCell, anchorCell2, ExcelPicture.a(attribute3));
						}
						else
						{
							A_4.Add(new ck.d(memoryStream, anchorCell, rectangle, ExcelPicture.a(attribute3)));
						}
					}
					else
					{
						A_4.Add(new ck.d(memoryStream, rectangle, ExcelPicture.a(attribute3)));
					}
				}
			}
		}
	}

	// Token: 0x0600021E RID: 542 RVA: 0x000112B8 File Offset: 0x000102B8
	private new static Rectangle a(Rectangle A_0, string A_1)
	{
		string[] array = A_1.Split(new char[]
		{
			'(',
			' ',
			')'
		});
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			switch (num)
			{
			case 0:
				if (array[i] == "translate")
				{
					num = 1;
				}
				break;
			case 1:
				if (!string.IsNullOrEmpty(array[i]) && array[i] != "(")
				{
					A_0.X = (int)new e2(array[i]).a(3);
					num = 2;
				}
				break;
			case 2:
				if (!string.IsNullOrEmpty(array[i]))
				{
					A_0.Y = (int)new e2(array[i]).a(3);
					i = array.Length;
				}
				break;
			}
		}
		return A_0;
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0001137C File Offset: 0x0001037C
	private new static int a(bool A_0, int A_1, int A_2)
	{
		int num = A_0 ? 65536 : 256;
		return (A_1 + A_2 <= num) ? A_2 : ((A_1 >= num) ? A_2 : (num - A_1));
	}

	// Token: 0x06000220 RID: 544 RVA: 0x000113B0 File Offset: 0x000103B0
	private new static object a(eb A_0, string A_1)
	{
		object result = null;
		if (A_1 != null)
		{
			if (!(A_1 == "float") && !(A_1 == "percentage"))
			{
				if (!(A_1 == "currency"))
				{
					if (!(A_1 == "date"))
					{
						if (!(A_1 == "time"))
						{
							if (A_1 == "boolean")
							{
								result = bool.Parse(A_0.GetAttribute("office:boolean-value"));
							}
						}
						else
						{
							result = ck.b(A_0.GetAttribute("office:time-value"));
						}
					}
					else
					{
						result = DateTime.Parse(A_0.GetAttribute("office:date-value"), CultureInfo.InvariantCulture);
					}
				}
				else
				{
					result = cj.a(double.Parse(A_0.GetAttribute("office:value"), NumberStyles.Float, CultureInfo.InvariantCulture));
				}
			}
			else
			{
				string attribute = A_0.GetAttribute("office:value");
				string text;
				if ((text = attribute) != null && text == "1.#INF")
				{
					result = attribute;
				}
				else
				{
					result = cj.a(double.Parse(attribute, NumberStyles.Float, CultureInfo.InvariantCulture));
				}
			}
		}
		return result;
	}

	// Token: 0x06000221 RID: 545 RVA: 0x000114D0 File Offset: 0x000104D0
	private new static DateTime b(string A_0)
	{
		bool flag = false;
		string text = string.Empty;
		DateTime result = default(DateTime);
		int i = 0;
		while (i < A_0.Length)
		{
			char c = A_0[i];
			char c2 = c;
			if (c2 <= 'H')
			{
				if (c2 != 'D')
				{
					if (c2 != 'H')
					{
						goto IL_111;
					}
					result.AddHours(double.Parse(text, CultureInfo.InvariantCulture));
					text = string.Empty;
				}
				else
				{
					result.AddDays(double.Parse(text, CultureInfo.InvariantCulture));
					text = string.Empty;
				}
			}
			else if (c2 != 'M')
			{
				switch (c2)
				{
				case 'S':
					result.AddSeconds(double.Parse(text, CultureInfo.InvariantCulture));
					text = string.Empty;
					break;
				case 'T':
					flag = true;
					break;
				default:
					if (c2 != 'Y')
					{
						goto IL_111;
					}
					result.AddYears(int.Parse(text, CultureInfo.InvariantCulture));
					text = string.Empty;
					break;
				}
			}
			else
			{
				if (flag)
				{
					result.AddMinutes(double.Parse(text, CultureInfo.InvariantCulture));
				}
				else
				{
					result.AddMonths(int.Parse(text, CultureInfo.InvariantCulture));
				}
				text = string.Empty;
			}
			IL_126:
			i++;
			continue;
			IL_111:
			if (char.IsNumber(c))
			{
				text += c;
				goto IL_126;
			}
			goto IL_126;
		}
		return result;
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00011618 File Offset: 0x00010618
	private new ExcelComment a(eb A_0, ExcelWorksheet A_1)
	{
		ExcelComment excelComment = new ExcelComment(A_1);
		string attribute = A_0.GetAttribute("office:display");
		excelComment.Shape = new dk();
		if (attribute != null)
		{
			excelComment.IsVisible = Convert.ToBoolean(attribute, CultureInfo.InvariantCulture);
		}
		bool flag = false;
		string text = "";
		while (A_0.c("office:annotation"))
		{
			string name;
			if ((name = A_0.Name) != null)
			{
				if (!(name == "dc:creator"))
				{
					if (name == "text:p")
					{
						if (flag)
						{
							text += "\r\n";
						}
						else
						{
							flag = true;
						}
						text += this.b(A_0, null);
					}
				}
				else
				{
					excelComment.Author = (string)A_0.a(typeof(string));
				}
			}
		}
		excelComment.Text = text;
		return excelComment;
	}

	// Token: 0x06000223 RID: 547 RVA: 0x000116E0 File Offset: 0x000106E0
	private new string b(eb A_0, ExcelCell A_1)
	{
		string text = "";
		if (A_0.IsEmptyElement)
		{
			return text;
		}
		while (A_0.Read() && A_0.Name != "text:p")
		{
			if (A_0.NodeType == XmlNodeType.Text)
			{
				text += A_0.Value;
			}
			else if (A_0.Name == "text:a" && A_0.NodeType == XmlNodeType.Element && A_1 != null && string.IsNullOrEmpty(A_1.Hyperlink.Location))
			{
				this.a(A_0, A_1);
			}
		}
		return text;
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00011768 File Offset: 0x00010768
	private new void a(eb A_0, ExcelCell A_1)
	{
		SpreadsheetHyperlink hyperlink = A_1.Hyperlink;
		string text = A_0.GetAttribute("xlink:href");
		if (!string.IsNullOrEmpty(text))
		{
			if (text[0] == '#')
			{
				text = text.Substring(1);
				if (text.Contains("!"))
				{
					ds.b b = new ds.b(text, '!');
					hyperlink.Location = b.b() + "!" + (string.IsNullOrEmpty(b.c()) ? "A1" : b.c());
					return;
				}
				if (text.Contains("."))
				{
					ds.b b2 = new ds.b(text);
					hyperlink.Location = b2.b() + "!" + (string.IsNullOrEmpty(b2.c()) ? "A1" : b2.c());
					return;
				}
				bool flag;
				try
				{
					int num;
					int num2;
					CellRange.a(text, out num, out num2, out flag);
				}
				catch
				{
					flag = true;
				}
				if (flag)
				{
					hyperlink.Location = text;
					this.e.a(hyperlink);
					return;
				}
				hyperlink.Location = A_1.Parent.Name + "!" + text;
				return;
			}
			else
			{
				if (text.IndexOf("../") == 0)
				{
					hyperlink.Location = text.Substring(3);
				}
				else
				{
					hyperlink.Location = text;
				}
				hyperlink.IsExternal = true;
			}
		}
	}

	// Token: 0x06000225 RID: 549 RVA: 0x000118B8 File Offset: 0x000108B8
	private new void e(eb A_0)
	{
		while (A_0.c("table:named-expressions"))
		{
			if (A_0.Name == "table:named-range")
			{
				string attribute = A_0.GetAttribute("table:cell-range-address");
				ds.b b = new ds.b(attribute);
				ExcelWorksheet excelWorksheet = this.b.Worksheets[b.b()];
				excelWorksheet.NamedRanges.a(null, A_0.GetAttribute("table:name"), excelWorksheet.Cells.GetSubrange(b.c(), b.a()), true);
			}
		}
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00011940 File Offset: 0x00010940
	private new void c()
	{
		Stream a_;
		try
		{
			a_ = this.a.a("/settings.xml");
		}
		catch
		{
			return;
		}
		using (eb eb = new eb(a_))
		{
			while (eb.c("office:document-settings"))
			{
				string attribute;
				if (eb.Name == "config:config-item-set" && (attribute = eb.GetAttribute("config:name")) != null)
				{
					if (!(attribute == "ooo:view-settings"))
					{
						if (attribute == "ooo:configuration-settings")
						{
							this.a(eb);
						}
					}
					else
					{
						this.d(eb);
					}
				}
			}
		}
	}

	// Token: 0x06000227 RID: 551 RVA: 0x000119F0 File Offset: 0x000109F0
	private new void d(eb A_0)
	{
		while (A_0.c("config:config-item-set"))
		{
			string attribute;
			if (A_0.Name == "config:config-item-map-named" && A_0.GetAttribute("config:name") == "Tables")
			{
				this.c(A_0);
			}
			else if (A_0.Name == "config:config-item" && (attribute = A_0.GetAttribute("config:name")) != null)
			{
				if (!(attribute == "ShowPageBreakPreview"))
				{
					if (!(attribute == "ActiveTable"))
					{
						if (!(attribute == "IsOutlineSymbolsSet"))
						{
							continue;
						}
						bool showOutlineSymbols = (bool)A_0.a(typeof(bool));
						foreach (ExcelWorksheet excelWorksheet in this.b.Worksheets)
						{
							excelWorksheet.ViewOptions.ShowOutlineSymbols = showOutlineSymbols;
						}
						continue;
					}
				}
				else
				{
					bool showInPageBreakPreview = (bool)A_0.a(typeof(bool));
					using (IEnumerator<ExcelWorksheet> enumerator2 = this.b.Worksheets.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							ExcelWorksheet excelWorksheet2 = enumerator2.Current;
							excelWorksheet2.ViewOptions.ShowInPageBreakPreview = showInPageBreakPreview;
						}
						continue;
					}
				}
				this.b.Worksheets.ActiveWorksheet = this.b.Worksheets[(string)A_0.a(typeof(string))];
			}
		}
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00011BA4 File Offset: 0x00010BA4
	private new void c(eb A_0)
	{
		while (A_0.c("config:config-item-map-named"))
		{
			if (A_0.Name == "config:config-item-map-entry")
			{
				this.b(A_0);
			}
		}
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00011BD0 File Offset: 0x00010BD0
	private new void b(eb A_0)
	{
		ExcelWorksheet excelWorksheet = this.b.Worksheets[A_0.GetAttribute("config:name")];
		ExcelViewOptions viewOptions = excelWorksheet.ViewOptions;
		PanesState? panesState = null;
		PanePosition activePane = PanePosition.BottomRight;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int column = 0;
		int num4 = 0;
		int num5 = 0;
		viewOptions.OutlineColumnButtonsRight = false;
		viewOptions.OutlineRowButtonsBelow = false;
		while (A_0.c("config:config-item-map-entry"))
		{
			string attribute;
			if (A_0.Name == "config:config-item" && (attribute = A_0.GetAttribute("config:name")) != null)
			{
				if (ep.e == null)
				{
					ep.e = new Dictionary<string, int>(11)
					{
						{
							"ZoomValue",
							0
						},
						{
							"PageViewZoomValue",
							1
						},
						{
							"HorizontalSplitMode",
							2
						},
						{
							"VerticalSplitMode",
							3
						},
						{
							"HorizontalSplitPosition",
							4
						},
						{
							"VerticalSplitPosition",
							5
						},
						{
							"ActiveSplitRange",
							6
						},
						{
							"PositionLeft",
							7
						},
						{
							"PositionRight",
							8
						},
						{
							"PositionTop",
							9
						},
						{
							"PositionBottom",
							10
						}
					};
				}
				int num6;
				if (ep.e.TryGetValue(attribute, out num6))
				{
					switch (num6)
					{
					case 0:
						viewOptions.Zoom = (int)A_0.a(typeof(int));
						break;
					case 1:
						viewOptions.PageBreakViewZoom = (int)A_0.a(typeof(int));
						break;
					case 2:
					case 3:
						switch ((int)A_0.a(typeof(int)))
						{
						case 1:
							panesState = new PanesState?(PanesState.Split);
							break;
						case 2:
							panesState = new PanesState?(PanesState.Frozen);
							break;
						}
						break;
					case 4:
						num = (int)A_0.a(typeof(int));
						break;
					case 5:
						num2 = (int)A_0.a(typeof(int));
						break;
					case 6:
						switch ((int)A_0.a(typeof(int)))
						{
						case 0:
							activePane = PanePosition.TopLeft;
							break;
						case 1:
							activePane = PanePosition.TopRight;
							break;
						case 2:
							activePane = PanePosition.BottomLeft;
							break;
						case 3:
							activePane = PanePosition.BottomRight;
							break;
						}
						break;
					case 7:
						num3 = (int)A_0.a(typeof(int));
						break;
					case 8:
						column = (int)A_0.a(typeof(int));
						break;
					case 9:
						num4 = (int)A_0.a(typeof(int));
						break;
					case 10:
						num5 = (int)A_0.a(typeof(int));
						break;
					}
				}
			}
		}
		excelWorksheet.k = num3;
		if (panesState == null)
		{
			excelWorksheet.j = num5;
			return;
		}
		excelWorksheet.j = num4;
		float xSplit = (panesState == PanesState.Frozen) ? ((float)(num - num3)) : ((float)(new e2((double)num, 3).a(4) * 20.0));
		float ySplit = (panesState == PanesState.Frozen) ? ((float)(num2 - num4)) : ((float)(new e2((double)num2, 3).a(4) * 20.0));
		excelWorksheet.Panes = new WorksheetPanes(panesState.Value, xSplit, ySplit, CellRange.RowColumnToPosition(num5, column), activePane);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00011F70 File Offset: 0x00010F70
	private new void a(eb A_0)
	{
		while (A_0.c("config:config-item-set"))
		{
			string attribute;
			if ((attribute = A_0.GetAttribute("config:name")) != null)
			{
				if (!(attribute == "ShowZeroValues"))
				{
					if (!(attribute == "HasColumnRowHeaders"))
					{
						if (!(attribute == "ShowGrid"))
						{
							continue;
						}
						goto IL_F7;
					}
				}
				else
				{
					bool showZeroValues = (bool)A_0.a(typeof(bool));
					using (IEnumerator<ExcelWorksheet> enumerator = this.b.Worksheets.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							ExcelWorksheet excelWorksheet = enumerator.Current;
							excelWorksheet.ViewOptions.ShowZeroValues = showZeroValues;
						}
						continue;
					}
				}
				bool showSheetHeaders = (bool)A_0.a(typeof(bool));
				using (IEnumerator<ExcelWorksheet> enumerator2 = this.b.Worksheets.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						ExcelWorksheet excelWorksheet2 = enumerator2.Current;
						excelWorksheet2.ViewOptions.ShowSheetHeaders = showSheetHeaders;
					}
					continue;
				}
				IL_F7:
				bool showGridLines = (bool)A_0.a(typeof(bool));
				foreach (ExcelWorksheet excelWorksheet3 in this.b.Worksheets)
				{
					excelWorksheet3.ViewOptions.ShowGridLines = showGridLines;
				}
			}
		}
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00012108 File Offset: 0x00011108
	private new void b()
	{
		Stream stream = this.a.a.ContainsKey("/meta.xml") ? this.a.a("/meta.xml") : null;
		if (stream != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(stream);
			this.a(xmlDocument);
		}
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00012158 File Offset: 0x00011158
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
		if (xmlNode == null)
		{
			return;
		}
		DocumentProperties documentProperties = this.b.DocumentProperties;
		IDictionary<BuiltInDocumentProperties, string> builtIn = documentProperties.BuiltIn;
		IDictionary<string, object> custom = documentProperties.Custom;
		string text = string.Empty;
		foreach (object obj2 in xmlNode.ChildNodes)
		{
			XmlNode xmlNode3 = (XmlNode)obj2;
			string name;
			switch (name = xmlNode3.Name)
			{
			case "meta:initial-creator":
				builtIn[BuiltInDocumentProperties.Author] = xmlNode3.InnerText;
				break;
			case "dc:creator":
				builtIn[BuiltInDocumentProperties.LastSavedBy] = xmlNode3.InnerText;
				break;
			case "dc:title":
				builtIn[BuiltInDocumentProperties.Title] = xmlNode3.InnerText;
				break;
			case "dc:subject":
				builtIn[BuiltInDocumentProperties.Subject] = xmlNode3.InnerText;
				break;
			case "meta:keyword":
				text += string.Format("{0}{1}", string.IsNullOrEmpty(text) ? string.Empty : ", ", xmlNode3.InnerText);
				break;
			case "dc:description":
				builtIn[BuiltInDocumentProperties.Comments] = xmlNode3.InnerText;
				break;
			case "meta:user-defined":
			{
				XmlAttribute xmlAttribute = xmlNode3.Attributes["meta:name"];
				if (xmlAttribute != null)
				{
					custom[xmlAttribute.Value] = xmlNode3.InnerXml;
				}
				break;
			}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			builtIn[BuiltInDocumentProperties.Keywords] = text;
		}
		if (this.b)
		{
			((aw)this.b.ac).a = A_0;
		}
	}

	// Token: 0x0600022D RID: 557 RVA: 0x000123F4 File Offset: 0x000113F4
	private new void a(aw A_0)
	{
	}

	// Token: 0x0600022E RID: 558 RVA: 0x000123F6 File Offset: 0x000113F6
	private new static Color a(string A_0)
	{
		return cj.c(A_0.Substring(1));
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00012404 File Offset: 0x00011404
	private new static int a(e2 A_0, e2 A_1)
	{
		int num = (int)Math.Round(A_0.a(1));
		int num2 = (int)Math.Round(A_1.a(1));
		if (num > num2)
		{
			cj.Swap<int>(ref num, ref num2);
		}
		int[,] l = ds.l;
		for (int i = 0; i < l.GetLength(0); i++)
		{
			if (l[i, 0] == num && l[i, 1] == num2)
			{
				return l[i, 2];
			}
		}
		return 0;
	}

	// Token: 0x04000193 RID: 403
	private new const int a = 100;

	// Token: 0x04000194 RID: 404
	private new bool b;

	// Token: 0x04000195 RID: 405
	private new bool c;

	// Token: 0x04000196 RID: 406
	private new ck.b d = new ck.b();

	// Token: 0x04000197 RID: 407
	private new ck.c e = new ck.c();

	// Token: 0x04000198 RID: 408
	private new Dictionary<string, MemoryStream> f = new Dictionary<string, MemoryStream>();

	// Token: 0x04000199 RID: 409
	internal new int g;

	// Token: 0x02000035 RID: 53
	private new class b
	{
		// Token: 0x0400019A RID: 410
		public Dictionary<string, ds.f> a = new Dictionary<string, ds.f>();

		// Token: 0x0400019B RID: 411
		public Dictionary<string, string> b = new Dictionary<string, string>();

		// Token: 0x0400019C RID: 412
		public Dictionary<string, ck.a> c = new Dictionary<string, ck.a>();

		// Token: 0x0400019D RID: 413
		public Dictionary<string, ExcelPrintOptions> d = new Dictionary<string, ExcelPrintOptions>();
	}

	// Token: 0x02000036 RID: 54
	private new class a : ds.g
	{
		// Token: 0x06000231 RID: 561 RVA: 0x000124A6 File Offset: 0x000114A6
		public a(string A_0, ck.b A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000124B5 File Offset: 0x000114B5
		public new ExcelPrintOptions a()
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a.d[this.a];
		}

		// Token: 0x0400019E RID: 414
		private new ck.b a;
	}

	// Token: 0x02000037 RID: 55
	private new class c
	{
		// Token: 0x06000233 RID: 563 RVA: 0x000124D7 File Offset: 0x000114D7
		public void a(SpreadsheetHyperlink A_0)
		{
			this.a.Add(A_0);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x000124E8 File Offset: 0x000114E8
		public void a(ExcelWorksheetCollection A_0)
		{
			string[] array = A_0.SheetNames;
			Array.Sort<string>(array);
			foreach (SpreadsheetHyperlink spreadsheetHyperlink in this.a)
			{
				if (Array.BinarySearch<string>(array, spreadsheetHyperlink.Location) > 0)
				{
					SpreadsheetHyperlink spreadsheetHyperlink2 = spreadsheetHyperlink;
					spreadsheetHyperlink2.Location += "!A1";
				}
			}
		}

		// Token: 0x0400019F RID: 415
		private List<SpreadsheetHyperlink> a = new List<SpreadsheetHyperlink>();
	}

	// Token: 0x02000038 RID: 56
	private new struct d
	{
		// Token: 0x06000236 RID: 566 RVA: 0x0001257B File Offset: 0x0001157B
		public d(MemoryStream A_0, AnchorCell A_1, Rectangle A_2, ExcelPictureFormat A_3)
		{
			this = new ck.d(A_0, A_2, A_3);
			this.d = A_1;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0001258E File Offset: 0x0001158E
		public d(MemoryStream A_0, Rectangle A_1, ExcelPictureFormat A_2)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = null;
		}

		// Token: 0x040001A0 RID: 416
		public MemoryStream a;

		// Token: 0x040001A1 RID: 417
		public Rectangle b;

		// Token: 0x040001A2 RID: 418
		public ExcelPictureFormat c;

		// Token: 0x040001A3 RID: 419
		public AnchorCell d;
	}
}
