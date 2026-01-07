using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200055F RID: 1375
	internal class c0005e1
	{
		// Token: 0x06003512 RID: 13586 RVA: 0x001233E4 File Offset: 0x001215E4
		private c0005e1()
		{
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x001233EC File Offset: 0x001215EC
		internal static c0005d4 m001058(c00057e p0, bool p1)
		{
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			if (c0005d.p0003e8 != null)
			{
				return c0005e1.m00105d(p0, c0005d.p0003e8, p1);
			}
			return c0005e1.m00105a(p0, p1);
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x00123424 File Offset: 0x00121624
		internal static c0005d4 m001059(c00057e p0, bool p1)
		{
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			if (!c0005d.p000479)
			{
				return c0005e1.m00105e(p0, c0005d.m001021(false), p1);
			}
			return c0005e1.m00105a(p0, p1);
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x0012345C File Offset: 0x0012165C
		internal static c0005d4 m00105a(c00057e p0, bool p1)
		{
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			c0005d4 p2 = c0005d.m001024();
			c0005d4[] array = c0005e1.m00105b(c0005d);
			for (int i = 0; i < array.Length; i++)
			{
				c0005d.p000212.m000f41(p2, null, array[i], true);
				p2 = array[i];
			}
			return c0005e1.m00105e(p0, array[0], p1);
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x001234B0 File Offset: 0x001216B0
		internal static c0005d4[] m00105b(c0005d4 p0)
		{
			c0005d4[] array = new c0005d4[c0005e1.m00105c(p0)];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new c0005d4();
				array[i].f000a2e = ((i == 0) ? array[i] : array[0]);
			}
			return array;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x001234F4 File Offset: 0x001216F4
		internal static int m00105c(c0005d4 p0)
		{
			int num = 0;
			c0005d4 c0005d = p0.f000a2e;
			while (c0005d != null && c0005d.f000a2e == p0.f000a2e)
			{
				num++;
				c0005d = c0005d.p0003e8;
			}
			return num;
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x0012352C File Offset: 0x0012172C
		private static c0005d4 m00105d(c00057e p0, c0005d4 p1, bool p2)
		{
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			c000584 c = (c000584)(p2 ? p0.m000f29() : p0);
			if (!p2)
			{
				p0 = p0.m000f2a();
			}
			if (c0005e1.m00105f(p0, c0005d, p1))
			{
				while (c0005d.p0003fc != p0)
				{
					c0005d.p0003fc.m000f2d(p1);
				}
			}
			else
			{
				while (c != null && !c.p0003f7)
				{
					c.m000f36();
					c = c.p0003e8;
				}
				c0005d = p1;
			}
			if (c0005d.p000212 == null)
			{
				c0005d = null;
			}
			return c0005d;
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x001235AC File Offset: 0x001217AC
		private static c0005d4 m00105e(c00057e p0, c0005d4 p1, bool p2)
		{
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			c000584 c = (c000584)(p2 ? p0.m000f29() : p0);
			if (!p2)
			{
				p0 = p0.m000f2a();
			}
			if (c0005e1.m00105f(p0, c0005d, p1))
			{
				for (c0005d4 c0005d2 = c0005d.m001024(); c0005d2 != null; c0005d2 = c0005d2.p00020b)
				{
					while (c0005d2.p0003fc != null && p0 != c0005d2.p0003fc)
					{
						c0005d2.p0003fc.m000f2d(p1);
					}
					if (c0005d2 == c0005d)
					{
						break;
					}
				}
			}
			else
			{
				while (c != null && !c.p0003f7)
				{
					c.m000f36();
					c = c.p0003e8;
				}
				c0005d = p1;
			}
			if (c0005d.p000212 == null || c0005d.p00047f)
			{
				c0005d = null;
			}
			return c0005d;
		}

		// Token: 0x0600351A RID: 13594 RVA: 0x00123650 File Offset: 0x00121850
		private static bool m00105f(c00057e p0, c0005d4 p1, c0005d4 p2)
		{
			return !c0005e1.m001061(p0, p1, p2) && !c0005e1.m001060(p0, p1, p2);
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x0012366C File Offset: 0x0012186C
		private static bool m001060(c00057e p0, c0005d4 p1, c0005d4 p2)
		{
			if (!p2.p000476)
			{
				return false;
			}
			if (!p2.p00047f)
			{
				return false;
			}
			if (!p2.p000479)
			{
				return false;
			}
			for (c0005d4 p0003e = p1.p0003e8; p0003e != null; p0003e = p0003e.p0003e8)
			{
				if (!p0003e.p00003f)
				{
					return false;
				}
			}
			c0005e1.m001062(p1, p2);
			c0005e1.m001063(p0, p1, p2);
			return true;
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x001236C8 File Offset: 0x001218C8
		private static bool m001061(c00057e p0, c0005d4 p1, c0005d4 p2)
		{
			if (!p2.p00003f)
			{
				return false;
			}
			if (p2.p000476)
			{
				return false;
			}
			if (p1.p0003e8 != p2)
			{
				return false;
			}
			if (p1.p000474)
			{
				return false;
			}
			if (!p1.p000479)
			{
				return false;
			}
			c0005e1.m001062(p1, p2);
			c0005e1.m001063(p0, p1, p2);
			return true;
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x00123718 File Offset: 0x00121918
		private static void m001062(c0005d4 p0, c0005d4 p1)
		{
			if (p0 == p1.p00020b)
			{
				p1.p00020b = p0.p00020b;
				if (p1.p00020b != null)
				{
					p1.p00020b.p0003e8 = p1;
				}
				p0.p0003e8 = p1.p0003e8;
				if (p0.p0003e8 != null)
				{
					p0.p0003e8.p00020b = p0;
				}
				p0.p00020b = p1;
				p1.p0003e8 = p0;
			}
			else
			{
				c0005d4 p0003e = p0.p0003e8;
				c0005d4 p00020b = p1.p00020b;
				p1.p00020b = p0.p00020b;
				if (p1.p00020b != null)
				{
					p1.p00020b.p0003e8 = p1;
				}
				p0.p0003e8 = p1.p0003e8;
				if (p0.p0003e8 != null)
				{
					p0.p0003e8.p00020b = p0;
				}
				p0.p00020b = p00020b;
				if (p0.p00020b != null)
				{
					p0.p00020b.p0003e8 = p0;
				}
				p1.p0003e8 = p0003e;
				if (p1.p0003e8 != null)
				{
					p1.p0003e8.p00020b = p1;
				}
			}
			if (p0.p000212.p000614 == p0)
			{
				p0.p000212.p000614 = p1;
			}
			if (p1.p000212.p000615 == p1)
			{
				p1.p000212.p000615 = p0;
			}
			if (p0.p000288 == p1.p000288)
			{
				if (p0.p000288.p0003fb == p0)
				{
					p0.p000288.p0003fb = p1;
				}
				if (p0.p000288.p0003fc == p1)
				{
					p0.p000288.p0003fc = p0;
				}
			}
			else
			{
				if (p0.p000288.p0003fb == p0)
				{
					p0.p000288.p0003fb = p1;
				}
				if (p0.p000288.p0003fc == p0)
				{
					p0.p000288.p0003fc = p1;
				}
				if (p1.p000288.p0003fb == p1)
				{
					p1.p000288.p0003fb = p0;
				}
				if (p1.p000288.p0003fc == p1)
				{
					p1.p000288.p0003fc = p0;
				}
				c0005a6 p2 = p0.p000288;
				p0.p000288 = p1.p000288;
				p1.p000288 = p2;
			}
			if (p0.p000476 && p1.p000476)
			{
				c0005d4 c0005d = p0;
				while (c0005d != null && c0005d != p1 && (c0005d == p0 || c0005d.f000a2e == p1))
				{
					c0005d.f000a2e = p0;
					c0005d = c0005d.p0003e8;
				}
				c0005d4 c0005d2 = p1;
				while (c0005d2 != null && c0005d2 != p0)
				{
					if (c0005d2 != p1 && c0005d2.f000a2e != p0)
					{
						break;
					}
					c0005d2.f000a2e = p1;
					c0005d2 = c0005d2.p0003e8;
				}
			}
			else if (p0.p000476)
			{
				for (c0005d4 c0005d3 = p1; c0005d3 != null; c0005d3 = c0005d3.p0003e8)
				{
					if (c0005d3 != p1 && c0005d3.f000a2e != p0)
					{
						break;
					}
					c0005d3.f000a2e = p1;
				}
			}
			else if (p1.p000476)
			{
				p1.f000a2e = p0.f000a2e;
				c0005d4 c0005d4 = p0;
				while (c0005d4 != null && (c0005d4 == p0 || c0005d4.f000a2e == p1))
				{
					c0005d4.f000a2e = p0;
					c0005d4 = c0005d4.p0003e8;
				}
			}
			c00057e.m000f3a(p0, p1);
		}

		// Token: 0x0600351E RID: 13598 RVA: 0x001239F0 File Offset: 0x00121BF0
		private static void m001063(c00057e p0, c0005d4 p1, c0005d4 p2)
		{
			if (p0 != null)
			{
				p2.p0003fb = p1.p0003fb;
				p2.p0003fc = (c000584)p0;
				c00057e p0003fb = p1.p0003fb;
				for (;;)
				{
					p1.p0003fb = (c000584)p0003fb.m000f29();
					p0003fb.f001a2f = p2;
					if (p0003fb == p0)
					{
						break;
					}
					p0003fb = p1.p0003fb;
				}
				if (p1.p00047f)
				{
					p1.f000a2e.m000071();
					return;
				}
			}
			else if (p2.p00047f)
			{
				p2.f000a2e.m000071();
			}
		}
	}
}
