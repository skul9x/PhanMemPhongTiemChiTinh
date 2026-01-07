using System;
using System.Drawing;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000550 RID: 1360
	internal class c0005d2
	{
		// Token: 0x0600344C RID: 13388 RVA: 0x0011FED0 File Offset: 0x0011E0D0
		private c0005d2()
		{
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x0011FED8 File Offset: 0x0011E0D8
		internal static int m000fed(c0005c1 p0)
		{
			if (!p0.p0003eb)
			{
				return p0.p00020b.p000173;
			}
			return 0;
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x0011FEF0 File Offset: 0x0011E0F0
		internal static int m000f63(c0005c1 p0)
		{
			if (p0.p0003e8 == null)
			{
				return ((c0005a0)p0.f001a3d.p0003fb).p0003fb.p0000e9 + c0005d2.m00100b(p0);
			}
			int num = 0;
			int num2 = p0.m000fcd();
			int[] p = p0.p000212.p000212.p000464;
			int p00034e = p0.p00022b.p00034e;
			int num3 = 0;
			while (num3 < p00034e && num2 + num3 < p.Length)
			{
				num += p[num2 + num3];
				num3++;
			}
			return num;
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x0011FF70 File Offset: 0x0011E170
		internal static int m00100b(c0005c1 p0)
		{
			if (!p0.p0003ec)
			{
				return Math.Max(p0.p00022b.p00066d, c0005d2.m001011(p0, BorderType.Left) / 2);
			}
			if (p0.p00020b != null)
			{
				return c0005d2.m001011(p0.p00020b, BorderType.Right) / 2;
			}
			return 0;
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x0011FFAC File Offset: 0x0011E1AC
		internal static int m00100c(c0005c1 p0)
		{
			return p0.p000212.p000460;
		}

		// Token: 0x06003451 RID: 13393 RVA: 0x0011FFBC File Offset: 0x0011E1BC
		internal static int m00100d(c0005c1 p0)
		{
			if (p0.p0003ec)
			{
				return 0;
			}
			return Math.Max(p0.p00022b.p00066f, c0005d2.m001011(p0, BorderType.Right) / 2);
		}

		// Token: 0x06003452 RID: 13394 RVA: 0x0011FFE4 File Offset: 0x0011E1E4
		internal static int m00100e(c0005c1 p0)
		{
			return p0.p000212.p000461;
		}

		// Token: 0x06003453 RID: 13395 RVA: 0x0011FFF4 File Offset: 0x0011E1F4
		internal static int m00100f(c0005cd p0, bool p1)
		{
			if (p0.p00046c || p0.p00003f)
			{
				return 0;
			}
			if (p1)
			{
				return p0.f001a3f.p0003f0;
			}
			int num = 0;
			c00057e c00057e = p0.f001a3f;
			while (c00057e != null && !c00057e.p0003f7)
			{
				num += c00057e.p0003f0;
				c00057e = c00057e.m000f29();
			}
			return num;
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x0012004C File Offset: 0x0011E24C
		internal static int m001010(c0005cd p0, bool p1, bool p2)
		{
			c0005c3 p3 = p0.p000212.p000212;
			HeightRule p4 = p3.p00022b.p000674;
			if (p4 == HeightRule.Exactly)
			{
				return p3.p00022b.p0000b3 + p3.p000461;
			}
			int num = 0;
			if (!p0.p00003f && !p0.p00046c && (p0.p000212.p00045f == enum0005c2.f0000e3 || p2))
			{
				if (p0.f001a3f is c0005a0)
				{
					num = p0.f001a3f.p0003f0;
				}
				else
				{
					c0005ce c0005ce = (c0005ce)p0.f001a3f;
					num = (p1 ? c0005ce.p000473 : c0005ce.p000472);
				}
			}
			num += p3.p000460;
			if (!p1 || p3.p00022b.p000674 != HeightRule.AtLeast)
			{
				num = Math.Max(num, p3.p00022b.p0000b3);
			}
			return num + p3.p000461;
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x00120118 File Offset: 0x0011E318
		internal static int m001011(c0005c1 p0, BorderType p1)
		{
			if (p0.p0003ec && BorderType.Left != p1)
			{
				return 0;
			}
			c00057b p00022b = p0.p00022b;
			if (p00022b.p000452 != null && p00022b.p000452.get_p000013(p1) != null)
			{
				return p00022b.p000452.get_p000013(p1).p0000e9;
			}
			return 0;
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x00120164 File Offset: 0x0011E364
		internal static RectangleF m000f80(c0005cd p0)
		{
			int num = c0005d2.m001011(p0.p000212, BorderType.Left) / 2;
			int num2 = c0005d2.m001011(p0.p000212, BorderType.Top);
			Rectangle p = new Rectangle(num, num2, p0.p0000e9 - num - c0005d2.m001011(p0.p000212, BorderType.Right) / 2, c0005d2.m001014(p0) - num2);
			return c000603.m00109b(p);
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x001201BC File Offset: 0x0011E3BC
		internal static RectangleF m001012(c0005cd p0)
		{
			return c000603.m00109b(new Rectangle(0, 0, p0.p0000e9, c0005d2.m001013(p0)));
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x001201D8 File Offset: 0x0011E3D8
		internal static int m001013(c0005cd p0)
		{
			return p0.p000288.p0003ef - p0.p000212.p000212.p000462;
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x001201F8 File Offset: 0x0011E3F8
		internal static int m001014(c0005cd p0)
		{
			if (p0.p000212.p00045f != enum0005c2.f001ac2)
			{
				return c0005d2.m001013(p0);
			}
			c0005c1 c0005c = c0005d0.m001002(p0.p000212, p0.p000288.p000212);
			int num = 0;
			for (c0005ce c0005ce = p0.p000288; c0005ce != null; c0005ce = (c0005ce.m000f29() as c0005ce))
			{
				if (c0005c.p000212 != c0005ce.p000212)
				{
					c0005c = c0005c.p00045e;
				}
				if (c0005c == null || c0005ce.p0003f7)
				{
					break;
				}
				num += c0005d3.m001013(c0005ce, true);
			}
			return num;
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x00120278 File Offset: 0x0011E478
		internal static int m001015(c0005cd p0)
		{
			return c0005d2.m001016(p0, (p0.p000212.p00045f == enum0005c2.f001ac2) ? c0005d2.m001018(p0.p000212).p000212 : null);
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x001202A4 File Offset: 0x0011E4A4
		internal static int m001016(c0005cd p0, c0005c3 p1)
		{
			c0005c3 p2 = p0.p000212.p000212;
			int num = p2.p000460;
			num += c0005d2.m001017(p0, p2);
			return num + ((p1 != null) ? p1.p000461 : p2.p000461);
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x001202E4 File Offset: 0x0011E4E4
		internal static int m001017(c00057e p0, c0005c3 p1)
		{
			int result;
			switch (p1.p00022b.p000674)
			{
			case HeightRule.AtLeast:
				result = Math.Max(p1.p00022b.p0000b3, p0.p000308);
				break;
			case HeightRule.Exactly:
				result = p1.p00022b.p0000b3 - p1.p000460;
				break;
			default:
				result = p0.p000308;
				break;
			}
			return result;
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x00120344 File Offset: 0x0011E544
		internal static c0005c1 m001018(c0005c1 p0)
		{
			while (p0.p00045e != null)
			{
				p0 = p0.p00045e;
			}
			return p0;
		}
	}
}
