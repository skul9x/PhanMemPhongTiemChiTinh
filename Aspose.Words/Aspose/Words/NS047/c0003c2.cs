using System;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS042;
using Aspose.Words.NS049;

namespace Aspose.Words.NS047
{
	// Token: 0x02000406 RID: 1030
	internal class c0003c2
	{
		// Token: 0x060024E9 RID: 9449 RVA: 0x000C9D4C File Offset: 0x000C7F4C
		internal static string m000b48(c0003c0 p0, ListLevel p1, double p2)
		{
			c0002a7 c0002a = new c0002a7();
			c0002a.m0008a7("margin-top", 0.0, enum0002be.f000ec5);
			c0002a.m0008a7("margin-bottom", 0.0, enum0002be.f000ec5);
			if (p0.p00001f.SaveOptions.p000337)
			{
				c0002a.m0008a2("list-style-type", c0003c2.m000b54(p1));
			}
			Shape p0002fa = p1.p0002fa;
			if (p0002fa != null && p2 > 0.0)
			{
				string arg = p0.m00135d(p0002fa, p2);
				c0002a.m0008a2("list-style-image", string.Format("url('{0}')", arg));
			}
			return c0002a.m0008a9(false);
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x000C9DE8 File Offset: 0x000C7FE8
		internal static string m000b49(TextOrientation p0)
		{
			if (p0 == TextOrientation.Downward || p0 == TextOrientation.VerticalFarEast)
			{
				return "tb-rl";
			}
			return "lr-tb";
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x000C9E0C File Offset: 0x000C800C
		internal static TextOrientation m000b4a(string p0)
		{
			if (c0001c3.m000666(p0, "tb-rl"))
			{
				return TextOrientation.VerticalFarEast;
			}
			return TextOrientation.Horizontal;
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000C9E20 File Offset: 0x000C8020
		internal static void m000b4b(PageSetup p0, c0002a7 p1, bool p2)
		{
			if (p0.p00030d != enum0001ca.f00094c)
			{
				p1.m0008a2("writing-mode", c0003c2.m000b4c(p0.p00030d));
			}
			if (p2)
			{
				c0003c2.m000b4e(p0.SectionStart, p1);
			}
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000C9E50 File Offset: 0x000C8050
		private static string m000b4c(enum0001ca p0)
		{
			if (p0 == enum0001ca.f00094d)
			{
				return "tb-rl";
			}
			return "lr-tb";
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000C9E70 File Offset: 0x000C8070
		private static enum0001ca m000b4d(string p0)
		{
			if (c0001c3.m000666(p0, "tb-rl"))
			{
				return enum0001ca.f00094d;
			}
			return enum0001ca.f00094c;
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000C9E84 File Offset: 0x000C8084
		internal static void m000b4e(SectionStart p0, c0002a7 p1)
		{
			switch (p0)
			{
			case SectionStart.Continuous:
				p1.m0008a2("page-break-before", "auto");
				goto IL_76;
			case SectionStart.NewColumn:
				p1.m0008a2("mso-column-break-before", "always");
				goto IL_76;
			case SectionStart.EvenPage:
				p1.m0008a2("page-break-before", "left");
				goto IL_76;
			case SectionStart.OddPage:
				p1.m0008a2("page-break-before", "right");
				goto IL_76;
			}
			p1.m0008a2("page-break-before", "always");
			IL_76:
			p1.m0008a2("mso-break-type", "section-break");
			p1.m0008a2("clear", "both");
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000C9F28 File Offset: 0x000C8128
		internal static void m000b4f(PageSetup p0, c0002a7 p1)
		{
			p1.m0008a4("size", new c0002c2
			{
				c0002c3.m0008d0(p0.PageWidth, enum0002be.f000ec5),
				c0002c3.m0008d0(p0.PageHeight, enum0002be.f000ec5)
			});
			p1.m0008a5("margin", p0.TopMargin, p0.RightMargin, p0.BottomMargin, p0.LeftMargin, enum0002be.f000ec5);
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x000C9F94 File Offset: 0x000C8194
		internal static void m000b50(c0002a7 p0, PageSetup p1)
		{
			c0002c3 c0002c = p0.get_p000013("size");
			if (c0002c != null)
			{
				c0003c2.m000b52(c0002c, p1);
			}
			for (int i = 0; i < p0.Count; i++)
			{
				string p2 = p0.m00006c(i);
				c0002c3 c0002c2 = p0.get_p000013(i);
				if (!object.ReferenceEquals(c0002c2, c0002c))
				{
					c0003c2.m000b51(p2, c0002c2, p1);
				}
			}
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000C9FEC File Offset: 0x000C81EC
		private static void m000b51(string p0, c0002c3 p1, PageSetup p2)
		{
			if (c0001c3.m000666(p0, "margin"))
			{
				c00022a c00022a = new c00022a(p1);
				c0003c2.m000b51("margin-left", c00022a.p000171, p2);
				c0003c2.m000b51("margin-right", c00022a.p000173, p2);
				c0003c2.m000b51("margin-top", c00022a.p000172, p2);
				c0003c2.m000b51("margin-bottom", c00022a.p000174, p2);
				return;
			}
			if (c0001c3.m000666(p0, "margin-left"))
			{
				if (p1.p0001eb)
				{
					p2.LeftMargin = p1.m0008dd(enum0002be.f000ec5, p2.PageWidth);
					return;
				}
			}
			else if (c0001c3.m000666(p0, "margin-right"))
			{
				if (p1.p0001eb)
				{
					p2.RightMargin = p1.m0008dd(enum0002be.f000ec5, p2.PageWidth);
					return;
				}
			}
			else if (c0001c3.m000666(p0, "margin-top"))
			{
				if (p1.p0001eb)
				{
					p2.TopMargin = p1.m0008dd(enum0002be.f000ec5, p2.PageHeight);
					return;
				}
			}
			else if (c0001c3.m000666(p0, "margin-bottom") && p1.p0001eb)
			{
				p2.BottomMargin = p1.m0008dd(enum0002be.f000ec5, p2.PageHeight);
			}
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000CA100 File Offset: 0x000C8300
		private static void m000b52(c0002c3 p0, PageSetup p1)
		{
			c000213 c = new c000213(p0);
			string text = c.p0000e9.m000017();
			if (text.Length != 0)
			{
				c0003c2.m000b53(text, p1);
				return;
			}
			p1.PageWidth = c.p0000e9.m000031(enum0002be.f000ec5);
			p1.PageHeight = c.p0000b3.m000031(enum0002be.f000ec5);
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x000CA158 File Offset: 0x000C8358
		private static void m000b53(string p0, PageSetup p1)
		{
			if (c0001c3.m000666(p0, "portrait") || c0001c3.m000666(p0, "auto"))
			{
				p1.Orientation = Orientation.Portrait;
				return;
			}
			if (c0001c3.m000666(p0, "landscape"))
			{
				p1.Orientation = Orientation.Landscape;
			}
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x000CA190 File Offset: 0x000C8390
		private static string m000b54(ListLevel p0)
		{
			string text = c0003bf.m000b3c(p0);
			if (text != null)
			{
				return text;
			}
			NumberStyle numberStyle = p0.NumberStyle;
			switch (numberStyle)
			{
			case NumberStyle.Arabic:
				return "decimal";
			case NumberStyle.UppercaseRoman:
				return "upper-roman";
			case NumberStyle.LowercaseRoman:
				return "lower-roman";
			case NumberStyle.UppercaseLetter:
				return "upper-latin";
			case NumberStyle.LowercaseLetter:
				return "lower-latin";
			case NumberStyle.Ordinal:
				return "decimal";
			case NumberStyle.Number:
				return "decimal";
			case NumberStyle.OrdinalText:
				return "decimal";
			default:
				if (numberStyle != NumberStyle.LeadingZero)
				{
					return "decimal";
				}
				return "decimal-leading-zero";
			}
		}
	}
}
