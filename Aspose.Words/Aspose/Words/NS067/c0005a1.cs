using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000521 RID: 1313
	internal class c0005a1
	{
		// Token: 0x060031D1 RID: 12753 RVA: 0x001168F0 File Offset: 0x00114AF0
		internal static void m000f82(c0005a0 p0)
		{
			p0.p0003ee = int.MinValue;
			p0.p0000b3 = int.MinValue;
			if (c0005a1.m000f85(p0))
			{
				c0005a1.m000f84(p0);
				return;
			}
			c0005a1.m000f83(p0);
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x00116920 File Offset: 0x00114B20
		internal static void m000f83(c0005a0 p0)
		{
			c0005a1.m000f86(p0);
			c0005a1.m000f87(p0);
			c0005a1.m000f8e(p0);
			c0005a1.m000f8f(p0);
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x0011693C File Offset: 0x00114B3C
		internal static void m000f84(c0005a0 p0)
		{
			c0005a0 p00041e = (p0.p000212.f001a3b as c00059f).p00041e;
			p0.p0003ed = int.MinValue;
			p0.p0003ee = int.MinValue;
			p0.p0000e9 = int.MinValue;
			p0.p0000b3 = p00041e.p0000b3;
			p0.p00023e = p00041e.p00023e;
			p0.p000428 = p00041e.p000428;
			p0.p000429 = p00041e.p000429;
			p0.p0003ef = p00041e.p0003ef;
			c0005a1.m000f8e(p0);
			c0005a1.m000f8f(p0);
		}

		// Token: 0x060031D4 RID: 12756 RVA: 0x001169C8 File Offset: 0x00114BC8
		internal static bool m000f85(c0005a0 p0)
		{
			if (p0.p0003fb == null || p0.p000212 == null || p0.f001a2f == null)
			{
				return false;
			}
			c00057a p00042f = p0.p00042f;
			c00057a c00057a = c0005a1.m000f92(p0.p0003fb, p0.p0003fb, p0.p0003fc.p0003e8, true, false);
			return p00042f == c00057a && p00042f.p000238.p0001f3 && p0.p0003fb.p00020b != null && !(21537 != p0.p0003fb.p00020b.p000238) && p0.p000212.f001a3b != null;
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x00116A70 File Offset: 0x00114C70
		internal static void m000f86(c0005a0 p0)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			c00057a c00057a = null;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			for (c00057a c00057a2 = p0.p0003fb; c00057a2 != null; c00057a2 = c00057a2.p0003e8)
			{
				if (9217 == c00057a2.p000238)
				{
					num3++;
					num2++;
					num6 = Math.Max(num6, c00057a2.p000460);
					num7 = Math.Max(num7, c00057a2.p000461);
				}
				else if (c0005a1.m000f91(c00057a2))
				{
					num3++;
					num++;
					num4 = Math.Max(num4, c00057a2.p000460);
					num5 = Math.Max(num5, c00057a2.p000461);
				}
				else if (c00057a2.p00065a == enum00058c.f0000e3)
				{
					num3++;
					c00057a = c00057a2;
				}
				if (c00057a2.p0003ea)
				{
					break;
				}
			}
			if (0 < num2)
			{
				p0.p000428 = Math.Max(num6, num4);
				p0.p000429 = Math.Max(num7, num5);
				p0.p00042a = num6 + num7;
				return;
			}
			if (num == 0)
			{
				p0.p000428 = c00057a.p000460;
				p0.p000429 = c00057a.p000461;
				p0.p00042a = p0.p000428 + p0.p000429;
				return;
			}
			if (num3 == num)
			{
				p0.p000428 = num4;
				p0.p000429 = num5;
				p0.p00042a = 0;
				return;
			}
			p0.p00042a = c00057a.p00022b.p000691.f00109f;
			p0.p000428 = Math.Max(num4, p0.p00042a - num5);
			p0.p000429 = num5;
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x00116BEC File Offset: 0x00114DEC
		internal static void m000f87(c0005a0 p0)
		{
			c00058e p00022b = p0.p000212.p00022b;
			int p = p0.p000308;
			switch (p00022b.p0005d6)
			{
			case LineSpacingRule.AtLeast:
				p0.p0000b3 = Math.Max(p00022b.p00013f, p);
				p0.p00023e = p0.p0000b3 - p0.p000429;
				break;
			case LineSpacingRule.Exactly:
				p0.p0000b3 = p00022b.p00013f;
				p0.p00023e = (int)((float)p0.p0000b3 * 0.8f);
				break;
			case LineSpacingRule.Multiple:
			{
				float p00031c = p00022b.p00031c;
				p0.p0000b3 = p + (int)((float)p0.p00042a * p00031c) - p0.p00042a;
				if (p00031c >= 1f)
				{
					p0.p00023e = p0.p000428;
				}
				else
				{
					p0.p00023e = (int)((float)p0.p0000b3 * 0.8f);
				}
				break;
			}
			default:
				p0.p0000b3 = 0;
				p0.p00023e = 0;
				break;
			}
			if (21577 == p0.p0003fb.p000238 && p0.p0003eb && p0.p000212.f001a3b != null && enum000582.f000f2c == p0.p000212.f001a3b.p0003fa)
			{
				p0.p000429 = 0;
				p0.p000428 = 0;
				p0.p0000b3 = 0;
				p0.p00023e = 0;
				p0.p0003ef = 0;
			}
			else
			{
				if (LineSpacingRule.Exactly == p00022b.p0005d6)
				{
					p0.p0003ef = p00022b.p00013f;
				}
				else if (p00022b.p0005d6 == LineSpacingRule.AtLeast)
				{
					p0.p0003ef = Math.Max(p00022b.p00013f, p);
				}
				else
				{
					p0.p0003ef = p;
				}
				if (!p0.p000426)
				{
					p0.p0003ef += Math.Max(p0.p000212.p00022b.p000452.get_p000013(BorderType.Bottom).p0000e9, p0.p000212.p00022b.p000452.get_p000013(BorderType.Horizontal).p0000e9);
				}
				int num;
				int num2;
				c0005a1.m000f88(p0, out num, out num2);
				p0.p0000b3 += num2 + num;
				p0.p00023e += num2;
			}
			p0.p0000b3 += p0.p00021f.p0000e9 + ((0 < p0.p000220.p0000e9) ? p0.p00042c : 0);
			p0.p00023e += p0.p00021f.p0000e9;
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x00116E38 File Offset: 0x00115038
		internal static void m000f88(c0005a0 p0, out int p1, out int p2)
		{
			c00058e p00022b = p0.p000212.p00022b;
			c00058e c00058e = (p0.p000212.f001a3b != null) ? (p0.p000212.f001a3b.p00022b as c00058e) : null;
			bool flag = c00058f.m0013d6(p0.p000212);
			if (c0005a1.m000f8a(p0) || (c00058e != null && p00022b.p00067d && c00058e.p00067e == p00022b.p00067e))
			{
				p2 = 0;
			}
			else if (flag && c00058e != null)
			{
				p2 = Math.Max(0, c0005a1.m000f89(p00022b.p0005d7, flag) - c0005a1.m000f89(c00058e.p0005d9, flag));
			}
			else
			{
				p2 = c0005a1.m000f89(p00022b.p0005d7, flag);
			}
			c00058e c00058e2 = (p0.p000212.f001725 != null) ? (p0.p000212.f001725.p00022b as c00058e) : null;
			if (c0005a1.m000f8b(p0) || (c00058e2 != null && p00022b.p00067d && c00058e2.p00067e == p00022b.p00067e))
			{
				p1 = 0;
				return;
			}
			p1 = c0005a1.m000f89(p00022b.p0005d9, flag);
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x00116F3C File Offset: 0x0011513C
		private static int m000f89(int p0, bool p1)
		{
			if (0 <= p0)
			{
				return p0;
			}
			if (p1)
			{
				return c0005a1.f001a94;
			}
			return c0005a1.f001a95;
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x00116F54 File Offset: 0x00115154
		private static bool m000f8a(c0005a0 p0)
		{
			if (!p0.p000432)
			{
				return true;
			}
			bool flag = 0 > p0.p000212.p00022b.p0005d7;
			if (enum000580.f000f2e == p0.f001a2f.p0003e7)
			{
				return p0.p0003e9 && flag;
			}
			if (StoryType.MainText != p0.p0003f8.p000403)
			{
				return false;
			}
			if (p0.p000212.p00022b.p00057d)
			{
				return false;
			}
			if (!p0.p0003e9)
			{
				return false;
			}
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			return c0005d.p00047d && (!c0005d.p0003eb || flag);
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x00116FEC File Offset: 0x001151EC
		private static bool m000f8b(c0005a0 p0)
		{
			if (!p0.p0003ec)
			{
				return true;
			}
			if (0 > p0.p000212.p00022b.p0005d9)
			{
				c0005d4 c0005d = p0.f001a2f as c0005d4;
				return c0005d == null && p0.p00042f.p000238 == 21577;
			}
			return false;
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x00117044 File Offset: 0x00115244
		internal static void m000f8c(c0005a0 p0)
		{
			if (0 > p0.p000212.p00022b.p0005d7 && (p0.p0003eb || p0.p0003ec))
			{
				c0005a1.m000f87(p0);
				c0005a1.m000f8f(p0);
			}
			if (c0005a1.m000f85(p0))
			{
				c0005a0 c0005a = p0.m000f7d();
				p0.p0003ee = c0005a.p0003ee;
				return;
			}
			c00057e c00057e = p0.m000f2a();
			if (c00057e != null)
			{
				p0.p0003ee = c00057e.p0003ee + c00057e.p0003f0;
				return;
			}
			p0.p0003ee = p0.f001a2f.p000400;
			c0005d4 c0005d = p0.f001a2f as c0005d4;
			if (c0005d != null && !c0005d.p000476 && p0.p0003e9 && c0005d.p00047d)
			{
				int num;
				int num2;
				c0005a1.m000f88(p0, out num, out num2);
				if (0 < num2)
				{
					p0.p0003ee = p0.p000428 - p0.p00023e;
				}
			}
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x00117114 File Offset: 0x00115314
		internal static void m000f8d(c0005a0 p0)
		{
			if (c0005a1.m000f85(p0))
			{
				c0005a0 c0005a = p0.m000f7d();
				p0.p0003ed = c0005a.p0003fc.p000173 + c0005a.p0003ed;
				return;
			}
			if (21595 == p0.p0003fc.p000238 || 21586 == p0.p0003fc.p000238)
			{
				p0.p0003ed = p0.f001a2f.p0003ff;
				p0.p0003fb.p0003ed = 0;
				return;
			}
			c00058e p00022b = p0.p000212.p00022b;
			if (p0.p000432)
			{
				p0.p0003ed = ((0 < p00022b.p0005d4) ? p00022b.p0005d4 : 0);
			}
			else if (!p0.p000426)
			{
				p0.p0003ed = ((0 > p00022b.p0005d4) ? (-p00022b.p0005d4) : 0);
			}
			else
			{
				p0.p0003ed = 0;
			}
			p0.p0003ed += p00022b.p0005d3 + p0.f001a2f.p0003ff;
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x00117218 File Offset: 0x00115418
		internal static void m000f8e(c0005a0 p0)
		{
			c00057a c00057a = p0.p0003fb;
			int p0003ed = 0;
			while (c00057a != null)
			{
				c00057a.p0003ed = p0003ed;
				p0003ed = ((25604 == c00057a.p000238 && c00057a.p00027b.p000326 != WrapType.Inline) ? c00057a.p0003ed : c00057a.p000173);
				c00057a = c00057a.p000660;
			}
			c00057a p00042f = p0.p00042f;
			if (p00042f.p000238.p0001f3 || 21788 == p00042f.p000238 || 21779 == p00042f.p000238)
			{
				p00042f.p0000e9 = int.MinValue;
				p00042f.p000239 = p00042f.p000288.p0000e9 - p00042f.p0003ed;
			}
			c0005a2.m000f94(p0);
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x001172E4 File Offset: 0x001154E4
		internal static void m000f8f(c0005a0 p0)
		{
			if (c0005a1.m000f85(p0))
			{
				c0005a0 c0005a = p0.m000f7d();
				p0.p00023e = c0005a.p00023e;
				p0.p000428 = c0005a.p000428;
				p0.p000429 = c0005a.p000429;
				p0.p0000b3 = c0005a.p0000b3;
			}
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x00117330 File Offset: 0x00115530
		internal static bool m000f90(c00058a p0)
		{
			return p0.p0001f3 || 21779 == p0 || 21788 == p0;
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x00117360 File Offset: 0x00115560
		internal static bool m000f91(c00057a p0)
		{
			return p0.p000238 == 25604 && p0.p00027b.p000326 == WrapType.Inline;
		}

		// Token: 0x060031E1 RID: 12769 RVA: 0x0011738C File Offset: 0x0011558C
		internal static c00057a m000f92(c00057a p0, c00057a p1, c00057a p2, bool p3, bool p4)
		{
			while (p0 != null)
			{
				if (p4 && p0.p00065a != enum00058c.f0000e3)
				{
					p0.m0013b9(enum00059e.f001a37);
				}
				if (0 != p0.p000238 && (25604 != p0.p000238 || p0.p00027b.p000326 == WrapType.Inline))
				{
					break;
				}
				if (p3)
				{
					p0 = p0.p0003e8;
					if (p2 == p0)
					{
						return null;
					}
				}
				else
				{
					if (p1 == p0)
					{
						return null;
					}
					p0 = p0.p00020b;
				}
			}
			return p0;
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x00117410 File Offset: 0x00115610
		internal static bool m000f93(c0005a0 p0)
		{
			for (c00057a c00057a = p0.p0003fc; c00057a != null; c00057a = (c00057a)c00057a.m000f2a())
			{
				if (c00057a.p000460 > p0.p00023e || c00057a.p000461 > p0.p0000b3 - p0.p00023e)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400264D RID: 9805
		private const float f001a93 = 0.8f;

		// Token: 0x0400264E RID: 9806
		internal static readonly int f001a94 = c000603.m00109a(14f);

		// Token: 0x0400264F RID: 9807
		internal static readonly int f001a95 = c000603.m00109a(5f);
	}
}
