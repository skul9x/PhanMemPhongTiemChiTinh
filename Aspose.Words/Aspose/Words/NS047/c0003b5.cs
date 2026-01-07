using System;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS042;
using Aspose.Words.NS044;
using Aspose.Words.Tables;

namespace Aspose.Words.NS047
{
	// Token: 0x02000404 RID: 1028
	internal class c0003b5
	{
		// Token: 0x060024C9 RID: 9417 RVA: 0x000C9104 File Offset: 0x000C7304
		private c0003b5()
		{
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x000C910C File Offset: 0x000C730C
		internal static void m000b12(string p0, CellFormat p1)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			c0002a7 c0002a = new c0002a7(p0);
			for (int i = 0; i < c0002a.Count; i++)
			{
				string p2 = c0002a.m00006c(i);
				c0002c3 p3 = c0002a.get_p000013(i);
				c0003b5.m000b13(p2, p3, p1);
			}
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x000C9154 File Offset: 0x000C7354
		private static void m000b13(string p0, c0002c3 p1, CellFormat p2)
		{
			if (c0001c3.m000666(p0, "width"))
			{
				c0001b8 p3;
				if (c0003b5.m000b1b(p1, out p3))
				{
					p2.p000030 = p3;
					return;
				}
			}
			else
			{
				if (c0001c3.m000666(p0, "vertical-align"))
				{
					p2.VerticalAlignment = c0003bf.m000b35(p1.m000017());
					return;
				}
				if (c0001c3.m000666(p0, "padding"))
				{
					c00022a c00022a = new c00022a(p1);
					c0003b5.m000b13("padding-left", c00022a.p000171, p2);
					c0003b5.m000b13("padding-right", c00022a.p000173, p2);
					c0003b5.m000b13("padding-top", c00022a.p000172, p2);
					c0003b5.m000b13("padding-bottom", c00022a.p000174, p2);
					return;
				}
				if (c0001c3.m000666(p0, "padding-left"))
				{
					if (p1.p0001ea)
					{
						p2.LeftPadding = p1.m000031(enum0002be.f000ec5);
						return;
					}
				}
				else if (c0001c3.m000666(p0, "padding-right"))
				{
					if (p1.p0001ea)
					{
						p2.RightPadding = p1.m000031(enum0002be.f000ec5);
						return;
					}
				}
				else if (c0001c3.m000666(p0, "padding-top"))
				{
					if (p1.p0001ea)
					{
						p2.TopPadding = p1.m000031(enum0002be.f000ec5);
						return;
					}
				}
				else if (c0001c3.m000666(p0, "padding-bottom"))
				{
					if (p1.p0001ea)
					{
						p2.BottomPadding = p1.m000031(enum0002be.f000ec5);
						return;
					}
				}
				else
				{
					if (c0001c3.m000666(p0, "writing-mode"))
					{
						p2.Orientation = c0003c2.m000b4a(p1.m000017());
						return;
					}
					c0003b3.m000af6(p0, p1, p2.Borders);
					c0003b2.m000af2(p0, p1, p2.Shading);
				}
			}
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x000C92CC File Offset: 0x000C74CC
		internal static string m000b14(c000366 p0)
		{
			c0002a7 c0002a = new c0002a7();
			c000068 p = p0.p000180;
			c0003b5.m000b1a(c0002a, "width", p.p000030);
			c0002a.m0008a2("vertical-align", c0003bf.m000b36(p.p0002ef));
			c0003b5.m000b1c(c00026e.m000806(p.p00066e), c00026e.m000806(p.p00066f), c00026e.m000806(p.p000670), c00026e.m000806(p.p00066d), c0002a);
			c0003b2.m000af5(p.p000218, c0002a);
			c0003b3.m000afd(p.p0000c4, p.p0000c6, p.p0000c5, p.p0000c7, false, c0002a);
			if (p.p00058a != TextOrientation.Horizontal)
			{
				c0002a.m0008a2("writing-mode", c0003c2.m000b49(p.p00058a));
			}
			return c0002a.m0008a9(false);
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x000C9390 File Offset: 0x000C7590
		internal static void m000b15(string p0, RowFormat p1)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			c0002a7 c0002a = new c0002a7(p0);
			for (int i = 0; i < c0002a.Count; i++)
			{
				string p2 = c0002a.m00006c(i);
				c0002c3 p3 = c0002a.get_p000013(i);
				c0003b5.m000b16(p2, p3, p1);
			}
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x000C93D8 File Offset: 0x000C75D8
		private static void m000b16(string p0, c0002c3 p1, RowFormat p2)
		{
			if (c0001c3.m000666(p0, "height"))
			{
				if (p1.p0001ea)
				{
					p2.Height = p1.m000031(enum0002be.f000ec5);
					p2.HeightRule = HeightRule.AtLeast;
					return;
				}
			}
			else
			{
				if (c0001c3.m000666(p0, "padding"))
				{
					c00022a c00022a = new c00022a(p1);
					c0003b5.m000b16("padding-left", c00022a.p000171, p2);
					c0003b5.m000b16("padding-right", c00022a.p000173, p2);
					c0003b5.m000b16("padding-top", c00022a.p000172, p2);
					c0003b5.m000b16("padding-bottom", c00022a.p000174, p2);
					return;
				}
				if (c0001c3.m000666(p0, "padding-left"))
				{
					if (p1.p0001ea)
					{
						p2.LeftPadding = p1.m000031(enum0002be.f000ec5);
						return;
					}
				}
				else if (c0001c3.m000666(p0, "padding-right"))
				{
					if (p1.p0001ea)
					{
						p2.RightPadding = p1.m000031(enum0002be.f000ec5);
						return;
					}
				}
				else if (c0001c3.m000666(p0, "padding-top"))
				{
					if (p1.p0001ea)
					{
						p2.TopPadding = p1.m000031(enum0002be.f000ec5);
						return;
					}
				}
				else if (c0001c3.m000666(p0, "padding-bottom") && p1.p0001ea)
				{
					p2.BottomPadding = p1.m000031(enum0002be.f000ec5);
				}
			}
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x000C9500 File Offset: 0x000C7700
		internal static string m000b17(RowFormat p0)
		{
			c0002a7 c0002a = new c0002a7();
			c0003b5.m000b1c(p0.TopPadding, p0.RightPadding, p0.BottomPadding, p0.LeftPadding, c0002a);
			if (p0.HeightRule != HeightRule.Auto)
			{
				c0002a.m0008a7("height", p0.Height, enum0002be.f000ec5);
			}
			return c0002a.m0008a9(false);
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x000C9554 File Offset: 0x000C7754
		internal static void m000b18(string p0, Table p1)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			c0002a7 c0002a = new c0002a7(p0);
			for (int i = 0; i < c0002a.Count; i++)
			{
				c0002c3 p2 = c0002a.get_p000013(i);
				string p3 = c0002a.m00006c(i);
				c0001b8 p4;
				if (c0001c3.m000666(p3, "width") && c0003b5.m000b1b(p2, out p4))
				{
					p1.p000030 = p4;
				}
			}
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x000C95B4 File Offset: 0x000C77B4
		internal static string m000b19(Table p0, double p1)
		{
			c0002a7 c0002a = new c0002a7();
			c0003b5.m000b1a(c0002a, "width", p0.p000030);
			c0002a.m0008a7("margin-left", p1, enum0002be.f000ec5);
			c0002a.m0008a2("border-collapse", "collapse");
			return c0002a.m0008a9(false);
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x000C95FC File Offset: 0x000C77FC
		private static void m000b1a(c0002a7 p0, string p1, c0001b8 p2)
		{
			if (p2.p000105)
			{
				p0.m0008a7(p1, p2.p0004a2, enum0002be.f000ec5);
				return;
			}
			if (p2.p000106)
			{
				p0.m0008a6(p1, p2.p0004a4);
			}
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x000C962C File Offset: 0x000C782C
		private static bool m000b1b(c0002c3 p0, out c0001b8 p1)
		{
			p1 = null;
			switch (p0.p0001e8)
			{
			case enum0002bf.f000ad9:
			case enum0002bf.f000eca:
			{
				double num = p0.m000031(enum0002be.f000ec5);
				if (num >= 0.0)
				{
					p1 = c0001b8.m001085(num);
				}
				return true;
			}
			case enum0002bf.f000ecb:
			{
				double num2 = p0.m00071d();
				if (num2 >= 0.0)
				{
					p1 = c0001b8.m001084(num2);
				}
				return true;
			}
			default:
				return false;
			}
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x000C9698 File Offset: 0x000C7898
		private static void m000b1c(double p0, double p1, double p2, double p3, c0002a7 p4)
		{
			bool flag = p0 != 0.0;
			bool flag2 = p1 != 0.0;
			bool flag3 = p2 != 0.0;
			bool flag4 = p3 != 0.0;
			if (flag && flag2 && flag3 && flag4)
			{
				p4.m0008a5("padding", p0, p1, p2, p3, enum0002be.f000ec5);
				return;
			}
			if (flag)
			{
				p4.m0008a7("padding-top", p0, enum0002be.f000ec5);
			}
			if (flag2)
			{
				p4.m0008a7("padding-right", p1, enum0002be.f000ec5);
			}
			if (flag3)
			{
				p4.m0008a7("padding-bottom", p2, enum0002be.f000ec5);
			}
			if (flag4)
			{
				p4.m0008a7("padding-left", p3, enum0002be.f000ec5);
			}
		}
	}
}
