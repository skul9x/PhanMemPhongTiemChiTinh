using System;
using Aspose.Words.Tables;

namespace Aspose.Words.NS067
{
	// Token: 0x02000551 RID: 1361
	internal class c0005d3
	{
		// Token: 0x0600345E RID: 13406 RVA: 0x0012035C File Offset: 0x0011E55C
		private c0005d3()
		{
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x00120364 File Offset: 0x0011E564
		internal static int m000fed(c0005ce p0)
		{
			c00057c p00022b = p0.p000212.p00022b;
			if (!p0.p0003eb)
			{
				return p0.p00020b.p0003ed;
			}
			if (!p0.p000212.p0003eb)
			{
				c0005ce c0005ce = p0.p000212.p000212.p000438.p0003fb as c0005ce;
				return c0005ce.p0003ed;
			}
			bool flag = enum000582.f000f2b == p0.p000212.p000212.f000a35.p0003fa;
			int num = p0.p0000e9 - p0.p000212.p000439.p0000e9;
			int num3;
			switch (p00022b.p0005cb)
			{
			case RowAlignment.Center:
			{
				int num2 = p0.f001a2f.p0000e9 - p0.f001a2f.p0003ff - p0.f001a2f.p000401;
				num3 = p0.f001a2f.p0003ff + (num2 - num) / 2;
				break;
			}
			case RowAlignment.Right:
				num3 = p0.f001a2f.p0000e9 - num - p0.f001a2f.p000401;
				if (flag)
				{
					num3 += p0.p000212.p000438.p00022b.p00066d;
				}
				break;
			default:
				num3 = p00022b.p0005d3 + p0.f001a2f.p0003ff;
				if (flag)
				{
					num3 -= c0005d2.m00100b(p0.p000212.p000438);
				}
				break;
			}
			return num3;
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x001204B4 File Offset: 0x0011E6B4
		internal static int m001019(c0005ce p0)
		{
			if (p0.p0003e9)
			{
				return p0.f001a2f.p000400;
			}
			c00057e c00057e = p0.m000f2a();
			return c00057e.p0003ee + c00057e.p0003f0;
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x001204EC File Offset: 0x0011E6EC
		internal static int m000f63(c0005c3 p0)
		{
			return p0.p000439.p000173;
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x001204FC File Offset: 0x0011E6FC
		internal static int m00101a(c0005ce p0)
		{
			return p0.p0003ef - (c0005d3.m001020(p0) ? 0 : p0.p000212.p000462);
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x0012051C File Offset: 0x0011E71C
		internal static int m00100f(c0005ce p0, bool p1)
		{
			int num = 0;
			c0005cd c0005cd = p0.p0003fb;
			while (c0005cd != null && !c0005cd.p0003ea)
			{
				if (c0005cd.p000212.p00045f == enum0005c2.f0000e3)
				{
					num = Math.Max(num, c0005cd.p000308);
				}
				c0005cd = (c0005cd)c0005cd.m000f29();
			}
			if (p1)
			{
				num += Math.Max(0, c0005d3.m00101b(p0) - (p0.p000212.p000460 + num));
			}
			return num;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x00120588 File Offset: 0x0011E788
		internal static int m00101b(c0005ce p0)
		{
			int num = 0;
			c0005cd c0005cd = p0.p0003fb;
			while (c0005cd != null && !c0005cd.p00046c)
			{
				if (c0005cd.p000212.p00045f == enum0005c2.f001ac3)
				{
					c0005cd p;
					c0005cd c0005cd2;
					c0005d0.m001006(c0005cd, false, out p, out c0005cd2);
					num = Math.Max(num, c0005cd2.p000288.p0003ee + c0005d2.m001015(p) - p0.p000212.p000462 - p0.p0003ee - p0.p000212.p000460);
				}
				c0005cd = (c0005cd)c0005cd.m000f29();
			}
			return num;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x0012060C File Offset: 0x0011E80C
		internal static int m00101c(c0005ce p0)
		{
			return p0.p0003ef - (p0.p000212.p0003ec ? 0 : p0.p000212.p000462);
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x00120630 File Offset: 0x0011E830
		internal static int m001015(c0005ce p0, bool p1)
		{
			int num = c0005d2.m001017(p0, p0.p000212);
			if (p1 && p0.p000212.p00022b.p000674 != HeightRule.Exactly)
			{
				num += Math.Max(0, c0005d3.m00101b(p0) - num);
			}
			return num + (p0.p000212.p000460 + p0.p000212.p000461);
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x0012068C File Offset: 0x0011E88C
		internal static int m001013(c0005ce p0, bool p1)
		{
			return c0005d3.m001015(p0, p1) - p0.p000212.p000462;
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x001206A4 File Offset: 0x0011E8A4
		internal static int m001010(c0005ce p0, bool p1)
		{
			int num = 0;
			c0005cd c0005cd = p0.p0003fb;
			while (c0005cd != null && !c0005cd.p0003ea)
			{
				num = Math.Max(num, c0005d2.m001010(c0005cd, p1, false));
				c0005cd = (c0005cd)c0005cd.m000f29();
			}
			return num + p0.p000212.p000461;
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x001206F4 File Offset: 0x0011E8F4
		internal static int m00101d(c0005c3 p0)
		{
			int num = 0;
			c0005c1 c0005c = p0.p000438;
			while (c0005c != null && !c0005c.p0003ec)
			{
				num = Math.Max(num, c0005c.p00022b.p00066e + c0005d2.m001011(c0005c, BorderType.Top));
				c0005c = c0005c.p0003e8;
			}
			return num;
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x0012073C File Offset: 0x0011E93C
		internal static int m00101e(c0005c3 p0)
		{
			int num = 0;
			c0005c1 c0005c = p0.p000438;
			if (p0.p0003ec)
			{
				int p = p0.p000462;
				while (c0005c != null)
				{
					if (c0005c.p0003ec)
					{
						break;
					}
					int val = Math.Max(0, c0005c.p00022b.p000670 + c0005d2.m001011(c0005c, BorderType.Bottom) - p);
					num = Math.Max(num, val);
					c0005c = c0005c.p0003e8;
				}
			}
			else
			{
				while (c0005c != null && !c0005c.p0003ec)
				{
					num = Math.Max(num, c0005c.p00022b.p000670);
					c0005c = c0005c.p0003e8;
				}
			}
			return num;
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x001207C0 File Offset: 0x0011E9C0
		internal static int m00101f(c0005c3 p0)
		{
			int num = 0;
			c0005c1 c0005c = p0.p000438;
			while (c0005c != null && !c0005c.p0003ec)
			{
				num = Math.Max(num, c0005d2.m001011(c0005c, BorderType.Bottom));
				c0005c = c0005c.p0003e8;
			}
			return num;
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x001207FC File Offset: 0x0011E9FC
		internal static bool m001020(c0005ce p0)
		{
			return p0.p0003ea || p0.p000212.p0003ec;
		}
	}
}
