using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200055C RID: 1372
	internal class c0005de
	{
		// Token: 0x060034FB RID: 13563 RVA: 0x00122A78 File Offset: 0x00120C78
		internal c0005d4 m001045(c0005d4 p0)
		{
			if (p0.p000482)
			{
				return p0;
			}
			if (!c00058f.m0013d5(p0.p000212) || !p0.p00047b)
			{
				return p0;
			}
			p0.p0000b3 = Math.Min(p0.p000288.p000307 - p0.p0003ee, c0005de.m001049(p0));
			if (p0.m001024() == p0 || c0005de.m00104b(p0.p0003fb) || !p0.p00047c)
			{
				return p0;
			}
			p0.p000482 = true;
			int num;
			int num3;
			do
			{
				num = c0005de.m001049(p0);
				if ((p0.p0003fb.p0003e7 != enum000580.f000f2d && p0.p0003fb.p0003ea) || num == p0.p0003fb.p0003ee + c0005de.m001015(p0.p0003fb))
				{
					goto IL_F3;
				}
				int num2 = c0005de.m00104a(p0);
				if (p0.p0003fb.p0003e7 == enum000580.f000f2d && ((c0005ce)p0.p0003fb).p000473 >= num2)
				{
					goto IL_F3;
				}
				p0 = this.m001046(p0, num2 - 1);
				num3 = c0005de.m001049(p0);
			}
			while (num3 < num);
			p0 = this.m001046(p0, num);
			IL_F3:
			p0.p0000b3 = int.MinValue;
			p0.p0000b3 = Math.Min(c0005de.m001049(p0), p0.p0000b3);
			p0.p000482 = false;
			return p0;
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x00122BA4 File Offset: 0x00120DA4
		internal c0005d4 m001046(c0005d4 p0, int p1)
		{
			c0005d4 c0005d = p0.f000a2e;
			c0005d.p0000b3 = p1;
			c0005d4 c0005d2 = c0005d.m001024();
			c0005d2.p0000b3 = 1073741823;
			c0005de.m001047(c0005d);
			bool flag = p0 == c0005d;
			c0005d = c0005dd.m00103c(c0005d, this);
			if (flag && p0 != c0005d)
			{
				p0 = c0005d;
			}
			return p0;
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x00122BF0 File Offset: 0x00120DF0
		internal static void m001047(c0005d4 p0)
		{
			c0005d4 c0005d = p0;
			while (c0005d != null && (c0005d == p0 || !c0005d.p000476))
			{
				c0005d.p0003f7 = true;
				c0005d.m000f50();
				for (c00057e c00057e = c0005d.p0003fb; c00057e != null; c00057e = c00057e.m000f29())
				{
					c0005de.m001048(c00057e);
				}
				c0005d.m000f51();
				c0005d = c0005d.p0003e8;
			}
		}

		// Token: 0x060034FE RID: 13566 RVA: 0x00122C44 File Offset: 0x00120E44
		private static void m001048(c00057e p0)
		{
			if (p0 == null)
			{
				return;
			}
			p0.m000f36();
			if (enum000580.f000f32 == p0.p0003e7)
			{
				return;
			}
			c000584 c = (c000584)p0;
			if (c.p00003f)
			{
				return;
			}
			for (c00057e c00057e = c.f001a3f; c00057e != null; c00057e = c00057e.m000f29())
			{
				c0005de.m001048(c00057e);
			}
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x00122C90 File Offset: 0x00120E90
		internal static int m001049(c0005d4 p0)
		{
			p0 = p0.f000a2e;
			int num = 0;
			while (p0 != null)
			{
				num = Math.Max(num, c0005de.m00104a(p0));
				if (p0.p0003e8 == null || p0.p0003e8.p000476)
				{
					break;
				}
				p0 = p0.p0003e8;
			}
			return num;
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x00122CD8 File Offset: 0x00120ED8
		internal static int m00104a(c0005d4 p0)
		{
			if (p0.p00003f)
			{
				return 0;
			}
			int result = p0.p0003fc.p0003ee + c0005de.m001015(p0.p0003fc);
			c0005a0 c0005a = p0.p0003fc as c0005a0;
			if (c0005a != null && p0.p0003fc != p0.p0003fb && c0005a.p000426)
			{
				c00057e c00057e = c0005a.m000f2a();
				result = c00057e.p0003ee + c0005de.m001015(c00057e);
			}
			return result;
		}

		// Token: 0x06003501 RID: 13569 RVA: 0x00122D44 File Offset: 0x00120F44
		internal static int m001015(c00057e p0)
		{
			return Math.Max(p0.p0000b3, p0.p0003ef);
		}

		// Token: 0x06003502 RID: 13570 RVA: 0x00122D58 File Offset: 0x00120F58
		internal static bool m00104b(c000584 p0)
		{
			c0005a0 c0005a = p0 as c0005a0;
			return c0005a != null && c0005a.p0003fc.p000238.p0001f7;
		}
	}
}
