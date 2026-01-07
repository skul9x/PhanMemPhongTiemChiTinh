using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS042;

namespace Aspose.Words.NS047
{
	// Token: 0x02000403 RID: 1027
	internal class c0003b4
	{
		// Token: 0x060024B5 RID: 9397 RVA: 0x000C856C File Offset: 0x000C676C
		private c0003b4()
		{
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x000C8574 File Offset: 0x000C6774
		internal static void m000b01(string p0, Font p1)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			c0003b4.m000b01(new c0002a7(p0), p1);
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000C858C File Offset: 0x000C678C
		internal static void m000b01(c0002a7 p0, Font p1)
		{
			for (int i = 0; i < p0.Count; i++)
			{
				string p2 = p0.m00006c(i);
				c0002c3 p3 = p0.get_p000013(i);
				c0003b4.m000b02(p2, p3, p1);
			}
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x000C85C4 File Offset: 0x000C67C4
		private static void m000b02(string p0, c0002c3 p1, Font p2)
		{
			if (c0001c3.m000666(p0, "font"))
			{
				c0003b4.m000b03(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "font-family"))
			{
				c0003b4.m000b0a(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "font-size"))
			{
				c0003b4.m000b08(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "font-weight"))
			{
				c0003b4.m000b07(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "font-style"))
			{
				c0003b4.m000b05(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "font-variant"))
			{
				c0003b4.m000b06(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "text-transform"))
			{
				c0003b4.m000b0d(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "text-decoration"))
			{
				c0003b4.m000b0c(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "letter-spacing"))
			{
				c0003b4.m000b0e(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "vertical-align"))
			{
				c0003b4.m000b0f(p1, p2);
				return;
			}
			if (c0001c3.m000666(p0, "color"))
			{
				c0003b4.m000b10(p1, p2);
				return;
			}
			c0003b3.m000af6(p0, p1, p2.Border, null, null, null);
			c0003b2.m000af2(p0, p1, p2.Shading);
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x000C86DC File Offset: 0x000C68DC
		private static void m000b03(c0002c3 p0, Font p1)
		{
			c0002c2 c0002c = p0.m0008dc();
			if (c0003b4.m000b04(c0002c.get_p000013(0), p1))
			{
				return;
			}
			int i = 0;
			while (i < c0002c.Count)
			{
				c0002c3 p2 = c0002c.get_p000013(i);
				i++;
				if (!c0003b4.m000b05(p2, p1) && !c0003b4.m000b06(p2, p1) && !c0003b4.m000b07(p2, p1))
				{
					c0003b4.m000b08(p2, p1);
					break;
				}
			}
			if (i < c0002c.Count && c0003b4.m000b09(c0002c.get_p000013(i), p1))
			{
				i++;
			}
			if (i < c0002c.Count)
			{
				c0003b4.m000b0a(c0002c.get_p000013(i), p1);
			}
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x000C8770 File Offset: 0x000C6970
		private static bool m000b04(c0002c3 p0, Font p1)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f000ec8)
			{
				string p2 = p0.m000017();
				return c0001c3.m000666(p2, "caption") || c0001c3.m000666(p2, "icon") || c0001c3.m000666(p2, "menu") || c0001c3.m000666(p2, "message-box") || c0001c3.m000666(p2, "small-caption") || c0001c3.m000666(p2, "status-bar");
			}
			return false;
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x000C87EC File Offset: 0x000C69EC
		private static bool m000b05(c0002c3 p0, Font p1)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e != enum0002bf.f000ec8)
			{
				return false;
			}
			string p2 = p0.m000017();
			if (c0001c3.m000666(p2, "normal"))
			{
				p1.Italic = false;
				return true;
			}
			if (c0001c3.m000666(p2, "italic"))
			{
				p1.Italic = true;
				return true;
			}
			return c0001c3.m000666(p2, "oblique");
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x000C884C File Offset: 0x000C6A4C
		private static bool m000b06(c0002c3 p0, Font p1)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e != enum0002bf.f000ec8)
			{
				return false;
			}
			string p2 = p0.m000017();
			if (c0001c3.m000666(p2, "normal"))
			{
				p1.SmallCaps = false;
				return true;
			}
			if (c0001c3.m000666(p2, "small-caps"))
			{
				p1.SmallCaps = true;
				return true;
			}
			return false;
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x000C889C File Offset: 0x000C6A9C
		private static bool m000b07(c0002c3 p0, Font p1)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e != enum0002bf.f000ec8)
			{
				if (p0001e != enum0002bf.f000ad9)
				{
					return false;
				}
				int num = (int)p0.m00071d();
				if (num >= 100 && num <= 900 && num / 100 * 100 == num)
				{
					p1.Bold = (num >= 700);
					return true;
				}
				return false;
			}
			else
			{
				string p2 = p0.m000017();
				if (c0001c3.m000666(p2, "normal"))
				{
					p1.Bold = false;
					return true;
				}
				if (c0001c3.m000666(p2, "bold"))
				{
					p1.Bold = true;
					return true;
				}
				if (c0001c3.m000666(p2, "bolder"))
				{
					p1.Bold = true;
					return true;
				}
				if (c0001c3.m000666(p2, "lighter"))
				{
					p1.Bold = false;
					return true;
				}
				return false;
			}
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x000C8954 File Offset: 0x000C6B54
		private static bool m000b08(c0002c3 p0, Font p1)
		{
			switch (p0.p0001e8)
			{
			case enum0002bf.f000ec8:
			case enum0002bf.f000ec9:
			{
				string p2 = p0.m000017();
				if (c0001c3.m000666(p2, "xx-small"))
				{
					p1.Size = 7.5;
					return true;
				}
				if (c0001c3.m000666(p2, "x-small"))
				{
					p1.Size = 10.0;
					return true;
				}
				if (c0001c3.m000666(p2, "small"))
				{
					p1.Size = 12.0;
					return true;
				}
				if (c0001c3.m000666(p2, "medium"))
				{
					p1.Size = 13.5;
					return true;
				}
				if (c0001c3.m000666(p2, "large"))
				{
					p1.Size = 18.0;
					return true;
				}
				if (c0001c3.m000666(p2, "x-large"))
				{
					p1.Size = 24.0;
					return true;
				}
				if (c0001c3.m000666(p2, "xx-large"))
				{
					p1.Size = 36.0;
					return true;
				}
				return c0001c3.m000666(p2, "larger") || c0001c3.m000666(p2, "smaller");
			}
			case enum0002bf.f000ad9:
			case enum0002bf.f000eca:
			{
				double num = p0.m000031(enum0002be.f000ec5);
				if (num >= 0.0)
				{
					p1.Size = num;
				}
				return true;
			}
			case enum0002bf.f000ecb:
				return true;
			}
			return false;
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x000C8AA8 File Offset: 0x000C6CA8
		private static bool m000b09(c0002c3 p0, Font p1)
		{
			switch (p0.p0001e8)
			{
			case enum0002bf.f000ec8:
				return c0001c3.m000666(p0.m000017(), "normal");
			case enum0002bf.f000ad9:
			case enum0002bf.f000eca:
			case enum0002bf.f000ecb:
				return true;
			}
			return false;
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x000C8AF4 File Offset: 0x000C6CF4
		private static void m000b0a(c0002c3 p0, Font p1)
		{
			switch (p0.p0001e8)
			{
			case enum0002bf.f000ec8:
			case enum0002bf.f000ec9:
				p1.Name = c0003b4.m000b0b(p0.m000017());
				return;
			case enum0002bf.f000b62:
			{
				c0002c2 c0002c = p0.m0008dc();
				c0003b4.m000b0a(c0002c.get_p000013(0), p1);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x000C8B44 File Offset: 0x000C6D44
		private static string m000b0b(string p0)
		{
			if (c0001c3.m000666(p0, "serif"))
			{
				return "Times New Roman";
			}
			if (c0001c3.m000666(p0, "sans-serif"))
			{
				return "Arial";
			}
			if (c0001c3.m000666(p0, "cursive"))
			{
				return "Arial";
			}
			if (c0001c3.m000666(p0, "fantasy"))
			{
				return "Arial";
			}
			if (c0001c3.m000666(p0, "monospace"))
			{
				return "Courier New";
			}
			return p0;
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x000C8BB4 File Offset: 0x000C6DB4
		private static void m000b0c(c0002c3 p0, Font p1)
		{
			c0002c2 c0002c = p0.m0008dc();
			foreach (object obj in c0002c)
			{
				c0002c3 c0002c2 = (c0002c3)obj;
				string p2 = c0002c2.m000017();
				if (c0001c3.m000666(p2, "underline"))
				{
					p1.Underline = Underline.Single;
				}
				else if (c0001c3.m000666(p2, "overline"))
				{
					p1.Underline = Underline.Single;
				}
				else if (c0001c3.m000666(p2, "line-through"))
				{
					p1.StrikeThrough = true;
				}
				else if (c0001c3.m000666(p2, "none"))
				{
					p1.Underline = Underline.None;
					p1.StrikeThrough = false;
					break;
				}
			}
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x000C8C78 File Offset: 0x000C6E78
		private static void m000b0d(c0002c3 p0, Font p1)
		{
			p1.AllCaps = c0001c3.m000666(p0.m000017(), "uppercase");
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x000C8C90 File Offset: 0x000C6E90
		private static void m000b0e(c0002c3 p0, Font p1)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f000ec8)
			{
				if (c0001c3.m000666(p0.m000017(), "normal"))
				{
					p1.Spacing = 0.0;
				}
				return;
			}
			switch (p0001e)
			{
			case enum0002bf.f000ad9:
			case enum0002bf.f000eca:
				p1.Spacing = p0.m000031(enum0002be.f000ec5);
				return;
			default:
				return;
			}
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x000C8CE8 File Offset: 0x000C6EE8
		private static void m000b0f(c0002c3 p0, Font p1)
		{
			switch (p0.p0001e8)
			{
			case enum0002bf.f000ec8:
			{
				string p2 = p0.m000017();
				if (c0001c3.m000666(p2, "sub"))
				{
					p1.Subscript = true;
					return;
				}
				if (c0001c3.m000666(p2, "super"))
				{
					p1.Superscript = true;
					return;
				}
				if (c0001c3.m000666(p2, "baseline"))
				{
					p1.Subscript = false;
				}
				break;
			}
			case enum0002bf.f000b62:
			case enum0002bf.f000ec9:
			case enum0002bf.f0008dd:
			case enum0002bf.f000ecb:
				break;
			case enum0002bf.f000ad9:
			case enum0002bf.f000eca:
				p1.Position = p0.m000031(enum0002be.f000ec5);
				return;
			default:
				return;
			}
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000C8D74 File Offset: 0x000C6F74
		private static void m000b10(c0002c3 p0, Font p1)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e != enum0002bf.f0008dd)
			{
				return;
			}
			p1.Color = p0.m0008de();
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x000C8D9C File Offset: 0x000C6F9C
		internal static string m000b11(Font p0, enum0001bd p1, bool p2)
		{
			c0002a7 c0002a = new c0002a7();
			c0003b4.m000b11(c0002a, p0, p1, p2);
			return c0002a.m0008a9(false);
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000C8DC0 File Offset: 0x000C6FC0
		internal static void m000b11(c0002a7 p0, Font p1, enum0001bd p2, bool p3)
		{
			p0.m0008a3("font-family", p1.m0006bc(p2));
			double num = p1.Size;
			if (p1.p0002ef != enum000061.f0000e8)
			{
				num /= 1.5;
			}
			p0.m0008a7("font-size", num, enum0002be.f000ec5);
			if (p1.Bold || p1.Outline || p1.Emboss || p1.Engrave)
			{
				p0.m0008a2("font-weight", "bold");
			}
			else if (p1.m000c0a(60) || p1.m000c0a(90) || p1.m000c0a(170) || p1.m000c0a(180))
			{
				p0.m0008a2("font-weight", "normal");
			}
			if (p1.Italic)
			{
				p0.m0008a2("font-style", "italic");
			}
			else if (p1.m000c0a(70))
			{
				p0.m0008a2("font-style", "normal");
			}
			if (p1.SmallCaps)
			{
				p0.m0008a2("font-variant", "small-caps");
			}
			else if (p1.m000c0a(110))
			{
				p0.m0008a2("font-variant", "normal");
			}
			if (p1.AllCaps)
			{
				p0.m0008a2("text-transform", "uppercase");
			}
			else if (p1.m000c0a(120))
			{
				p0.m0008a2("text-transform", "none");
			}
			if (p3)
			{
				c0002c2 c0002c = new c0002c2();
				if (p1.StrikeThrough || p1.DoubleStrikeThrough)
				{
					c0002c.Add(c0002c3.m0008cc("line-through"));
				}
				if (p1.Underline != Underline.None)
				{
					c0002c.Add(c0002c3.m0008cc("underline"));
				}
				if (c0002c.Count == 0 && (p1.m000c0a(80) || p1.m000c0a(300) || p1.m000c0a(140)))
				{
					c0002c.Add(c0002c3.m0008cc("none"));
				}
				p0.m0008a4("text-decoration", c0002c);
			}
			if (p1.Spacing != 0.0)
			{
				p0.m0008a7("letter-spacing", p1.Spacing, enum0002be.f000ec5);
			}
			if (p1.Position != 0.0)
			{
				p0.m0008a7("vertical-align", p1.Position, enum0002be.f000ec5);
			}
			else if (p1.Subscript)
			{
				p0.m0008a2("vertical-align", "sub");
			}
			else if (p1.Superscript)
			{
				p0.m0008a2("vertical-align", "super");
			}
			else if (p1.m000c0a(210))
			{
				p0.m0008a2("vertical-align", "baseline");
			}
			if (p1.Color.ToArgb() != c00019b.f00009e.ToArgb() || p1.m000c0a(160))
			{
				p0.m0008a8("color", p1.Color);
			}
			if (p1.Hidden)
			{
				p0.m0008a2("display", "none");
			}
			else if (p1.m000c0a(130))
			{
				p0.m0008a2("display", "inline");
			}
			if (p1.HighlightColor.ToArgb() != c00019b.f00009e.ToArgb() || p1.m000c0a(20))
			{
				p0.m0008a8("background-color", p1.HighlightColor);
			}
			else
			{
				c0003b2.m000af5(p1.Shading, p0);
			}
			c0003b3.m000afe(p1.Border, p0);
		}
	}
}
