using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x0200004F RID: 79
internal class fm : eu
{
	// Token: 0x060002E6 RID: 742 RVA: 0x0001B980 File Offset: 0x0001A980
	public fm(b0 A_0, ExcelFile A_1, bool A_2) : base(A_0, A_1)
	{
		this.i = A_2;
		if (A_2)
		{
			cy cy = new cy();
			cy.b = (string)this.a.a["/xl/workbook.xml"];
			this.b.ac = cy;
		}
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x0001BA1F File Offset: 0x0001AA1F
	public override void a()
	{
		this.g();
		this.f();
		this.c();
		this.b();
		this.d();
		this.b.CellStyleCache.a();
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x0001BA50 File Offset: 0x0001AA50
	private new void g()
	{
		if (!this.a.a.Contains("/xl/sharedStrings.xml"))
		{
			return;
		}
		Stream input = this.a.a("/xl/sharedStrings.xml");
		using (XmlTextReader xmlTextReader = new XmlTextReader(input))
		{
			string text = null;
			bool flag = false;
			while (xmlTextReader.Read())
			{
				string localName2;
				if (xmlTextReader.NodeType == XmlNodeType.Element)
				{
					string localName;
					if ((localName = xmlTextReader.LocalName) != null)
					{
						if (!(localName == "si"))
						{
							if (!(localName == "rPh"))
							{
								if (localName == "t")
								{
									if (!flag)
									{
										if (text == null)
										{
											text = fm.b(xmlTextReader.ReadString());
										}
										else
										{
											text += fm.b(xmlTextReader.ReadString());
										}
									}
								}
							}
							else if (!xmlTextReader.IsEmptyElement)
							{
								flag = true;
							}
						}
						else
						{
							flag = false;
							if (xmlTextReader.IsEmptyElement)
							{
								this.a.Add(string.Empty);
							}
						}
					}
				}
				else if (xmlTextReader.NodeType == XmlNodeType.EndElement && (localName2 = xmlTextReader.LocalName) != null)
				{
					if (!(localName2 == "si"))
					{
						if (localName2 == "rPh")
						{
							flag = false;
						}
					}
					else
					{
						this.a.Add(text);
						text = null;
					}
				}
			}
		}
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x0001BBA0 File Offset: 0x0001ABA0
	private new void f()
	{
		Stream input = this.a.a("/xl/styles.xml");
		d7.a(ref this.h);
		using (XmlTextReader xmlTextReader = new XmlTextReader(input))
		{
			xmlTextReader.MoveToContent();
			bool flag = true;
			while (!flag || xmlTextReader.Read())
			{
				flag = true;
				if (xmlTextReader.NodeType == XmlNodeType.Element)
				{
					string localName;
					switch (localName = xmlTextReader.LocalName)
					{
					case "numFmts":
						this.b(xmlTextReader);
						continue;
					case "fonts":
						this.a(xmlTextReader);
						continue;
					case "fills":
						this.d(xmlTextReader);
						continue;
					case "borders":
						this.c(xmlTextReader);
						continue;
					case "cellXfs":
						this.b(xmlTextReader);
						continue;
					case "colors":
						this.a(xmlTextReader);
						continue;
					case "dxfs":
						if (this.i)
						{
							((cy)this.b.ac).a = xmlTextReader.ReadOuterXml();
							flag = false;
							continue;
						}
						continue;
					case "extLst":
						if (this.i)
						{
							((cy)this.b.ac).d = xmlTextReader.ReadOuterXml();
							flag = false;
							continue;
						}
						continue;
					}
					xmlTextReader.Skip();
					flag = false;
				}
			}
		}
		this.e();
	}

	// Token: 0x060002EA RID: 746 RVA: 0x0001BD80 File Offset: 0x0001AD80
	private new void b(XmlReader A_0)
	{
		if (A_0.IsEmptyElement)
		{
			return;
		}
		while (A_0.Read() && (A_0.NodeType != XmlNodeType.EndElement || A_0.LocalName != "numFmts"))
		{
			if (A_0.NodeType == XmlNodeType.Element && A_0.LocalName == "numFmt")
			{
				int a_ = cj.e(A_0, "numFmtId");
				string a_2 = cj.f(A_0, "formatCode");
				this.b.a(a_, a_2);
			}
		}
	}

	// Token: 0x060002EB RID: 747 RVA: 0x0001BDFC File Offset: 0x0001ADFC
	private new void a(XmlReader A_0)
	{
		if (A_0.IsEmptyElement)
		{
			return;
		}
		c7 c = new c7(null, -1);
		while (A_0.Read())
		{
			if (A_0.NodeType == XmlNodeType.Element)
			{
				string localName;
				switch (localName = A_0.LocalName)
				{
				case "b":
					c.e = 700;
					break;
				case "i":
					c.f = true;
					break;
				case "strike":
					c.g = true;
					break;
				case "u":
				{
					string text = A_0.GetAttribute("val");
					if (text == null)
					{
						text = "single";
					}
					c.i = (UnderlineStyle)Enum.Parse(typeof(UnderlineStyle), text, true);
					break;
				}
				case "vertAlign":
				{
					string value = cj.f(A_0, "val");
					c.h = (ScriptPosition)Enum.Parse(typeof(ScriptPosition), value, true);
					break;
				}
				case "sz":
					c.c = (int)(20f * cj.c(A_0, "val"));
					break;
				case "color":
					fm.a(A_0, ref c.d, ref c.a);
					break;
				case "name":
					c.b = cj.f(A_0, "val");
					break;
				case "font":
					if (A_0.IsEmptyElement)
					{
						this.a(ref c);
					}
					break;
				}
			}
			else if (A_0.NodeType == XmlNodeType.EndElement)
			{
				if (A_0.LocalName == "font")
				{
					this.a(ref c);
				}
				else if (A_0.LocalName == "fonts")
				{
					return;
				}
			}
		}
	}

	// Token: 0x060002EC RID: 748 RVA: 0x0001C024 File Offset: 0x0001B024
	private new void a(ref c7 A_0)
	{
		if (A_0.c == -1)
		{
			A_0.c = this.b.DefaultFontSize;
		}
		if (A_0.b == null)
		{
			A_0.b = this.b.DefaultFontName;
		}
		if (this.c.Count == 0)
		{
			this.b.DefaultFontName = A_0.b;
			this.b.DefaultFontSize = A_0.c;
		}
		this.c.Add(A_0);
		A_0 = new c7(null, -1);
	}

	// Token: 0x060002ED RID: 749 RVA: 0x0001C0B0 File Offset: 0x0001B0B0
	private new static Color b(int A_0)
	{
		string a_;
		switch (A_0)
		{
		case 1:
			return SystemColors.WindowText;
		case 2:
			a_ = "EEECE1";
			break;
		case 3:
			a_ = "1F497D";
			break;
		case 4:
			a_ = "4F81BD";
			break;
		case 5:
			a_ = "C0504D";
			break;
		case 6:
			a_ = "9BBB59";
			break;
		case 7:
			a_ = "8064A2";
			break;
		case 8:
			a_ = "4BACC6";
			break;
		case 9:
			a_ = "F79646";
			break;
		case 10:
			a_ = "0000FF";
			break;
		case 11:
			a_ = "800080";
			break;
		default:
			return SystemColors.Window;
		}
		return cj.c(a_);
	}

	// Token: 0x060002EE RID: 750 RVA: 0x0001C15C File Offset: 0x0001B15C
	private new static void a(XmlReader A_0, ref Color A_1, ref int A_2)
	{
		string attribute = A_0.GetAttribute("rgb");
		if (attribute != null)
		{
			A_1 = cj.c(attribute);
			return;
		}
		string attribute2 = A_0.GetAttribute("indexed");
		if (attribute2 != null)
		{
			A_2 = int.Parse(attribute2);
			return;
		}
		int num = cj.a(A_0, "theme", -1);
		if (num != -1)
		{
			Color color = fm.b(num);
			float num2 = cj.a(A_0, "tint", 0f);
			A_1 = ((num2 == 0f) ? color : fm.a(color, num2));
		}
	}

	// Token: 0x060002EF RID: 751 RVA: 0x0001C1E4 File Offset: 0x0001B1E4
	private new static Color a(Color A_0, float A_1)
	{
		int red = fm.a(A_0.R, A_1);
		int green = fm.a(A_0.G, A_1);
		int blue = fm.a(A_0.B, A_1);
		return Color.FromArgb(red, green, blue);
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x0001C224 File Offset: 0x0001B224
	private new static int a(byte A_0, float A_1)
	{
		if (A_1 < 0f)
		{
			return (int)((float)A_0 * (1f + A_1));
		}
		int num = 255;
		return (int)((double)((float)A_0 * (1f - A_1)) + ((double)num - (double)num * (1.0 - (double)A_1)));
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x0001C26C File Offset: 0x0001B26C
	private new void d(XmlTextReader A_0)
	{
		if (A_0.IsEmptyElement)
		{
			return;
		}
		d2 d = new d2();
		while (A_0.Read())
		{
			if (A_0.NodeType == XmlNodeType.Element)
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					if (!(localName == "patternFill"))
					{
						if (!(localName == "fgColor"))
						{
							if (localName == "bgColor")
							{
								fm.a(A_0, ref d.c, ref d.e);
							}
						}
						else
						{
							fm.a(A_0, ref d.b, ref d.d);
						}
					}
					else
					{
						string attribute = A_0.GetAttribute("patternType");
						if (attribute != null)
						{
							d.a = fm.f(attribute);
						}
					}
				}
			}
			else if (A_0.NodeType == XmlNodeType.EndElement)
			{
				if (A_0.LocalName == "fill")
				{
					this.d.Add(d);
					d = new d2();
				}
				if (A_0.LocalName == "fills")
				{
					return;
				}
			}
		}
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x0001C364 File Offset: 0x0001B364
	private new static FillPatternStyle f(string A_0)
	{
		return (FillPatternStyle)((int)Enum.Parse(typeof(XlsxFillStyle), A_0, true));
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x0001C38C File Offset: 0x0001B38C
	private new void c(XmlTextReader A_0)
	{
		if (A_0.IsEmptyElement)
		{
			return;
		}
		ff ff = new ff();
		int num = -1;
		while (A_0.Read())
		{
			string localName2;
			if (A_0.NodeType == XmlNodeType.Element)
			{
				string localName;
				switch (localName = A_0.LocalName)
				{
				case "border":
				{
					string attribute = A_0.GetAttribute("diagonalUp");
					if (attribute == "1")
					{
						ff.c |= MultipleBorders.DiagonalUp;
					}
					string attribute2 = A_0.GetAttribute("diagonalDown");
					if (attribute2 == "1")
					{
						ff.c |= MultipleBorders.DiagonalDown;
					}
					if (A_0.IsEmptyElement)
					{
						this.a(ref ff);
					}
					break;
				}
				case "left":
					num = 2;
					fm.a(A_0, ff, num);
					break;
				case "right":
					num = 3;
					fm.a(A_0, ff, num);
					break;
				case "top":
					num = 0;
					fm.a(A_0, ff, num);
					break;
				case "bottom":
					num = 1;
					fm.a(A_0, ff, num);
					break;
				case "diagonal":
				{
					num = 4;
					string attribute3 = A_0.GetAttribute("style");
					if (attribute3 != null && attribute3 != "none")
					{
						ff.b[num] = (LineStyle)Enum.Parse(typeof(LineStyle), attribute3, true);
					}
					break;
				}
				case "color":
					fm.a(A_0, ref ff.a[num], ref ff.d[num]);
					break;
				}
			}
			else if (A_0.NodeType == XmlNodeType.EndElement && (localName2 = A_0.LocalName) != null)
			{
				if (ep.w == null)
				{
					ep.w = new Dictionary<string, int>(7)
					{
						{
							"left",
							0
						},
						{
							"right",
							1
						},
						{
							"top",
							2
						},
						{
							"bottom",
							3
						},
						{
							"diagonal",
							4
						},
						{
							"border",
							5
						},
						{
							"borders",
							6
						}
					};
				}
				int num3;
				if (ep.w.TryGetValue(localName2, out num3))
				{
					switch (num3)
					{
					case 0:
					case 1:
					case 2:
					case 3:
					case 4:
						num = -1;
						break;
					case 5:
						this.a(ref ff);
						break;
					case 6:
						return;
					}
				}
			}
		}
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x0001C658 File Offset: 0x0001B658
	private new void a(ref ff A_0)
	{
		this.e.Add(A_0);
		A_0 = new ff();
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0001C670 File Offset: 0x0001B670
	private new static void a(XmlTextReader A_0, ff A_1, int A_2)
	{
		string attribute = A_0.GetAttribute("style");
		if (attribute != null && attribute != "none")
		{
			A_1.c |= CellBorder.b((IndividualBorder)A_2);
			A_1.b[A_2] = (LineStyle)Enum.Parse(typeof(LineStyle), attribute, true);
		}
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x0001C6CC File Offset: 0x0001B6CC
	private new void b(XmlTextReader A_0)
	{
		if (A_0.IsEmptyElement)
		{
			return;
		}
		CellStyle cellStyle = null;
		bool flag = false;
		bool flag2 = false;
		while (A_0.Read() && (A_0.NodeType != XmlNodeType.EndElement || A_0.LocalName != "cellXfs"))
		{
			string localName;
			if (A_0.NodeType == XmlNodeType.Element && (localName = A_0.LocalName) != null)
			{
				if (!(localName == "xf"))
				{
					if (!(localName == "alignment"))
					{
						if (localName == "protection")
						{
							if (flag2)
							{
								cellStyle.Locked = cj.a(A_0, "locked", true);
								cellStyle.FormulaHidden = cj.a(A_0, "hidden", false);
							}
						}
					}
					else if (flag)
					{
						this.a(A_0, cellStyle);
					}
				}
				else
				{
					cellStyle = this.a(A_0, out flag, out flag2);
					this.f.Add(cellStyle);
				}
			}
		}
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x0001C7A8 File Offset: 0x0001B7A8
	private new CellStyle a(XmlTextReader A_0, out bool A_1, out bool A_2)
	{
		CellStyle cellStyle = new CellStyle(this.b);
		d0 d = cellStyle.Element;
		d.a = new fi();
		string attribute = A_0.GetAttribute("numFmtId");
		string attribute2 = A_0.GetAttribute("fontId");
		string attribute3 = A_0.GetAttribute("fillId");
		string attribute4 = A_0.GetAttribute("borderId");
		string attribute5 = A_0.GetAttribute("applyNumberFormat");
		string attribute6 = A_0.GetAttribute("applyFont");
		string attribute7 = A_0.GetAttribute("applyFill");
		string attribute8 = A_0.GetAttribute("applyBorder");
		try
		{
			if (attribute5 != "0" && !string.IsNullOrEmpty(attribute))
			{
				d.a.f = int.Parse(attribute);
			}
			if (attribute6 != "0" && !string.IsNullOrEmpty(attribute2))
			{
				d.a.b = int.Parse(attribute2);
			}
			if (attribute7 != "0" && !string.IsNullOrEmpty(attribute3))
			{
				d.a.g = int.Parse(attribute3);
			}
			if (attribute8 != "0" && !string.IsNullOrEmpty(attribute4))
			{
				d.a.h = int.Parse(attribute4);
			}
		}
		catch (FormatException inner)
		{
			throw new SpreadsheetException(string.Concat(new string[]
			{
				"Error reading XF element. Variables are: numFmtIdStr=",
				attribute,
				", fontIdStr=",
				attribute2,
				", fillIdStr=",
				attribute3,
				", borderIdStr=",
				attribute4,
				", applyNumberFormatStr=",
				attribute5,
				", applyFontStr=",
				attribute6,
				", applyFillStr=",
				attribute7,
				", applyBorderStr=",
				attribute8,
				", "
			}), inner);
		}
		if (A_1 = cj.a(A_0, "applyAlignment", false))
		{
			cellStyle.b |= d0.a.x;
		}
		A_2 = cj.a(A_0, "applyProtection", false);
		return cellStyle;
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0001C9C8 File Offset: 0x0001B9C8
	private new void a(XmlTextReader A_0, CellStyle A_1)
	{
		string value = A_0.GetAttribute("horizontal");
		if (!string.IsNullOrEmpty(value))
		{
			if (value == "centerContinuous")
			{
				value = "centerAcross";
			}
			A_1.HorizontalAlignment = (HorizontalAlignmentStyle)Enum.Parse(typeof(HorizontalAlignmentStyle), value, true);
		}
		string attribute = A_0.GetAttribute("vertical");
		if (!string.IsNullOrEmpty(attribute))
		{
			A_1.VerticalAlignment = (VerticalAlignmentStyle)Enum.Parse(typeof(VerticalAlignmentStyle), attribute, true);
		}
		string attribute2 = A_0.GetAttribute("indent");
		if (!string.IsNullOrEmpty(attribute2))
		{
			A_1.Indent = int.Parse(attribute2);
		}
		string attribute3 = A_0.GetAttribute("textRotation");
		if (!string.IsNullOrEmpty(attribute3))
		{
			int num = int.Parse(attribute3);
			if (num == 255)
			{
				A_1.IsTextVertical = true;
			}
			else if (num > 90 && num <= 180)
			{
				A_1.Rotation = 90 - num;
			}
			else
			{
				A_1.Rotation = num;
			}
		}
		string attribute4 = A_0.GetAttribute("wrapText");
		if (attribute4 == "1")
		{
			A_1.WrapText = true;
		}
		string attribute5 = A_0.GetAttribute("shrinkToFit");
		if (attribute5 == "1")
		{
			A_1.ShrinkToFit = true;
		}
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x0001CB00 File Offset: 0x0001BB00
	private new void a(XmlTextReader A_0)
	{
		if (A_0.IsEmptyElement)
		{
			return;
		}
		int num = 0;
		bool flag = false;
		while (A_0.Read() && (A_0.NodeType != XmlNodeType.EndElement || A_0.LocalName != "colors"))
		{
			if (A_0.NodeType == XmlNodeType.Element && A_0.LocalName == "rgbColor")
			{
				string attribute = A_0.GetAttribute("rgb");
				if (attribute != null)
				{
					this.h[num] = cj.c(attribute);
					num++;
					if (!flag)
					{
						flag = true;
						cy cy = this.b.ac as cy;
						if (cy != null)
						{
							cy.c = this.h;
						}
					}
				}
			}
		}
	}

	// Token: 0x060002FA RID: 762 RVA: 0x0001CBB0 File Offset: 0x0001BBB0
	private new void e()
	{
		foreach (object obj in this.c)
		{
			c7 c = (c7)obj;
			this.a(ref c.a, ref c.d, Color.Black);
		}
		foreach (object obj2 in this.d)
		{
			d2 d = (d2)obj2;
			this.a(ref d.d, ref d.b, Color.Black);
			this.a(ref d.e, ref d.c, Color.White);
		}
		foreach (object obj3 in this.e)
		{
			ff ff = (ff)obj3;
			for (int i = 0; i < 5; i++)
			{
				this.a(ref ff.d[i], ref ff.a[i], Color.Black);
			}
		}
		foreach (object obj4 in this.f)
		{
			CellStyle cellStyle = (CellStyle)obj4;
			d0 d2 = cellStyle.Element;
			fi fi = d2.a;
			if (fi.f > -1)
			{
				d2.m = (string)this.b[fi.f];
				cellStyle.b |= d0.a.m;
			}
			if (fi.b > -1)
			{
				d2.n = (c7)this.c[fi.b];
				cellStyle.b |= d0.a.w;
			}
			if (fi.g > -1)
			{
				d2 d3 = (d2)this.d[fi.g];
				d2.d = d3.a;
				d2.f = d3.b;
				d2.e = d3.c;
				cellStyle.b |= d0.a.v;
			}
			if (fi.h > -1)
			{
				ff ff2 = (ff)this.e[fi.h];
				d2.p = ff2.b;
				d2.o = ff2.a;
				d2.q = ff2.c;
			}
		}
	}

	// Token: 0x060002FB RID: 763 RVA: 0x0001CEC0 File Offset: 0x0001BEC0
	private new void d()
	{
		foreach (object obj in this.f)
		{
			CellStyle cellStyle = (CellStyle)obj;
			cellStyle.Element.a = null;
		}
	}

	// Token: 0x060002FC RID: 764 RVA: 0x0001CF20 File Offset: 0x0001BF20
	private new void a(ref int A_0, ref Color A_1, Color A_2)
	{
		if (A_0 != -1)
		{
			if (A_1.ToArgb() == A_2.ToArgb())
			{
				A_1 = this.a(A_0);
			}
			A_0 = -1;
		}
	}

	// Token: 0x060002FD RID: 765 RVA: 0x0001CF47 File Offset: 0x0001BF47
	private new Color a(int A_0)
	{
		if (A_0 > this.h.Length - 1)
		{
			A_0 = 0;
		}
		return this.h[A_0];
	}

	// Token: 0x060002FE RID: 766 RVA: 0x0001CF6C File Offset: 0x0001BF6C
	private new void c()
	{
		ExcelWorksheetCollection worksheets = this.b.Worksheets;
		b1 b = new b1();
		b.a("/xl/workbook.xml", this.a);
		int index;
		string[] array = this.a(worksheets, b, out index);
		for (int i = 0; i < array.Length; i++)
		{
			this.c(worksheets[i], array[i]);
		}
		string[] array2 = worksheets.SheetNames;
		using (IEnumerator enumerator = this.g.GetEnumerator())
		{
			Predicate<string> predicate = null;
			fm.c c = new fm.c();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				c.a = (fm.b)obj;
				string text = c.a.c;
				string firstCell = c.a.e;
				string lastCell = c.a.f;
				bool flag = c.a.a;
				int num = c.a.b;
				if (c.a.h)
				{
					if (flag)
					{
						string[] array3 = array2;
						if (predicate == null)
						{
							predicate = new Predicate<string>(c.a);
						}
						if (!Array.Exists<string>(array3, predicate))
						{
							goto IL_1B0;
						}
					}
					ExcelWorksheet excelWorksheet = flag ? worksheets[c.a.d] : worksheets[num];
					if (flag)
					{
						num = 0;
						foreach (ExcelWorksheet excelWorksheet2 in worksheets)
						{
							if (c.a.d == excelWorksheet2.Name)
							{
								break;
							}
							num++;
						}
					}
					if (num < 5)
					{
						excelWorksheet.NamedRanges.a(null, text, worksheets[c.a.d].Cells.GetSubrange(firstCell, lastCell), flag);
						continue;
					}
					continue;
				}
				IL_1B0:
				this.b.DefinedNames.AddDefinedName(text, c.a.g, num);
			}
		}
		worksheets.ActiveWorksheet = worksheets[index];
	}

	// Token: 0x060002FF RID: 767 RVA: 0x0001D1B0 File Offset: 0x0001C1B0
	private new string[] a(ExcelWorksheetCollection A_0, b1 A_1, out int A_2)
	{
		A_1.b("application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml");
		ArrayList arrayList = new ArrayList();
		int num = 0;
		A_2 = 0;
		Stream input = this.a.a("/xl/workbook.xml");
		using (XmlTextReader xmlTextReader = new XmlTextReader(input))
		{
			xmlTextReader.MoveToContent();
			while (xmlTextReader.Read())
			{
				string localName;
				if (xmlTextReader.NodeType == XmlNodeType.Element && (localName = xmlTextReader.LocalName) != null)
				{
					if (!(localName == "sheet"))
					{
						if (!(localName == "workbookView"))
						{
							if (!(localName == "definedName"))
							{
								if (localName == "workbookPr")
								{
									this.b.Use1904DateSystem = cj.a(xmlTextReader, "date1904", false);
								}
							}
							else
							{
								int a_ = cj.a(xmlTextReader, "localSheetId", -1);
								string a_2 = cj.f(xmlTextReader, "name");
								string a_3 = xmlTextReader.ReadString();
								this.g.Add(new fm.b(a_, a_2, a_3));
							}
						}
						else
						{
							string attribute = xmlTextReader.GetAttribute("activeTab");
							if (!string.IsNullOrEmpty(attribute))
							{
								A_2 = int.Parse(attribute);
							}
						}
					}
					else
					{
						if (num < 5)
						{
							string worksheetName = cj.f(xmlTextReader, "name");
							string a_4 = cj.f(xmlTextReader, "r:id");
							string value = "/xl/worksheets/" + Path.GetFileName(A_1.d(a_4).c);
							string attribute2 = xmlTextReader.GetAttribute("state");
							ExcelWorksheet excelWorksheet = A_0.Add(worksheetName);
							if (attribute2 != null)
							{
								if (attribute2 == "hidden")
								{
									excelWorksheet.Visibility = SheetVisibility.Hidden;
								}
								else if (attribute2 == "veryHidden")
								{
									excelWorksheet.Visibility = SheetVisibility.VeryHidden;
								}
							}
							arrayList.Add(value);
						}
						else
						{
							string worksheetName2 = cj.f(xmlTextReader, "name");
							A_0.Add(worksheetName2);
						}
						num++;
					}
				}
			}
		}
		this.k = num;
		if (A_2 >= 5)
		{
			A_2 = 0;
		}
		return (string[])arrayList.ToArray(typeof(string));
	}

	// Token: 0x06000300 RID: 768 RVA: 0x0001D3D4 File Offset: 0x0001C3D4
	private new void c(ExcelWorksheet A_0, string A_1)
	{
		b1 b = new b1();
		cz cz = new cz();
		b.a(A_1, this.a);
		if (this.i)
		{
			cz.d = A_1;
			A_0.z = cz;
		}
		Stream input = this.a.a(A_1);
		using (XmlTextReader xmlTextReader = new XmlTextReader(input))
		{
			xmlTextReader.MoveToContent();
			bool flag = true;
			while ((!flag && !xmlTextReader.EOF) || xmlTextReader.Read())
			{
				flag = true;
				if (xmlTextReader.NodeType == XmlNodeType.Element)
				{
					string localName;
					switch (localName = xmlTextReader.LocalName)
					{
					case "sheetPr":
						this.f(A_0, xmlTextReader);
						continue;
					case "cols":
						this.b(A_0, xmlTextReader);
						continue;
					case "sheetData":
						this.h(A_0, xmlTextReader);
						continue;
					case "mergeCells":
						this.g(A_0, xmlTextReader);
						continue;
					case "printOptions":
						this.d(A_0, xmlTextReader);
						continue;
					case "pageSetup":
						this.e(A_0, xmlTextReader);
						continue;
					case "pageMargins":
						this.c(A_0, xmlTextReader);
						continue;
					case "sheetViews":
						this.b(A_0, xmlTextReader);
						continue;
					case "drawing":
						this.b(A_0, b.d(cj.f(xmlTextReader, "r:id")).c);
						continue;
					case "legacyDrawing":
						this.a(A_0, b, xmlTextReader);
						continue;
					case "legacyDrawingHF":
						if (this.i)
						{
							cz.e = Path.Combine("/xl/drawings/", Path.GetFileName(b.d(cj.f(xmlTextReader, "r:id")).c));
							continue;
						}
						continue;
					case "sheetFormatPr":
						this.a(A_0, xmlTextReader);
						continue;
					case "sheetProtection":
						fm.j(A_0, xmlTextReader);
						continue;
					case "autoFilter":
						if (this.i)
						{
							cz.f = xmlTextReader.ReadOuterXml();
							flag = false;
							continue;
						}
						continue;
					case "conditionalFormatting":
						if (this.i)
						{
							if (cz.g == null)
							{
								cz.g = new List<string>();
							}
							cz.g.Add(xmlTextReader.ReadOuterXml());
							flag = false;
							continue;
						}
						continue;
					case "hyperlinks":
						this.a(A_0, xmlTextReader, b);
						continue;
					case "headerFooter":
						fm.i(A_0, xmlTextReader);
						continue;
					case "dataValidations":
						A_0.DataValidations = DataValidationCollection.a.a(xmlTextReader, A_0, this.b.Use1904DateSystem);
						continue;
					case "tableParts":
						if (this.i)
						{
							cz.i = xmlTextReader.ReadOuterXml();
							flag = false;
							continue;
						}
						continue;
					case "rowBreaks":
						fm.b(A_0, xmlTextReader, "rowBreaks");
						continue;
					case "colBreaks":
						fm.b(A_0, xmlTextReader, "colBreaks");
						continue;
					case "extLst":
						if (this.i)
						{
							cz.l = xmlTextReader.ReadOuterXml();
							flag = false;
							continue;
						}
						continue;
					}
					xmlTextReader.Skip();
					flag = false;
				}
			}
		}
	}

	// Token: 0x06000301 RID: 769 RVA: 0x0001D804 File Offset: 0x0001C804
	private new static void j(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		if (cj.a(A_1, "sheet", false))
		{
			A_0.Protected = true;
			WorksheetProtection protectionSettings = A_0.ProtectionSettings;
			string attribute = A_1.GetAttribute("password");
			if (attribute != null)
			{
				protectionSettings.PasswordHash = (int)ushort.Parse(attribute, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			protectionSettings.AllowEditingObjects = !cj.a(A_1, "objects", false);
			protectionSettings.AllowEditingScenarios = !cj.a(A_1, "scenarios", false);
			protectionSettings.AllowFormattingCells = !cj.a(A_1, "formatCells", true);
			protectionSettings.AllowFormattingColumns = !cj.a(A_1, "formatColumns", true);
			protectionSettings.AllowFormattingRows = !cj.a(A_1, "formatRows", true);
			protectionSettings.AllowInsertingColumns = !cj.a(A_1, "insertColumns", true);
			protectionSettings.AllowInsertingRows = !cj.a(A_1, "insertRows", true);
			protectionSettings.AllowInsertingHyperlinks = !cj.a(A_1, "insertHyperlinks", true);
			protectionSettings.AllowDeletingColumns = !cj.a(A_1, "deleteColumns", true);
			protectionSettings.AllowDeletingRows = !cj.a(A_1, "deleteRows", true);
			protectionSettings.AllowSelectingLockedCells = !cj.a(A_1, "selectLockedCells", false);
			protectionSettings.AllowSorting = !cj.a(A_1, "sort", true);
			protectionSettings.AllowUsingAutoFilter = !cj.a(A_1, "autoFilter", true);
			protectionSettings.AllowUsingPivotTableReports = !cj.a(A_1, "pivotTables", true);
			protectionSettings.AllowSelectingUnlockedCells = !cj.a(A_1, "selectUnlockedCells", false);
		}
	}

	// Token: 0x06000302 RID: 770 RVA: 0x0001D990 File Offset: 0x0001C990
	private new static void b(ExcelWorksheet A_0, XmlTextReader A_1, string A_2)
	{
		bool flag = A_2 == "rowBreaks";
		if (A_1.IsEmptyElement)
		{
			return;
		}
		while (A_1.Read() && (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != A_2))
		{
			if (A_1.NodeType == XmlNodeType.Element && A_1.LocalName == "brk")
			{
				int num = cj.a(A_1, "id", 0);
				int num2 = cj.a(A_1, "min", 0);
				int num3 = cj.a(A_1, "max", 0);
				if (num2 != 0 || num3 != 0)
				{
					if (flag)
					{
						A_0.HorizontalPageBreaks.Add(num, num2, num3);
					}
					else
					{
						A_0.VerticalPageBreaks.Add(num, num2, num3);
					}
				}
				else if (flag)
				{
					A_0.HorizontalPageBreaks.Add(num);
				}
				else
				{
					A_0.VerticalPageBreaks.Add(num);
				}
			}
		}
	}

	// Token: 0x06000303 RID: 771 RVA: 0x0001DA64 File Offset: 0x0001CA64
	private new static void i(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		SheetHeaderFooter headersFooters = A_0.HeadersFooters;
		headersFooters.AlignWithMargins = cj.a(A_1, "alignWithMargins", true);
		headersFooters.ScaleWithDoc = cj.a(A_1, "scaleWithDoc", true);
		headersFooters.DifferentFirst = cj.a(A_1, "differentFirst", false);
		headersFooters.DifferentOddEven = cj.a(A_1, "differentOddEven", false);
		if (A_1.IsEmptyElement)
		{
			return;
		}
		bool flag = true;
		while ((!flag || A_1.Read()) && (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != "headerFooter"))
		{
			if (A_1.NodeType == XmlNodeType.Element)
			{
				flag = false;
				string localName;
				switch (localName = A_1.LocalName)
				{
				case "evenFooter":
					headersFooters.EvenFooter = A_1.ReadElementString();
					continue;
				case "evenHeader":
					headersFooters.EvenHeader = A_1.ReadElementString();
					continue;
				case "firstFooter":
					headersFooters.FirstFooter = A_1.ReadElementString();
					continue;
				case "firstHeader":
					headersFooters.FirstHeader = A_1.ReadElementString();
					continue;
				case "oddFooter":
					headersFooters.Footer = A_1.ReadElementString();
					continue;
				case "oddHeader":
					headersFooters.Header = A_1.ReadElementString();
					continue;
				}
				flag = true;
			}
			else
			{
				flag = true;
			}
		}
	}

	// Token: 0x06000304 RID: 772 RVA: 0x0001DC04 File Offset: 0x0001CC04
	private new void b(ExcelWorksheet A_0, XmlReader A_1)
	{
		if (A_1.IsEmptyElement)
		{
			return;
		}
		while (A_1.Read() && (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != "cols"))
		{
			if (A_1.NodeType == XmlNodeType.Element && A_1.LocalName == "col")
			{
				int num = cj.e(A_1, "min");
				int num2 = cj.e(A_1, "max");
				bool a_ = cj.a(A_1, "customWidth", false);
				float num3 = cj.a(A_1, "width", 0f);
				int a_2;
				bool a_3;
				bool a_4;
				fm.a(A_1, out a_2, out a_3, out a_4);
				CellStyle a_5 = this.a(A_1, "style");
				A_0.Columns.a(num - 1, num2 - 1, 255, a_, (int)(num3 * 256f), a_2, a_3, a_4, a_5);
			}
		}
	}

	// Token: 0x06000305 RID: 773 RVA: 0x0001DCDC File Offset: 0x0001CCDC
	private new static void a(XmlReader A_0, out int A_1, out bool A_2, out bool A_3)
	{
		A_1 = cj.a(A_0, "outlineLevel", 0);
		A_2 = cj.a(A_0, "collapsed", false);
		A_3 = cj.a(A_0, "hidden", false);
	}

	// Token: 0x06000306 RID: 774 RVA: 0x0001DD08 File Offset: 0x0001CD08
	private new void h(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		ExcelCell excelCell = null;
		string text = null;
		CellStyle cellStyle = null;
		bool flag = true;
		List<fm.a> list = new List<fm.a>();
		if (A_1.IsEmptyElement)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		while (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != "sheetData")
		{
			bool flag2 = true;
			string localName;
			if (A_1.NodeType == XmlNodeType.Element && (localName = A_1.LocalName) != null)
			{
				if (!(localName == "row"))
				{
					if (!(localName == "c"))
					{
						if (!(localName == "f"))
						{
							if (localName == "v")
							{
								string text2 = A_1.ReadElementString();
								flag2 = false;
								if (text == null)
								{
									text = "n";
								}
								string key;
								if ((key = text) == null)
								{
									goto IL_3DB;
								}
								if (ep.z == null)
								{
									ep.z = new Dictionary<string, int>(6)
									{
										{
											"s",
											0
										},
										{
											"b",
											1
										},
										{
											"n",
											2
										},
										{
											"e",
											3
										},
										{
											"str",
											4
										},
										{
											"inlineStr",
											5
										}
									};
								}
								int num3;
								if (!ep.z.TryGetValue(key, out num3))
								{
									goto IL_3DB;
								}
								object obj;
								switch (num3)
								{
								case 0:
								{
									int num4 = int.Parse(text2);
									obj = this.a[num4];
									break;
								}
								case 1:
								{
									int num4 = int.Parse(text2);
									if (num4 == 1)
									{
										obj = true;
									}
									else
									{
										if (num4 != 0)
										{
											throw new SpreadsheetException("Error: boolean value not in correct format (0/1).");
										}
										obj = false;
									}
									break;
								}
								case 2:
									obj = cj.a(double.Parse(text2, NumberStyles.Float, CultureInfo.InvariantCulture));
									break;
								case 3:
									obj = text2;
									break;
								case 4:
									obj = text2;
									break;
								case 5:
									obj = null;
									break;
								default:
									goto IL_3DB;
								}
								IL_3DD:
								if (flag)
								{
									if (excelCell.Formula == null)
									{
										obj = CellStyle.a(obj, cellStyle, this.b.Use1904DateSystem);
									}
									excelCell.Value = obj;
									goto IL_419;
								}
								goto IL_419;
								IL_3DB:
								obj = null;
								goto IL_3DD;
							}
							if (localName == "t")
							{
								excelCell.Value = fm.b(A_1.ReadElementString());
								flag2 = false;
							}
						}
						else
						{
							string text3 = null;
							string text4 = null;
							string attribute = A_1.GetAttribute("t");
							if (attribute == "shared")
							{
								text3 = A_1.GetAttribute("ref");
								text4 = A_1.GetAttribute("si");
							}
							string text2 = "=" + A_1.ReadElementString();
							flag2 = false;
							if (!this.i)
							{
								flag = false;
							}
							if (attribute == "shared")
							{
								if (text3 != null)
								{
									excelCell.Formula = text2;
									List<object> a_ = this.e(text2);
									List<fm.a> list2 = list;
									fm.a a = new fm.a();
									a.a(num);
									a.b(num2);
									a.a(a_);
									list2.Add(a);
								}
								else if (text4 != null)
								{
									excelCell.Formula = this.a(list[Convert.ToInt32(text4)], num, num2);
								}
							}
							else
							{
								excelCell.Formula = text2;
							}
						}
					}
					else
					{
						flag = true;
						string attribute2 = A_1.GetAttribute("r");
						if (attribute2 != null)
						{
							CellRange.PositionToRowColumn(attribute2, out num, out num2);
						}
						else
						{
							num2++;
						}
						if (num > this.l)
						{
							this.l = num;
						}
						if (num >= this.b.y - this.b.z)
						{
							return;
						}
						excelCell = A_0.Rows[num].AllocatedCells[num2];
						text = A_1.GetAttribute("t");
						cellStyle = this.a(A_1, "s");
						if (cellStyle != null)
						{
							excelCell.Style = cellStyle;
						}
					}
				}
				else
				{
					string attribute3 = A_1.GetAttribute("r");
					if (attribute3 != null)
					{
						num = ExcelRowCollection.RowNameToIndex(attribute3);
					}
					else
					{
						num++;
					}
					num2 = -1;
					float num5 = cj.a(A_1, "ht", 0f);
					bool a_2 = cj.a(A_1, "customHeight", false);
					bool flag3 = cj.a(A_1, "customFormat", false);
					int a_3;
					bool a_4;
					bool a_5;
					fm.a(A_1, out a_3, out a_4, out a_5);
					CellStyle a_6 = flag3 ? this.a(A_1, "s") : null;
					A_0.Rows[num].a(a_2, (int)(num5 * 20f), a_3, a_4, a_5, a_6);
				}
			}
			IL_419:
			if (flag2)
			{
				A_1.Read();
			}
		}
	}

	// Token: 0x06000307 RID: 775 RVA: 0x0001E15C File Offset: 0x0001D15C
	private new List<object> e(string A_0)
	{
		List<object> list = new List<object>();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = null;
		int num = 0;
		foreach (char c in A_0)
		{
			switch (num)
			{
			case 0:
				if (char.IsLetterOrDigit(c) || c == '$')
				{
					num = 1;
					stringBuilder2 = new StringBuilder();
					stringBuilder2.Append(c);
				}
				else if (c == '"')
				{
					stringBuilder.Append(c);
					num = 2;
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			case 1:
				if (char.IsLetterOrDigit(c) || c == '$')
				{
					stringBuilder2.Append(c);
				}
				else
				{
					string text = stringBuilder2.ToString();
					if (c != '(')
					{
						string text2;
						string text3;
						int[] array = this.a(text, out text2, out text3);
						if (array != null)
						{
							if (text2 != null)
							{
								stringBuilder.Append(text2);
							}
							list.Add(stringBuilder.ToString());
							list.Add(array);
							stringBuilder = new StringBuilder();
							if (text3 != null)
							{
								stringBuilder.Append(text3);
							}
							stringBuilder.Append(c);
							num = 0;
							break;
						}
					}
					stringBuilder.Append(text);
					stringBuilder.Append(c);
					num = 0;
				}
				break;
			case 2:
				stringBuilder.Append(c);
				if (c == '"')
				{
					num = 0;
				}
				break;
			}
		}
		if (num == 1)
		{
			string text4 = stringBuilder2.ToString();
			string text5;
			string text6;
			int[] array2 = this.a(text4, out text5, out text6);
			if (array2 != null)
			{
				if (text5 != null)
				{
					stringBuilder.Append(text5);
				}
				list.Add(stringBuilder.ToString());
				list.Add(array2);
				if (text6 != null)
				{
					list.Add(text6);
				}
				return list;
			}
			stringBuilder.Append(text4);
		}
		list.Add(stringBuilder.ToString());
		return list;
	}

	// Token: 0x06000308 RID: 776 RVA: 0x0001E310 File Offset: 0x0001D310
	private new int[] a(string A_0, out string A_1, out string A_2)
	{
		A_1 = null;
		A_2 = null;
		if (this.d(A_0))
		{
			return null;
		}
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		int num2 = 0;
		string text = "";
		string text2 = "";
		int i = 0;
		while (i < A_0.Length)
		{
			char c = A_0[i];
			switch (num2)
			{
			case 0:
				num2 = 1;
				if (c != '$')
				{
					goto IL_6B;
				}
				flag2 = true;
				break;
			case 1:
				goto IL_6B;
			case 2:
				goto IL_AF;
			case 3:
				goto IL_BC;
			}
			IL_DF:
			i++;
			continue;
			IL_6B:
			if (char.IsLetter(c))
			{
				text += c;
				goto IL_DF;
			}
			try
			{
				if (text == string.Empty)
				{
					return null;
				}
				num = ExcelColumnCollection.ColumnNameToIndex(text);
			}
			catch
			{
				return null;
			}
			IL_AF:
			num2 = 3;
			if (c == '$')
			{
				flag = true;
				goto IL_DF;
			}
			IL_BC:
			if (char.IsDigit(c))
			{
				text2 += c;
				goto IL_DF;
			}
			return null;
		}
		if (num2 != 3 && string.IsNullOrEmpty(text2))
		{
			return null;
		}
		int num3;
		try
		{
			num3 = ExcelRowCollection.RowNameToIndex(text2);
		}
		catch
		{
			return null;
		}
		if (flag && flag2)
		{
			return null;
		}
		int[] array = new int[]
		{
			-1,
			-1
		};
		if (flag)
		{
			A_2 = "$" + text2;
		}
		else
		{
			array[0] = num3;
		}
		if (flag2)
		{
			A_1 = "$" + text;
		}
		else
		{
			array[1] = num;
		}
		return array;
	}

	// Token: 0x06000309 RID: 777 RVA: 0x0001E4A0 File Offset: 0x0001D4A0
	private new string a(fm.a A_0, int A_1, int A_2)
	{
		int num = A_0.b();
		int num2 = A_0.c();
		List<object> list = A_0.a();
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < list.Count; i++)
		{
			if (i % 2 == 0)
			{
				stringBuilder.Append((string)list[i]);
			}
			else
			{
				int[] array = (int[])list[i];
				if (array[1] != -1)
				{
					stringBuilder.Append(ExcelColumnCollection.ColumnIndexToName(array[1] + A_2 - num2));
				}
				if (array[0] != -1)
				{
					stringBuilder.Append(ExcelRowCollection.RowIndexToName(array[0] + A_1 - num));
				}
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600030A RID: 778 RVA: 0x0001E544 File Offset: 0x0001D544
	private new bool d(string A_0)
	{
		foreach (object obj in this.g)
		{
			fm.b b = (fm.b)obj;
			if (b.c == A_0)
			{
				return true;
			}
		}
		foreach (DefinedName definedName in this.b.DefinedNames)
		{
			if (definedName.Name == A_0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600030B RID: 779 RVA: 0x0001E600 File Offset: 0x0001D600
	private new CellStyle a(XmlReader A_0, string A_1)
	{
		string attribute = A_0.GetAttribute(A_1);
		if (attribute == null)
		{
			return null;
		}
		int num = int.Parse(attribute);
		if (num >= this.f.Count)
		{
			return null;
		}
		return (CellStyle)this.f[num];
	}

	// Token: 0x0600030C RID: 780 RVA: 0x0001E644 File Offset: 0x0001D644
	private new void g(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		if (A_1.IsEmptyElement)
		{
			return;
		}
		while (A_1.Read() && (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != "mergeCells"))
		{
			if (A_1.NodeType == XmlNodeType.Element && A_1.LocalName == "mergeCell")
			{
				string text = cj.f(A_1, "ref");
				string[] array = text.Split(new char[]
				{
					':'
				}, 2);
				if (array != null && array.Length == 2)
				{
					A_0.Cells.GetSubrange(array[0], array[1]).Merged = true;
				}
			}
		}
	}

	// Token: 0x0600030D RID: 781 RVA: 0x0001E6DC File Offset: 0x0001D6DC
	private new void f(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		if (this.i)
		{
			string attribute = A_1.GetAttribute("codeName");
			if (attribute != null)
			{
				((cz)A_0.z).j = attribute;
			}
		}
		if (A_1.IsEmptyElement)
		{
			return;
		}
		bool flag = false;
		while ((flag || A_1.Read()) && (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != "sheetPr"))
		{
			flag = false;
			string localName;
			if (A_1.NodeType == XmlNodeType.Element && (localName = A_1.LocalName) != null)
			{
				if (!(localName == "pageSetUpPr"))
				{
					if (!(localName == "outlinePr"))
					{
						if (localName == "tabColor")
						{
							if (this.i)
							{
								((cz)A_0.z).k = A_1.ReadOuterXml();
								flag = true;
							}
						}
					}
					else
					{
						A_0.ViewOptions.OutlineRowButtonsBelow = cj.a(A_1, "summaryBelow", A_0.ViewOptions.OutlineRowButtonsBelow);
						A_0.ViewOptions.OutlineColumnButtonsRight = cj.a(A_1, "summaryRight", A_0.ViewOptions.OutlineColumnButtonsRight);
					}
				}
				else
				{
					A_0.PrintOptions.FitToPage = cj.a(A_1, "fitToPage", false);
				}
			}
		}
	}

	// Token: 0x0600030E RID: 782 RVA: 0x0001E810 File Offset: 0x0001D810
	private new void e(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		ExcelPrintOptions printOptions = A_0.PrintOptions;
		bool fitToPage = printOptions.FitToPage;
		int num = cj.a(A_1, "scale", 100);
		if (num < 10 || num > 400)
		{
			num = 100;
		}
		printOptions.AutomaticPageBreakScalingFactor = num;
		if (fitToPage)
		{
			printOptions.FitToPage = fitToPage;
		}
		printOptions.PaperSize = cj.a(A_1, "paperSize", 1);
		uint num2 = cj.a(A_1, "firstPageNumber", 1U);
		if (num2 < 2147483647U)
		{
			printOptions.StartPageNumber = (int)num2;
		}
		A_0.PrintOptions.e = (ushort)cj.a(A_1, "fitToWidth", 1);
		A_0.PrintOptions.f = (ushort)cj.a(A_1, "fitToHeight", 1);
		printOptions.PrintBlackWhite = cj.a(A_1, "blackAndWhite", false);
		printOptions.DraftQuality = cj.a(A_1, "draft", false);
		printOptions.UseStartPageNumber = cj.a(A_1, "useFirstPageNumber", false);
		printOptions.PrintResolution = this.a(A_1.GetAttribute("horizontalDpi"), 600);
		printOptions.VerticalPrintResolution = this.a(A_1.GetAttribute("verticalDpi"), 600);
		printOptions.NumberOfCopies = cj.a(A_1, "copies", 1);
		printOptions.Portrait = fm.e(A_1.GetAttribute("orientation"), true);
		printOptions.PrintCellNotes = fm.d(A_1.GetAttribute("cellComments"), false);
		printOptions.PrintNotesSheetEnd = fm.c(A_1.GetAttribute("cellComments"), false);
		printOptions.PrintPagesInRows = fm.b(A_1.GetAttribute("pageOrder"), false);
	}

	// Token: 0x0600030F RID: 783 RVA: 0x0001E994 File Offset: 0x0001D994
	private new void d(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		ExcelPrintOptions printOptions = A_0.PrintOptions;
		printOptions.PrintGridlines = cj.a(A_1, "gridLines", false);
		printOptions.PrintHeadings = cj.a(A_1, "headings", false);
		printOptions.HorizontalCentered = cj.a(A_1, "horizontalCentered", false);
		printOptions.VerticalCentered = cj.a(A_1, "verticalCentered", false);
	}

	// Token: 0x06000310 RID: 784 RVA: 0x0001E9F0 File Offset: 0x0001D9F0
	private new int a(string A_0, int A_1)
	{
		if (string.IsNullOrEmpty(A_0))
		{
			return A_1;
		}
		long num = (long)((ulong)uint.Parse(A_0));
		if (num <= 2147483647L)
		{
			return (int)num;
		}
		return A_1;
	}

	// Token: 0x06000311 RID: 785 RVA: 0x0001EA1C File Offset: 0x0001DA1C
	private new static bool e(string A_0, bool A_1)
	{
		if (A_0 != null)
		{
			if (A_0 == "portrait")
			{
				return true;
			}
			if (A_0 == "landscape")
			{
				return false;
			}
		}
		return A_1;
	}

	// Token: 0x06000312 RID: 786 RVA: 0x0001EA40 File Offset: 0x0001DA40
	private new static bool d(string A_0, bool A_1)
	{
		return (A_0 != null && (A_0 == "asDisplayed" || A_0 == "atEnd")) || A_1;
	}

	// Token: 0x06000313 RID: 787 RVA: 0x0001EA62 File Offset: 0x0001DA62
	private new static bool c(string A_0, bool A_1)
	{
		return (A_0 != null && A_0 == "atEnd") || A_1;
	}

	// Token: 0x06000314 RID: 788 RVA: 0x0001EA77 File Offset: 0x0001DA77
	private new static bool b(string A_0, bool A_1)
	{
		if (A_0 != null)
		{
			if (A_0 == "overThenDown")
			{
				return true;
			}
			if (A_0 == "downThenOver")
			{
				return false;
			}
		}
		return A_1;
	}

	// Token: 0x06000315 RID: 789 RVA: 0x0001EA9C File Offset: 0x0001DA9C
	private new void c(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		A_0.PrintOptions.TopMargin = (double)cj.c(A_1, "top");
		A_0.PrintOptions.BottomMargin = (double)cj.c(A_1, "bottom");
		A_0.PrintOptions.LeftMargin = (double)cj.c(A_1, "left");
		A_0.PrintOptions.RightMargin = (double)cj.c(A_1, "right");
		A_0.PrintOptions.HeaderMargin = (double)cj.c(A_1, "header");
		A_0.PrintOptions.FooterMargin = (double)cj.c(A_1, "footer");
	}

	// Token: 0x06000316 RID: 790 RVA: 0x0001EB34 File Offset: 0x0001DB34
	private new void b(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		bool flag = false;
		if (A_1.IsEmptyElement)
		{
			return;
		}
		bool flag2 = true;
		while ((!flag2 || A_1.Read()) && (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != "sheetViews"))
		{
			flag2 = true;
			if (A_1.NodeType == XmlNodeType.Element)
			{
				if (A_1.LocalName == "sheetView")
				{
					if (cj.e(A_1, "workbookViewId") == 0)
					{
						this.a(A_0, A_1);
						A_0.ViewOptions.Zoom = cj.a(A_1, "zoomScaleNormal", 100);
						A_0.ViewOptions.PageBreakViewZoom = cj.a(A_1, "zoomScaleSheetLayoutView", 100);
						A_0.ViewOptions.ShowFormulas = cj.a(A_1, "showFormulas", false);
						A_0.ViewOptions.ShowGridLines = cj.a(A_1, "showGridLines", true);
						A_0.ViewOptions.ShowSheetHeaders = cj.a(A_1, "showRowColHeaders", true);
						A_0.ViewOptions.ShowZeroValues = cj.a(A_1, "showZeros", true);
						A_0.ViewOptions.ShowColumnsFromRightToLeft = cj.a(A_1, "rightToLeft", false);
						A_0.ViewOptions.ShowOutlineSymbols = cj.a(A_1, "showOutlineSymbols", true);
						A_0.ViewOptions.ShowInPageBreakPreview = fm.a(A_1.GetAttribute("view"), false);
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
				else if (A_1.LocalName == "pane" && flag)
				{
					string attribute = A_1.GetAttribute("state");
					PanesState state = (attribute == null) ? PanesState.Split : ((PanesState)Enum.Parse(typeof(PanesState), attribute, true));
					float xSplit = cj.a(A_1, "xSplit", 0f);
					float ySplit = cj.a(A_1, "ySplit", 0f);
					string attribute2 = A_1.GetAttribute("topLeftCell");
					string attribute3 = A_1.GetAttribute("activePane");
					PanePosition activePane = (attribute3 == null) ? PanePosition.TopLeft : ((PanePosition)Enum.Parse(typeof(PanePosition), attribute3, true));
					A_0.Panes = new WorksheetPanes(state, xSplit, ySplit, attribute2, activePane);
				}
			}
		}
	}

	// Token: 0x06000317 RID: 791 RVA: 0x0001ED58 File Offset: 0x0001DD58
	private new void a(ExcelWorksheet A_0, XmlTextReader A_1)
	{
		string attribute = A_1.GetAttribute("topLeftCell");
		if (attribute != null)
		{
			int firstVisibleRow;
			int firstVisibleColumn;
			CellRange.PositionToRowColumn(attribute, out firstVisibleRow, out firstVisibleColumn);
			A_0.ViewOptions.FirstVisibleRow = firstVisibleRow;
			A_0.ViewOptions.FirstVisibleColumn = firstVisibleColumn;
		}
	}

	// Token: 0x06000318 RID: 792 RVA: 0x0001ED96 File Offset: 0x0001DD96
	private new static bool a(string A_0, bool A_1)
	{
		return (A_0 != null && A_0 == "pageBreakPreview") || A_1;
	}

	// Token: 0x06000319 RID: 793 RVA: 0x0001EDAC File Offset: 0x0001DDAC
	private new void b(ExcelWorksheet A_0, string A_1)
	{
		string a_ = Path.Combine("/xl/drawings/", Path.GetFileName(A_1));
		b1 b = new b1();
		if (this.i)
		{
			cz cz = (cz)A_0.z;
			cz.a = a_;
			cz.b = 1;
		}
		b.a(a_, this.a);
		Stream input = this.a.a(a_);
		using (XmlTextReader xmlTextReader = new XmlTextReader(input))
		{
			xmlTextReader.MoveToContent();
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "twoCellAnchor")
				{
					this.a(A_0, xmlTextReader, b);
				}
			}
		}
	}

	// Token: 0x0600031A RID: 794 RVA: 0x0001EE6C File Offset: 0x0001DE6C
	private new void a(ExcelWorksheet A_0, XmlTextReader A_1, b1 A_2)
	{
		if (A_1.IsEmptyElement)
		{
			return;
		}
		AnchorCell topLeftCell = null;
		AnchorCell bottomRightCell = null;
		MemoryStream memoryStream = null;
		bool flag = false;
		string text = string.Empty;
		if (this.j == null)
		{
			this.j = new Dictionary<string, MemoryStream>();
		}
		string attribute;
		PositioningMode mode;
		if ((attribute = A_1.GetAttribute("editAs")) != null)
		{
			if (attribute == "oneCell")
			{
				mode = PositioningMode.Move;
				goto IL_64;
			}
			if (attribute == "absolute")
			{
				mode = PositioningMode.FreeFloating;
				goto IL_64;
			}
		}
		mode = PositioningMode.MoveAndSize;
		IL_64:
		bool flag2 = false;
		bool flag3 = true;
		while (flag3 && A_1.Read())
		{
			string localName2;
			if (A_1.NodeType == XmlNodeType.Element)
			{
				string localName;
				if ((localName = A_1.LocalName) != null)
				{
					if (!(localName == "from"))
					{
						if (!(localName == "to"))
						{
							if (!(localName == "pic"))
							{
								if (!(localName == "blip"))
								{
									if (localName == "extLst")
									{
										if (!A_1.IsEmptyElement)
										{
											flag2 = true;
										}
									}
								}
								else if (flag && !flag2)
								{
									text = "/xl/media/" + Path.GetFileName(A_2.d(cj.f(A_1, "r:embed")).c);
									if (this.j.TryGetValue(text, out memoryStream))
									{
										memoryStream.Seek(0L, SeekOrigin.Begin);
									}
									else
									{
										memoryStream = new MemoryStream();
										Stream a_ = this.a.a(text);
										cj.a(a_, memoryStream);
										this.j.Add(text, memoryStream);
									}
								}
							}
							else
							{
								flag = true;
							}
						}
						else
						{
							bottomRightCell = fm.a(A_0, A_1, "to");
						}
					}
					else
					{
						topLeftCell = fm.a(A_0, A_1, "from");
					}
				}
			}
			else if (A_1.NodeType == XmlNodeType.EndElement && (localName2 = A_1.LocalName) != null)
			{
				if (!(localName2 == "extLst"))
				{
					if (localName2 == "twoCellAnchor")
					{
						flag3 = false;
					}
				}
				else
				{
					flag2 = false;
				}
			}
		}
		if (flag)
		{
			A_0.Pictures.Add(memoryStream ?? new MemoryStream(), mode, topLeftCell, bottomRightCell, ExcelPicture.a(text));
		}
	}

	// Token: 0x0600031B RID: 795 RVA: 0x0001F078 File Offset: 0x0001E078
	private new void a(ExcelWorksheet A_0, b1 A_1, XmlTextReader A_2)
	{
		string a_ = Path.Combine("/xl/drawings/", Path.GetFileName(A_1.d(cj.f(A_2, "r:id")).c));
		if (this.i)
		{
			((cz)A_0.z).h = a_;
		}
		Hashtable a_2 = this.a(A_0, a_);
		this.a(A_0, a_2, A_1.f("http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments"));
	}

	// Token: 0x0600031C RID: 796 RVA: 0x0001F0E0 File Offset: 0x0001E0E0
	private new void a(ExcelWorksheet A_0, Hashtable A_1, string A_2)
	{
		ArrayList arrayList = new ArrayList();
		string text = null;
		string text2 = null;
		int index = 0;
		bool flag = false;
		if (A_2 != null)
		{
			Stream input = this.a.a("/xl/" + Path.GetFileName(A_2));
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlTextReader.MoveToContent();
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.NodeType == XmlNodeType.Element)
					{
						if (xmlTextReader.LocalName == "author")
						{
							arrayList.Add(xmlTextReader.ReadString());
						}
						else if (xmlTextReader.LocalName == "comment")
						{
							text = xmlTextReader.GetAttribute("ref");
							index = cj.e(xmlTextReader, "authorId");
							flag = true;
						}
						else if (xmlTextReader.LocalName == "t" && flag)
						{
							if (text2 == null)
							{
								text2 = xmlTextReader.ReadString();
							}
							else
							{
								text2 += xmlTextReader.ReadString();
							}
						}
					}
					else if (xmlTextReader.NodeType == XmlNodeType.EndElement && xmlTextReader.LocalName == "comment")
					{
						ExcelCell excelCell = A_0.Cells[text];
						int num;
						int num2;
						CellRange.PositionToRowColumn(text, out num, out num2);
						dk dk = (dk)A_1[excelCell];
						ExcelComment comment = excelCell.Comment;
						comment.b = A_0;
						dk dk2 = comment.Shape;
						comment.Author = arrayList[index].ToString();
						comment.Text = text2;
						comment.IsVisible = dk.h();
						dk2.c((int)((ushort)num));
						dk2.d((int)((ushort)num2));
						if (dk.j)
						{
							dk2.i(dk.j());
							dk2.j(dk.k());
							dk2.m(dk.n());
							dk2.k(dk.q());
							dk2.l(dk.r());
							dk2.g(dk.p());
							dk2.f(dk.s());
							dk2.h(dk.l());
							dk2.j = true;
						}
						flag = false;
						text2 = null;
					}
				}
			}
		}
	}

	// Token: 0x0600031D RID: 797 RVA: 0x0001F33C File Offset: 0x0001E33C
	private new Hashtable a(ExcelWorksheet A_0, string A_1)
	{
		bool flag = false;
		bool a_ = false;
		int relativeRow = 0;
		int relativeColumn = 0;
		Hashtable hashtable = new Hashtable();
		Stream input = this.a.a(A_1);
		string[] array = null;
		using (XmlTextReader xmlTextReader = new XmlTextReader(input))
		{
			xmlTextReader.MoveToContent();
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element)
				{
					string localName;
					if (xmlTextReader.LocalName == "shape")
					{
						string attribute = xmlTextReader.GetAttribute("style");
						int num = attribute.IndexOf("visibility:visible");
						if (num != -1)
						{
							a_ = true;
						}
					}
					else if (xmlTextReader.LocalName == "ClientData")
					{
						string attribute2 = xmlTextReader.GetAttribute("ObjectType");
						if (object.Equals(attribute2, "Note"))
						{
							flag = true;
						}
					}
					else if (flag && (localName = xmlTextReader.LocalName) != null)
					{
						if (!(localName == "Row"))
						{
							if (!(localName == "Column"))
							{
								if (!(localName == "Anchor"))
								{
									if (localName == "Visible")
									{
										a_ = (xmlTextReader.IsEmptyElement || xmlTextReader.ReadContentAsBoolean());
									}
								}
								else
								{
									array = xmlTextReader.ReadString().Trim().Split(new char[]
									{
										','
									});
								}
							}
							else
							{
								relativeColumn = Convert.ToInt32(xmlTextReader.ReadElementString());
							}
						}
						else
						{
							relativeRow = Convert.ToInt32(xmlTextReader.ReadElementString());
						}
					}
				}
				else if (xmlTextReader.NodeType == XmlNodeType.EndElement)
				{
					if (xmlTextReader.LocalName == "ClientData" && flag)
					{
						dk dk = new dk();
						dk.a(a_);
						dk dk2 = dk;
						if (array != null)
						{
							dk2.i(int.Parse(array[0]));
							dk2.j(int.Parse(array[1]));
							dk2.l(int.Parse(array[2]));
							dk2.g(int.Parse(array[3]));
							dk2.m(int.Parse(array[4]));
							dk2.k(int.Parse(array[5]));
							dk2.f(int.Parse(array[6]));
							dk2.h(int.Parse(array[7]));
							dk2.j = true;
							array = null;
						}
						hashtable.Add(A_0.Cells[relativeRow, relativeColumn], dk2);
						flag = false;
					}
					else if (xmlTextReader.LocalName == "shape")
					{
						a_ = false;
					}
				}
			}
		}
		return hashtable;
	}

	// Token: 0x0600031E RID: 798 RVA: 0x0001F5F0 File Offset: 0x0001E5F0
	private new static AnchorCell a(ExcelWorksheet A_0, XmlTextReader A_1, string A_2)
	{
		int index = 0;
		int index2 = 0;
		long columnOffset = 0L;
		long rowOffset = 0L;
		if (A_1.IsEmptyElement)
		{
			return null;
		}
		bool flag = true;
		while ((!flag || A_1.Read()) && (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != A_2))
		{
			if (A_1.NodeType == XmlNodeType.Element)
			{
				flag = false;
				string localName;
				if ((localName = A_1.LocalName) != null)
				{
					if (localName == "col")
					{
						index = int.Parse(A_1.ReadElementString());
						continue;
					}
					if (localName == "colOff")
					{
						columnOffset = long.Parse(A_1.ReadElementString());
						continue;
					}
					if (localName == "row")
					{
						index2 = int.Parse(A_1.ReadElementString());
						continue;
					}
					if (localName == "rowOff")
					{
						rowOffset = long.Parse(A_1.ReadElementString());
						continue;
					}
				}
				flag = true;
			}
			else
			{
				flag = true;
			}
		}
		return new AnchorCell(A_0.Columns[index], A_0.Rows[index2], columnOffset, rowOffset);
	}

	// Token: 0x0600031F RID: 799 RVA: 0x0001F6F8 File Offset: 0x0001E6F8
	private new void a(ExcelWorksheet A_0, XmlReader A_1)
	{
		A_0.DefaultColumnWidth = (int)(cj.a(A_1, "defaultColWidth", -1f) * 256f);
		if (A_0.DefaultColumnWidth < 0)
		{
			A_0.DefaultColumnWidth = 2340;
		}
		float num = cj.a(A_1, "defaultRowHeight", -1f);
		if (num > 0f)
		{
			A_0.DefaultRowHeight = (int)(num * 20f);
		}
	}

	// Token: 0x06000320 RID: 800 RVA: 0x0001F760 File Offset: 0x0001E760
	private new void a(ExcelWorksheet A_0, XmlReader A_1, b1 A_2)
	{
		while (A_1.Read() && (A_1.NodeType != XmlNodeType.EndElement || A_1.LocalName != "hyperlinks"))
		{
			if (A_1.LocalName == "hyperlink" && A_1.NodeType == XmlNodeType.Element)
			{
				string[] array = cj.f(A_1, "ref").Split(new char[]
				{
					':'
				});
				string attribute = A_1.GetAttribute("tooltip");
				string attribute2 = A_1.GetAttribute("location");
				string attribute3 = A_1.GetAttribute("r:id");
				string a_ = (attribute3 == null) ? null : A_2.d(attribute3).c;
				int num;
				int num2;
				CellRange.PositionToRowColumn(array[0], out num, out num2);
				if (array.Length == 1 || A_0.Cells.GetSubrange(array[0], array[1]).Merged)
				{
					fm.a(A_0.Cells[num, num2].Hyperlink, num, num2, a_, attribute2, attribute);
				}
				else
				{
					int num3;
					int num4;
					CellRange.PositionToRowColumn(array[1], out num3, out num4);
					for (int i = num; i <= num3; i++)
					{
						for (int j = num2; j <= num4; j++)
						{
							fm.a(A_0.Cells[i, j].Hyperlink, i, j, a_, attribute2, attribute);
						}
					}
				}
			}
		}
	}

	// Token: 0x06000321 RID: 801 RVA: 0x0001F8B4 File Offset: 0x0001E8B4
	private new static void a(SpreadsheetHyperlink A_0, int A_1, int A_2, string A_3, string A_4, string A_5)
	{
		A_0.Row = A_1;
		A_0.Column = A_2;
		if (A_5 != null)
		{
			A_0.ToolTip = A_5;
		}
		if (A_4 != null)
		{
			A_0.Location = A_4;
			return;
		}
		if (A_3 != null)
		{
			A_0.Location = A_3;
			A_0.IsExternal = true;
		}
	}

	// Token: 0x06000322 RID: 802 RVA: 0x0001F8F0 File Offset: 0x0001E8F0
	private new void b()
	{
		XmlDocument a_;
		if ((a_ = this.c("/docProps/app.xml")) != null)
		{
			fm.a(a_, this.b.DocumentProperties, false);
		}
		if ((a_ = this.c(eu.a(this.a))) != null)
		{
			fm.a(a_, this.b.DocumentProperties, true);
		}
		if ((a_ = this.c("/docProps/custom.xml")) != null)
		{
			fm.a(a_, this.b.DocumentProperties);
		}
	}

	// Token: 0x06000323 RID: 803 RVA: 0x0001F968 File Offset: 0x0001E968
	private new XmlDocument c(string A_0)
	{
		if (this.a.a.ContainsKey(A_0))
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(this.a.a(A_0));
			return xmlDocument;
		}
		return null;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x0001F9A4 File Offset: 0x0001E9A4
	private new static void a(XmlDocument A_0, DocumentProperties A_1, bool A_2)
	{
		foreach (object obj in A_0.DocumentElement.ChildNodes)
		{
			XmlNode xmlNode = (XmlNode)obj;
			c2 c;
			if ((c = cl.a(xmlNode.LocalName, xmlNode.NamespaceURI, A_2)) != null)
			{
				A_1.BuiltIn.Add(c.a(), (xmlNode.FirstChild != null) ? xmlNode.FirstChild.Value : string.Empty);
			}
		}
	}

	// Token: 0x06000325 RID: 805 RVA: 0x0001FA3C File Offset: 0x0001EA3C
	private new static void a(XmlDocument A_0, DocumentProperties A_1)
	{
		foreach (object obj in A_0.DocumentElement.ChildNodes)
		{
			XmlNode xmlNode = (XmlNode)obj;
			fl fl;
			if ((fl = er.n(xmlNode.FirstChild.LocalName)) != null)
			{
				XmlNode firstChild = xmlNode.FirstChild.FirstChild;
				A_1.Custom.Add(xmlNode.Attributes["name"].Value, fl.b()((firstChild == null) ? string.Empty : firstChild.Value));
			}
		}
	}

	// Token: 0x06000326 RID: 806 RVA: 0x0001FAF4 File Offset: 0x0001EAF4
	internal new static string b(string A_0)
	{
		if (!cj.b(A_0))
		{
			return A_0;
		}
		return fm.a(A_0);
	}

	// Token: 0x06000327 RID: 807 RVA: 0x0001FB08 File Offset: 0x0001EB08
	private new static string a(string A_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = A_0.Length - 6;
		int i;
		for (i = 0; i < num; i++)
		{
			if (cj.a(A_0, i))
			{
				stringBuilder.Append((char)int.Parse(A_0.Substring(i + 2, 4), NumberStyles.HexNumber));
				i += 6;
			}
			else
			{
				stringBuilder.Append(A_0[i]);
			}
		}
		while (i < A_0.Length)
		{
			stringBuilder.Append(A_0[i]);
			i++;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000255 RID: 597
	private new ArrayList a = new ArrayList();

	// Token: 0x04000256 RID: 598
	private new dw b = new dw(true);

	// Token: 0x04000257 RID: 599
	private new ArrayList c = new ArrayList();

	// Token: 0x04000258 RID: 600
	private new ArrayList d = new ArrayList();

	// Token: 0x04000259 RID: 601
	private new ArrayList e = new ArrayList();

	// Token: 0x0400025A RID: 602
	private new ArrayList f = new ArrayList();

	// Token: 0x0400025B RID: 603
	private new ArrayList g = new ArrayList();

	// Token: 0x0400025C RID: 604
	private new Color[] h;

	// Token: 0x0400025D RID: 605
	private new bool i;

	// Token: 0x0400025E RID: 606
	private new Dictionary<string, MemoryStream> j;

	// Token: 0x0400025F RID: 607
	internal new int k;

	// Token: 0x04000260 RID: 608
	internal new int l;

	// Token: 0x02000050 RID: 80
	private new class a
	{
		// Token: 0x06000328 RID: 808 RVA: 0x0001FB8C File Offset: 0x0001EB8C
		[CompilerGenerated]
		public int b()
		{
			return this.a;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0001FB94 File Offset: 0x0001EB94
		[CompilerGenerated]
		public void a(int A_0)
		{
			this.a = A_0;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0001FB9D File Offset: 0x0001EB9D
		[CompilerGenerated]
		public int c()
		{
			return this.b;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0001FBA5 File Offset: 0x0001EBA5
		[CompilerGenerated]
		public void b(int A_0)
		{
			this.b = A_0;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0001FBAE File Offset: 0x0001EBAE
		[CompilerGenerated]
		public List<object> a()
		{
			return this.c;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0001FBB6 File Offset: 0x0001EBB6
		[CompilerGenerated]
		public void a(List<object> A_0)
		{
			this.c = A_0;
		}

		// Token: 0x04000261 RID: 609
		[CompilerGenerated]
		private int a;

		// Token: 0x04000262 RID: 610
		[CompilerGenerated]
		private int b;

		// Token: 0x04000263 RID: 611
		[CompilerGenerated]
		private List<object> c;
	}

	// Token: 0x02000051 RID: 81
	private new class b
	{
		// Token: 0x0600032F RID: 815 RVA: 0x0001FBC8 File Offset: 0x0001EBC8
		public b(int A_0, string A_1, string A_2)
		{
			this.g = A_2;
			if (A_2.IndexOf("#REF!") == -1 && A_2.IndexOf("!") != -1 && A_2.IndexOf(",") == -1)
			{
				bool flag = this.a(this.b(A_2));
				this.a(ref this.e, 1);
				this.a(ref this.f, 1048576);
				this.h = (flag && CellRange.a(this.e, this.f) && !fm.b.c(A_2));
			}
			else
			{
				this.h = false;
			}
			this.b = A_0;
			this.a = (A_0 == -1);
			this.c = A_1;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0001FC81 File Offset: 0x0001EC81
		private static bool c(string A_0)
		{
			return A_0.StartsWith("\"'[") || A_0.StartsWith("'[") || A_0.StartsWith("[");
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0001FCAA File Offset: 0x0001ECAA
		private void a(ref string A_0, int A_1)
		{
			if (!cj.e(A_0.Substring(A_0.Length - 1, 1)))
			{
				A_0 += A_1.ToString();
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0001FCD4 File Offset: 0x0001ECD4
		private string b(string A_0)
		{
			int num = -1;
			string text;
			do
			{
				num = A_0.IndexOf(",", num + 1);
				if (num == -1)
				{
					goto IL_2C;
				}
				text = A_0.Substring(0, num);
			}
			while (cj.a(text, '\'') % 2 != 0);
			return text;
			IL_2C:
			text = A_0;
			return text;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001FD10 File Offset: 0x0001ED10
		private bool a(string A_0)
		{
			string[] array = new string[2];
			int num = A_0.LastIndexOf('!');
			this.d = (A_0.StartsWith("'") ? A_0.Substring(1, num - 2) : A_0.Substring(0, num));
			this.d = this.d.Replace("''", "'");
			array = A_0.Substring(num + 1).Split(new char[]
			{
				':'
			});
			this.e = array[0].Replace("$", "");
			this.f = ((array.Length > 1) ? array[1].Replace("$", "") : this.e);
			return this.e.Length < array[0].Length;
		}

		// Token: 0x04000264 RID: 612
		public bool a;

		// Token: 0x04000265 RID: 613
		public int b;

		// Token: 0x04000266 RID: 614
		public string c;

		// Token: 0x04000267 RID: 615
		public string d;

		// Token: 0x04000268 RID: 616
		public string e;

		// Token: 0x04000269 RID: 617
		public string f;

		// Token: 0x0400026A RID: 618
		public string g;

		// Token: 0x0400026B RID: 619
		public bool h;
	}

	// Token: 0x02000052 RID: 82
	[CompilerGenerated]
	private new sealed class c
	{
		// Token: 0x06000335 RID: 821 RVA: 0x0001FDE6 File Offset: 0x0001EDE6
		public bool a(string A_0)
		{
			return A_0 == this.a.d;
		}

		// Token: 0x0400026C RID: 620
		public fm.b a;
	}
}
