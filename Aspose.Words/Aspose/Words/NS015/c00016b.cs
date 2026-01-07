using System;
using Aspose.Words.NS013;
using Aspose.Words.NS034;
using Aspose.Words.NS054;

namespace Aspose.Words.NS015
{
	// Token: 0x02000243 RID: 579
	internal class c00016b
	{
		// Token: 0x060013A9 RID: 5033 RVA: 0x0004FE34 File Offset: 0x0004E034
		private c00016b()
		{
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x0004FE3C File Offset: 0x0004E03C
		internal static void m00001a(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("styles"))
			{
				if (!c00016b.m00048d(p0, false))
				{
					string p0001e;
					if ((p0001e = p00008b.p0001e3) != null)
					{
						if (p0001e == "default-style")
						{
							c000163.m00001a(p0, false);
							continue;
						}
						if (p0001e == "notes-configuration")
						{
							c00016b.m000490(p0);
							continue;
						}
						if (p0001e == "marker")
						{
							c00016b.m00048f(p0);
							continue;
						}
						if (p0001e == "stroke-dash")
						{
							c00016b.m00048e(p0);
							continue;
						}
					}
					p00008b.m00087d();
				}
			}
			p0.m00025f(true, false);
			c00016b.m000492(p0);
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0004FEE8 File Offset: 0x0004E0E8
		internal static bool m00048d(c0000d6 p0, bool p1)
		{
			c0000dc p00008b = p0.p00008b;
			string p0001e;
			switch (p0001e = p00008b.p0001e3)
			{
			case "style":
				c000163.m00001a(p0, p1);
				return true;
			case "list-style":
				c000125.m00001a(p0, p1);
				return true;
			case "date-style":
			case "time-style":
				c00011c.m00001a(p0, p1);
				return true;
			case "number-style":
			case "currency-style":
			case "percentage-style":
			case "boolean-style":
			case "text-style":
				return true;
			}
			return false;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0004FFE8 File Offset: 0x0004E1E8
		private static void m00048e(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			c000157 c = new c000157();
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m00025b(p00008b, c) && (p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "style"))
					{
						if (!(p0001e == "dots1"))
						{
							if (!(p0001e == "dots1-length"))
							{
								if (!(p0001e == "dots2"))
								{
									if (!(p0001e == "dots2-length"))
									{
										if (p0001e == "distance")
										{
											c.p0000d3 = p00008b.p000158;
										}
									}
									else
									{
										c.p0000d2 = p00008b.p000158;
									}
								}
								else
								{
									c.p0000d1 = p00008b.p000158;
								}
							}
							else
							{
								c.p0000d0 = p00008b.p000158;
							}
						}
						else
						{
							c.p0000cf = p00008b.p000158;
						}
					}
					else
					{
						c.p0000ce = p00008b.p000158;
					}
				}
			}
			p0.p00008c.m000063(c, false, false);
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x000500DC File Offset: 0x0004E2DC
		private static void m00048f(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			c000155 c = new c000155();
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m00025b(p00008b, c) && (p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "viewBox"))
					{
						if (p0001e == "d")
						{
							c.p0000cd = p00008b.p000158;
						}
					}
					else
					{
						c.p0000cc = p00008b.p000158;
					}
				}
			}
			p0.p00008c.m000063(c, false, false);
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x00050158 File Offset: 0x0004E358
		private static void m000490(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			string a = p00008b.m00087e("note-class", "");
			if (a != "")
			{
				FootnoteOptions footnoteOptions = (a == "endnote") ? p0.p00001f.EndnoteOptions : p0.p00001f.FootnoteOptions;
				p00008b.m000880();
				while (p00008b.m000881())
				{
					string p0001e;
					switch (p0001e = p00008b.p0001e3)
					{
					case "citation-style-name":
					{
						StyleIdentifier p = (a == "endnote") ? StyleIdentifier.EndnoteReference : StyleIdentifier.FootnoteReference;
						c00016b.m000491(p0, p00008b.p000158, p);
						break;
					}
					case "citation-body-style-name":
					{
						StyleIdentifier p2 = (a == "endnote") ? StyleIdentifier.EndnoteText : StyleIdentifier.FootnoteText;
						c00016b.m000491(p0, p00008b.p000158, p2);
						break;
					}
					case "start-value":
						footnoteOptions.StartNumber = int.Parse(p00008b.p000158) + 1;
						break;
					case "footnotes-position":
						footnoteOptions.Location = c000159.m00043c(p00008b.p000158);
						break;
					case "num-format":
						footnoteOptions.NumberStyle = c000159.m000459(p00008b.p000158);
						break;
					case "start-numbering-at":
						footnoteOptions.RestartRule = c000159.m000437(p00008b.p000158);
						break;
					}
				}
			}
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x00050380 File Offset: 0x0004E580
		private static void m000491(c0000d6 p0, string p1, StyleIdentifier p2)
		{
			c000156 c = (c000156)p0.p00008c.get_p000013(p1, null, false, false);
			Style style = Style.m000c57(StyleType.Character, 0, p2, c.p0000a1);
			if (c.p00017e != null)
			{
				c.p00017e.m0006ef(style.p00017e);
			}
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x000503CC File Offset: 0x0004E5CC
		private static void m000492(c0000d6 p0)
		{
			for (int i = 0; i < p0.p00008c.p00009e; i++)
			{
				c0000db c0000db = p0.p00008c.m000265(i);
				if (c0000db is c00015a)
				{
					c00015a c00015a = c0000db as c00015a;
					if (c00015a.p0000d4 == "paragraph")
					{
						c00016b.m000496(p0, c00015a);
					}
					if (c00015a.p0000d4 == "text" && p0.p00001f.Styles.m000c6c(c00015a.p0000a1, false) == null)
					{
						c00016b.m000494(p0, c00015a);
					}
					if (c00015a.p0000d4 == "table")
					{
						c00016b.m000493(p0, (c000160)c00015a);
					}
				}
			}
			c00016b.m000497(p0);
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00050480 File Offset: 0x0004E680
		private static void m000493(c0000d6 p0, c000160 p1)
		{
			if (c0001c3.m00064e(p1.p0000a1))
			{
				Style p2 = c00016b.m00048c(StyleType.Paragraph, p1.p0000a1, p0.p00001f);
				p0.p00001f.Styles.m000c68(p2, null);
			}
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x000504C0 File Offset: 0x0004E6C0
		private static void m000494(c0000d6 p0, c00015a p1)
		{
			if (!c00016b.m000495(p0, p1))
			{
				Style style = c00016b.m00048c(StyleType.Character, p1.p0000a1, p0.p00001f);
				c000156 c = (c000156)p1;
				if (c.p00017e != null)
				{
					c.p00017e.m0006ef(style.p00017e);
				}
				p0.p00001f.Styles.m000c68(style, null);
			}
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0005051C File Offset: 0x0004E71C
		private static bool m000495(c0000d6 p0, c00015a p1)
		{
			for (int i = 0; i < p0.p00008c.p00009e; i++)
			{
				c0000db c0000db = p0.p00008c.m000265(i);
				if (c0000db is c00011d && (c0000db as c00011d).p0006bc.Contains(p1.p0000a1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00050570 File Offset: 0x0004E770
		private static Style m00048c(StyleType p0, string p1, Document p2)
		{
			Style style = Style.m000c57(p0);
			string p3 = c000159.m00046e(p1);
			c0004c4.m000c8e(p3, p2.Styles, false, style);
			style.m000c0d(p1);
			return style;
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x000505A4 File Offset: 0x0004E7A4
		private static void m000496(c0000d6 p0, c00015a p1)
		{
			if (c0001c3.m00064e(p1.p0000a1))
			{
				Style style = c00016b.m00048c(StyleType.Paragraph, p1.p0000a1, p0.p00001f);
				c00015e c00015e = (c00015e)p1;
				if (c00015e.p00017e != null)
				{
					c00015e.p00017e.m0006ef(style.p00017e);
				}
				if (c00015e.p00017d != null)
				{
					c00015e.p00017d.m0006ef(style.p00017d);
				}
				if (c00015e.p00057a != -1)
				{
					style.p00017d.m0006a7(1280, c00015e.p00057a);
				}
				p0.p00001f.Styles.m000c68(style, null);
				return;
			}
			c00015e c00015e2 = (c00015e)p1;
			if (c00015e2.p00017e != null)
			{
				c00015e2.p00017e.m0006ef(p0.p00001f.Styles.p000348);
			}
			if (c00015e2.p00017d != null)
			{
				c00015e2.p00017d.m0006ef(p0.p00001f.Styles.p000349);
			}
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00050694 File Offset: 0x0004E894
		private static void m000497(c0000d6 p0)
		{
			for (int i = 0; i < p0.p00001f.Styles.Count; i++)
			{
				Style style = p0.p00001f.Styles[i];
				if (style.StyleIdentifier != StyleIdentifier.Normal && style.StyleIdentifier != StyleIdentifier.DefaultParagraphFont && style.StyleIdentifier != StyleIdentifier.NoList && style.StyleIdentifier != StyleIdentifier.TableNormal)
				{
					c0000db c0000db = p0.p00008c.get_p000013(style.Name, null, false, false);
					if (c0000db is c00015a)
					{
						c00015a c00015a = c0000db as c00015a;
						if (c00015a.p0000d6 != null)
						{
							Style style2 = p0.p00001f.Styles.m000c6c(c00015a.p0000d6, false);
							if (style2 != null && style2.Type == style.Type && c00015a.p0000a1 != c00015a.p0000d6)
							{
								style.p00033c = p0.p00001f.Styles.m000c6c(c00015a.p0000d6, false).p0002ee;
							}
						}
					}
				}
				if (style.Type == StyleType.Paragraph)
				{
					c00016b.m000498(style.ParagraphFormat);
				}
			}
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x000507A8 File Offset: 0x0004E9A8
		internal static void m000498(ParagraphFormat p0)
		{
			if (p0.Bidi)
			{
				if (p0.Alignment == ParagraphAlignment.Left)
				{
					p0.Alignment = ParagraphAlignment.Right;
					return;
				}
				if (p0.Alignment == ParagraphAlignment.Right)
				{
					p0.Alignment = ParagraphAlignment.Left;
				}
			}
		}
	}
}
