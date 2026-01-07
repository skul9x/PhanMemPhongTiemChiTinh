using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS042;

namespace Aspose.Words.NS047
{
	// Token: 0x02000402 RID: 1026
	internal class c0003b3
	{
		// Token: 0x060024A4 RID: 9380 RVA: 0x000C7C2C File Offset: 0x000C5E2C
		private c0003b3()
		{
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x000C7CF8 File Offset: 0x000C5EF8
		internal static void m000af6(string p0, c0002c3 p1, BorderCollection p2)
		{
			c0003b3.m000af6(p0, p1, p2.Left, p2.Right, p2.Top, p2.Bottom);
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000C7D1C File Offset: 0x000C5F1C
		internal static void m000af6(string p0, c0002c3 p1, Border p2, Border p3, Border p4, Border p5)
		{
			if (c0001c3.m000666(p0, "border"))
			{
				c0003b3.m000af7(p1, p2, p3, p4, p5);
				return;
			}
			if (c0001c3.m000666(p0, "border-style"))
			{
				c0003b3.m000af8(p1, p2, p3, p4, p5);
				return;
			}
			if (c0001c3.m000666(p0, "border-width"))
			{
				c0003b3.m000af9(p1, p2, p3, p4, p5);
				return;
			}
			if (c0001c3.m000666(p0, "border-color"))
			{
				c0003b3.m000afb(p1, p2, p3, p4, p5);
				return;
			}
			if (c0001c3.m000666(p0, "border-left"))
			{
				c0003b3.m000af7(p1, p2, null, null, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-right"))
			{
				c0003b3.m000af7(p1, null, p3, null, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-top"))
			{
				c0003b3.m000af7(p1, null, null, p4, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-bottom"))
			{
				c0003b3.m000af7(p1, null, null, null, p5);
				return;
			}
			if (c0001c3.m000666(p0, "border-left-style"))
			{
				c0003b3.m000af8(p1, p2, null, null, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-left-width"))
			{
				c0003b3.m000af9(p1, p2, null, null, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-left-color"))
			{
				c0003b3.m000afb(p1, p2, null, null, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-right-style"))
			{
				c0003b3.m000af8(p1, null, p3, null, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-right-width"))
			{
				c0003b3.m000af9(p1, null, p3, null, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-right-color"))
			{
				c0003b3.m000afb(p1, null, p3, null, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-top-style"))
			{
				c0003b3.m000af8(p1, null, null, p4, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-top-width"))
			{
				c0003b3.m000af9(p1, null, null, p4, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-top-color"))
			{
				c0003b3.m000afb(p1, null, null, p4, null);
				return;
			}
			if (c0001c3.m000666(p0, "border-bottom-style"))
			{
				c0003b3.m000af8(p1, null, null, null, p5);
				return;
			}
			if (c0001c3.m000666(p0, "border-bottom-width"))
			{
				c0003b3.m000af9(p1, null, null, null, p5);
				return;
			}
			if (c0001c3.m000666(p0, "border-bottom-color"))
			{
				c0003b3.m000afb(p1, null, null, null, p5);
			}
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000C7F28 File Offset: 0x000C6128
		private static void m000af7(c0002c3 p0, Border p1, Border p2, Border p3, Border p4)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f000b62)
			{
				c0002c2 c0002c = p0.m0008dc();
				using (IEnumerator enumerator = c0002c.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						c0002c3 p5 = (c0002c3)obj;
						c0003b3.m000af7(p5, p1, p2, p3, p4);
					}
					return;
				}
			}
			if (c0003b3.m000af8(p0, p1, p2, p3, p4))
			{
				return;
			}
			if (c0003b3.m000af9(p0, p1, p2, p3, p4))
			{
				return;
			}
			if (c0003b3.m000afb(p0, p1, p2, p3, p4))
			{
			}
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000C7FC0 File Offset: 0x000C61C0
		private static bool m000af8(c0002c3 p0, Border p1, Border p2, Border p3, Border p4)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f000b62)
			{
				c00022a c00022a = new c00022a(p0);
				c0003b3.m000af8(c00022a.p000171, p1, null, null, null);
				c0003b3.m000af8(c00022a.p000173, null, p2, null, null);
				c0003b3.m000af8(c00022a.p000172, null, null, p3, null);
				c0003b3.m000af8(c00022a.p000174, null, null, null, p4);
				return true;
			}
			LineStyle lineStyle;
			if (c0003b3.m000aff(p0.m000017(), out lineStyle))
			{
				if (p1 != null)
				{
					p1.LineStyle = lineStyle;
				}
				if (p2 != null)
				{
					p2.LineStyle = lineStyle;
				}
				if (p3 != null)
				{
					p3.LineStyle = lineStyle;
				}
				if (p4 != null)
				{
					p4.LineStyle = lineStyle;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000C8064 File Offset: 0x000C6264
		private static bool m000af9(c0002c3 p0, Border p1, Border p2, Border p3, Border p4)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f000b62)
			{
				c00022a c00022a = new c00022a(p0);
				c0003b3.m000af9(c00022a.p000171, p1, null, null, null);
				c0003b3.m000af9(c00022a.p000173, null, p2, null, null);
				c0003b3.m000af9(c00022a.p000172, null, null, p3, null);
				c0003b3.m000af9(c00022a.p000174, null, null, null, p4);
				return true;
			}
			double p5;
			if (c0003b3.m000afa(p0, out p5))
			{
				if (p1 != null)
				{
					p1.m000bc8(p5);
				}
				if (p2 != null)
				{
					p2.m000bc8(p5);
				}
				if (p3 != null)
				{
					p3.m000bc8(p5);
				}
				if (p4 != null)
				{
					p4.m000bc8(p5);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000C8104 File Offset: 0x000C6304
		private static bool m000afa(c0002c3 p0, out double p1)
		{
			p1 = 0.0;
			switch (p0.p0001e8)
			{
			case enum0002bf.f000ec8:
			case enum0002bf.f000ec9:
			{
				string p2 = p0.m000017();
				if (c0001c3.m000666(p2, "thin"))
				{
					p1 = 1.5;
					return true;
				}
				if (c0001c3.m000666(p2, "medium"))
				{
					p1 = 3.0;
					return true;
				}
				if (c0001c3.m000666(p2, "thick"))
				{
					p1 = 4.5;
					return true;
				}
				return false;
			}
			case enum0002bf.f000ad9:
			case enum0002bf.f000eca:
				p1 = p0.m000031(enum0002be.f000ec5);
				return true;
			}
			return false;
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000C81A8 File Offset: 0x000C63A8
		private static bool m000afb(c0002c3 p0, Border p1, Border p2, Border p3, Border p4)
		{
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f000b62)
			{
				c00022a c00022a = new c00022a(p0);
				c0003b3.m000afb(c00022a.p000171, p1, null, null, null);
				c0003b3.m000afb(c00022a.p000173, null, p2, null, null);
				c0003b3.m000afb(c00022a.p000172, null, null, p3, null);
				c0003b3.m000afb(c00022a.p000174, null, null, null, p4);
				return true;
			}
			Color color;
			if (c0003b3.m000afc(p0, out color))
			{
				if (p1 != null)
				{
					p1.Color = color;
				}
				if (p2 != null)
				{
					p2.Color = color;
				}
				if (p3 != null)
				{
					p3.Color = color;
				}
				if (p4 != null)
				{
					p4.Color = color;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000C8248 File Offset: 0x000C6448
		private static bool m000afc(c0002c3 p0, out Color p1)
		{
			p1 = Color.Black;
			enum0002bf p0001e = p0.p0001e8;
			if (p0001e == enum0002bf.f0008dd)
			{
				p1 = p0.m0008de();
				return true;
			}
			return false;
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x000C827C File Offset: 0x000C647C
		internal static string m000afd(BorderCollection p0, bool p1, bool p2)
		{
			c0002a7 c0002a = new c0002a7();
			c0003b3.m000afd(p0, p1, p2, c0002a);
			return c0002a.m0008a9(false);
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000C82A0 File Offset: 0x000C64A0
		internal static void m000afd(BorderCollection p0, bool p1, bool p2, c0002a7 p3)
		{
			if (p0.p000235)
			{
				c0003b3.m000afd(p0.Top, p0.Left, p0.Bottom, p0.Right, p1, p3);
				return;
			}
			if (p2)
			{
				p3.m0008a2("border", "none");
			}
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000C82E0 File Offset: 0x000C64E0
		internal static void m000afd(Border p0, Border p1, Border p2, Border p3, bool p4, c0002a7 p5)
		{
			c0003b3.m000afe(p0, BorderType.Top, p4, p5);
			c0003b3.m000afe(p1, BorderType.Left, p4, p5);
			c0003b3.m000afe(p2, BorderType.Bottom, p4, p5);
			c0003b3.m000afe(p3, BorderType.Right, p4, p5);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000C8310 File Offset: 0x000C6510
		internal static void m000afe(Border p0, BorderType p1, bool p2, c0002a7 p3)
		{
			if (p0 == null)
			{
				return;
			}
			if (!p0.IsVisible)
			{
				return;
			}
			p3.m0008a2(c0003b3.f001474[(int)p1], c0003b3.m000b00(p0.LineStyle));
			p3.m0008a7(c0003b3.f001475[(int)p1], (double)p0.p0000e6, enum0002be.f000ec5);
			p3.m0008a8(c0003b3.f001476[(int)p1], p0.Color);
			if (p2 && p0.DistanceFromText > 0.0)
			{
				p3.m0008a7(c0003b3.f001477[(int)p1], p0.DistanceFromText, enum0002be.f000ec5);
			}
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000C8394 File Offset: 0x000C6594
		internal static void m000afe(Border p0, c0002a7 p1)
		{
			if (!p0.IsVisible)
			{
				return;
			}
			p1.m0008a2("border-style", c0003b3.m000b00(p0.LineStyle));
			p1.m0008a7("border-width", (double)p0.p0000e6, enum0002be.f000ec5);
			p1.m0008a8("border-color", p0.Color);
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000C83E4 File Offset: 0x000C65E4
		private static bool m000aff(string p0, out LineStyle p1)
		{
			p1 = LineStyle.Single;
			if (c0001c3.m000666(p0, "none"))
			{
				p1 = LineStyle.None;
				return true;
			}
			if (c0001c3.m000666(p0, "hidden"))
			{
				p1 = LineStyle.None;
				return true;
			}
			if (c0001c3.m000666(p0, "dotted"))
			{
				p1 = LineStyle.Dot;
				return true;
			}
			if (c0001c3.m000666(p0, "dashed"))
			{
				p1 = LineStyle.DashSmallGap;
				return true;
			}
			if (c0001c3.m000666(p0, "solid"))
			{
				p1 = LineStyle.Single;
				return true;
			}
			if (c0001c3.m000666(p0, "double"))
			{
				p1 = LineStyle.Double;
				return true;
			}
			if (c0001c3.m000666(p0, "groove"))
			{
				p1 = LineStyle.Emboss3D;
				return true;
			}
			if (c0001c3.m000666(p0, "ridge"))
			{
				p1 = LineStyle.Engrave3D;
				return true;
			}
			if (c0001c3.m000666(p0, "inset"))
			{
				p1 = LineStyle.Single;
				return true;
			}
			if (c0001c3.m000666(p0, "outset"))
			{
				p1 = LineStyle.Single;
				return true;
			}
			return false;
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x000C84AC File Offset: 0x000C66AC
		private static string m000b00(LineStyle p0)
		{
			switch (p0)
			{
			case LineStyle.None:
				return "none";
			case LineStyle.Single:
			case LineStyle.Thick:
			case LineStyle.Hairline:
				return "solid";
			case LineStyle.Double:
			case LineStyle.DoubleWave:
				return "double";
			case LineStyle.Dot:
			case LineStyle.DotDash:
			case LineStyle.DotDotDash:
				return "dotted";
			case LineStyle.DashLargeGap:
			case LineStyle.DashSmallGap:
			case LineStyle.DashDotStroker:
				return "dashed";
			case LineStyle.Triple:
				return "double";
			case LineStyle.ThinThickSmallGap:
			case LineStyle.ThickThinSmallGap:
			case LineStyle.ThinThickThinSmallGap:
			case LineStyle.ThinThickMediumGap:
			case LineStyle.ThickThinMediumGap:
			case LineStyle.ThinThickThinMediumGap:
			case LineStyle.ThinThickLargeGap:
			case LineStyle.ThickThinLargeGap:
			case LineStyle.ThinThickThinLargeGap:
				return "solid";
			case LineStyle.Wave:
				return "solid";
			case LineStyle.Emboss3D:
				return "groove";
			case LineStyle.Engrave3D:
				return "ridge";
			}
			return "solid";
		}

		// Token: 0x04001EF6 RID: 7926
		private static readonly string[] f001474 = new string[]
		{
			"border-bottom-style",
			"border-left-style",
			"border-right-style",
			"border-top-style"
		};

		// Token: 0x04001EF7 RID: 7927
		private static readonly string[] f001475 = new string[]
		{
			"border-bottom-width",
			"border-left-width",
			"border-right-width",
			"border-top-width"
		};

		// Token: 0x04001EF8 RID: 7928
		private static readonly string[] f001476 = new string[]
		{
			"border-bottom-color",
			"border-left-color",
			"border-right-color",
			"border-top-color"
		};

		// Token: 0x04001EF9 RID: 7929
		private static readonly string[] f001477 = new string[]
		{
			"padding-bottom",
			"padding-left",
			"padding-right",
			"padding-top"
		};
	}
}
