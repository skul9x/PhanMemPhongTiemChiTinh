using System;
using Aspose.Words.NS013;
using Aspose.Words.NS042;

namespace Aspose.Words.NS047
{
	// Token: 0x020003FF RID: 1023
	internal class c0003a6
	{
		// Token: 0x06002499 RID: 9369 RVA: 0x000C7434 File Offset: 0x000C5634
		private c0003a6()
		{
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000C743C File Offset: 0x000C563C
		internal static void m000ace(string p0, ParagraphFormat p1)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			c0003a6.m000ace(new c0002a7(p0), p1);
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000C7454 File Offset: 0x000C5654
		internal static void m000ace(c0002a7 p0, ParagraphFormat p1)
		{
			for (int i = 0; i < p0.Count; i++)
			{
				string p2 = p0.m00006c(i);
				c0002c3 p3 = p0.get_p000013(i);
				c0003a6.m000acf(p2, p3, p1);
			}
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x000C748C File Offset: 0x000C568C
		private static void m000acf(string p0, c0002c3 p1, ParagraphFormat p2)
		{
			if (c0001c3.m000666(p0, "margin"))
			{
				c00022a c00022a = new c00022a(p1);
				c0003a6.m000acf("margin-left", c00022a.p000171, p2);
				c0003a6.m000acf("margin-right", c00022a.p000173, p2);
				c0003a6.m000acf("margin-top", c00022a.p000172, p2);
				c0003a6.m000acf("margin-bottom", c00022a.p000174, p2);
				return;
			}
			if (c0001c3.m000666(p0, "margin-left"))
			{
				if (p1.p0001ea)
				{
					p2.LeftIndent = p1.m000031(enum0002be.f000ec5);
					return;
				}
			}
			else if (c0001c3.m000666(p0, "margin-right"))
			{
				if (p1.p0001ea)
				{
					p2.RightIndent = p1.m000031(enum0002be.f000ec5);
					return;
				}
			}
			else if (c0001c3.m000666(p0, "margin-top"))
			{
				if (p1.p0001ea)
				{
					p2.SpaceBeforeAuto = false;
					p2.SpaceBefore = p1.m000031(enum0002be.f000ec5);
					return;
				}
			}
			else if (c0001c3.m000666(p0, "margin-bottom"))
			{
				if (p1.p0001ea)
				{
					p2.SpaceAfterAuto = false;
					p2.SpaceAfter = p1.m000031(enum0002be.f000ec5);
					return;
				}
			}
			else if (c0001c3.m000666(p0, "text-indent"))
			{
				if (p1.p0001ea)
				{
					p2.FirstLineIndent = p1.m000031(enum0002be.f000ec5);
					return;
				}
			}
			else
			{
				if (c0001c3.m000666(p0, "text-align"))
				{
					p2.Alignment = c0003bf.m000b33(p1.m000017());
					return;
				}
				if (c0001c3.m000666(p0, "page-break-inside"))
				{
					p2.KeepTogether = (p1.m000017().ToLower() == "avoid");
					return;
				}
				if (c0001c3.m000666(p0, "page-break-after"))
				{
					p2.KeepWithNext = (p1.m000017().ToLower() == "avoid");
					return;
				}
				if (c0001c3.m000666(p0, "page-break-before"))
				{
					p2.PageBreakBefore = (p1.m000017().ToLower() == "always");
					return;
				}
				if (c0001c3.m000666(p0, "widows") || c0001c3.m000666(p0, "orphans"))
				{
					p2.WidowControl = (p1.m00071d() > 0.0);
					return;
				}
				if (c0001c3.m000666(p0, "line-height"))
				{
					switch (p1.p0001e8)
					{
					case enum0002bf.f000ec8:
					case enum0002bf.f000b62:
					case enum0002bf.f000ec9:
					case enum0002bf.f0008dd:
					case enum0002bf.f000ad9:
						break;
					case enum0002bf.f000eca:
						p2.LineSpacingRule = LineSpacingRule.AtLeast;
						p2.LineSpacing = p1.m000031(enum0002be.f000ec5);
						return;
					case enum0002bf.f000ecb:
					{
						p2.LineSpacingRule = LineSpacingRule.Multiple;
						double p3 = p1.m00071d() / 100.0;
						p2.LineSpacing = c00026e.m0007ff(p3);
						return;
					}
					default:
						return;
					}
				}
				else
				{
					if (c0001c3.m000666(p0, "padding"))
					{
						c00022a c00022a2 = new c00022a(p1);
						c0003a6.m000acf("padding-left", c00022a2.p000171, p2);
						c0003a6.m000acf("padding-right", c00022a2.p000173, p2);
						c0003a6.m000acf("padding-top", c00022a2.p000172, p2);
						c0003a6.m000acf("padding-bottom", c00022a2.p000174, p2);
						return;
					}
					if (c0001c3.m000666(p0, "padding-left"))
					{
						if (p1.p0001ea)
						{
							p2.Borders.Left.m000bca(p1.m000031(enum0002be.f000ec5));
							return;
						}
					}
					else if (c0001c3.m000666(p0, "padding-right"))
					{
						if (p1.p0001ea)
						{
							p2.Borders.Right.m000bca(p1.m000031(enum0002be.f000ec5));
							return;
						}
					}
					else if (c0001c3.m000666(p0, "padding-top"))
					{
						if (p1.p0001ea)
						{
							p2.Borders.Top.m000bca(p1.m000031(enum0002be.f000ec5));
							return;
						}
					}
					else if (c0001c3.m000666(p0, "padding-bottom"))
					{
						if (p1.p0001ea)
						{
							p2.Borders.Bottom.m000bca(p1.m000031(enum0002be.f000ec5));
							return;
						}
					}
					else
					{
						if (c0001c3.m000666(p0, "writing-mode"))
						{
							p2.p000329 = c0003c2.m000b4a(p1.m000017());
							return;
						}
						c0003b3.m000af6(p0, p1, p2.Borders);
						c0003b2.m000af2(p0, p1, p2.Shading);
					}
				}
			}
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x000C7854 File Offset: 0x000C5A54
		internal static string m000ad0(ParagraphFormat p0, double p1, bool p2, bool p3)
		{
			c0002a7 c0002a = new c0002a7();
			if (p2)
			{
				c0002a.m0008a7("margin-top", p0.SpaceBefore, enum0002be.f000ec5);
				c0002a.m0008a7("margin-bottom", p0.SpaceAfter, enum0002be.f000ec5);
			}
			else
			{
				double p4;
				if (p3)
				{
					p4 = p0.LeftIndent;
				}
				else
				{
					p4 = ((p0.LeftIndent + p0.FirstLineIndent >= 0.0) ? p0.LeftIndent : Math.Abs(p0.FirstLineIndent));
				}
				c0002a.m0008a5("margin", p0.SpaceBefore, p0.RightIndent, p0.SpaceAfter, p4, enum0002be.f000ec5);
				if (p0.FirstLineIndent != 0.0)
				{
					c0002a.m0008a7("text-indent", p0.FirstLineIndent, enum0002be.f000ec5);
				}
			}
			if (p0.Alignment != ParagraphAlignment.Left)
			{
				c0002a.m0008a2("text-align", c0003bf.m000b34(p0.Alignment));
			}
			if (p0.KeepTogether)
			{
				c0002a.m0008a2("page-break-inside", "avoid");
			}
			if (p0.KeepWithNext)
			{
				c0002a.m0008a2("page-break-after", "avoid");
			}
			if (p0.PageBreakBefore)
			{
				c0002a.m0008a2("page-break-before", "always");
			}
			if (!p0.WidowControl)
			{
				c0002a.m000718("widows", 0.0);
				c0002a.m000718("orphans", 0.0);
			}
			switch (p0.LineSpacingRule)
			{
			case LineSpacingRule.AtLeast:
			{
				double p5 = Math.Max(p0.LineSpacing, p1);
				c0002a.m0008a7("line-height", p5, enum0002be.f000ec5);
				break;
			}
			case LineSpacingRule.Exactly:
				c0002a.m0008a7("line-height", p0.LineSpacing, enum0002be.f000ec5);
				break;
			case LineSpacingRule.Multiple:
			{
				double p00031c = p0.p00031c;
				if (p00031c != 1.0)
				{
					c0002a.m0008a6("line-height", p00031c * 100.0);
					c0002a.m0008a7("font-size", p1, enum0002be.f000ec5);
				}
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Unknown line spacing rule."));
			}
			c0003b2.m000af5(p0.Shading, c0002a);
			c0003b3.m000afd(p0.Borders, true, false, c0002a);
			if (p0.p000329 != TextOrientation.Horizontal)
			{
				c0002a.m0008a2("writing-mode", c0003c2.m000b49(p0.p000329));
			}
			Style style = p0.Style;
			if (style != null && style.IsHeading && !style.Font.Bold)
			{
				c0002a.m0008a2("font-weight", "normal");
			}
			return c0002a.m0008a9(false);
		}
	}
}
