using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000560 RID: 1376
	internal class c0005e2
	{
		// Token: 0x0600351F RID: 13599 RVA: 0x00123A6C File Offset: 0x00121C6C
		private c0005e2()
		{
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x00123A74 File Offset: 0x00121C74
		internal static c0005d4 m001064(c0005d4 p0)
		{
			if (p0 == null)
			{
				return p0;
			}
			c0005a0 c0005a = c0005e2.m001068(p0);
			if (c0005a != null)
			{
				p0 = c0005e1.m001058(c0005a, false);
				if (p0 != null)
				{
					p0.p000478 = true;
				}
			}
			return p0;
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x00123AA4 File Offset: 0x00121CA4
		internal static c0005d4 m001065(c0005d4 p0)
		{
			if (p0.p00003f || p0.p0003ec)
			{
				return p0;
			}
			c00057e c00057e = p0.p0003fc;
			if (!c00057e.p0003ec)
			{
				return p0;
			}
			while (c00057e != p0.p0003fb && c00057e.f001a2f == p0)
			{
				c0005a0 c0005a = c00057e as c0005a0;
				if (c0005a == null)
				{
					c0005a = (c0005a0)((c0005ce)c00057e).m000ff7().p0003fc;
				}
				c00059f p = c0005a.p000212;
				if (!p.p00022b.p00067b || p.p000421)
				{
					break;
				}
				c0005a0 c0005a2 = c0005a.m000f7c();
				if (c0005a2.p000212.p00022b.p00057d)
				{
					break;
				}
				if (c00057e == c0005a)
				{
					if (c0005a.f001a2f != c0005a.p000212.p00041d.f001a2f)
					{
						c00057e = null;
						break;
					}
					c00057e = c0005a.p000212.p00041d.m000f2a();
					if (c00057e == null)
					{
						break;
					}
				}
				else
				{
					c00057e = c00057e.m000f2a();
					if (c00057e == null)
					{
						break;
					}
				}
			}
			if (c00057e != null && p0.p0003fc != c00057e)
			{
				c00057e = c00057e.m000f29();
				p0 = c0005e1.m001058(c00057e, false);
				if (p0 != null)
				{
					p0.p000478 = true;
				}
			}
			return p0;
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x00123BB0 File Offset: 0x00121DB0
		internal static c0005d4 m001066(c0005d4 p0)
		{
			c0005a0 c0005a = c0005e2.m001067(p0);
			if (c0005a != null)
			{
				p0 = c0005e1.m001058(c0005a, false);
				if (p0 != null)
				{
					p0.p000478 = true;
				}
			}
			return p0;
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x00123BDC File Offset: 0x00121DDC
		private static c0005a0 m001067(c0005d4 p0)
		{
			if (p0.p00003f || p0.p0003ec)
			{
				return null;
			}
			c0005a0 c0005a = p0.p0003fc as c0005a0;
			if (c0005a == null)
			{
				return null;
			}
			if (c0005a.p0003fc.p000238.p00040b)
			{
				return null;
			}
			c00059f p = c0005a.p000212;
			if (!p.p00022b.p00067a)
			{
				return null;
			}
			if (p0.p0003fb.f000a35 == p)
			{
				return null;
			}
			if (c0005a.p0003ec)
			{
				return null;
			}
			return p.p00041d;
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x00123C5C File Offset: 0x00121E5C
		private static c0005a0 m001068(c0005d4 p0)
		{
			if (p0.p00003f)
			{
				return null;
			}
			c0005a0 c0005a = p0.p0003fc as c0005a0;
			if (c0005a == null)
			{
				return null;
			}
			c00059f p = c0005a.p000212;
			if (!p.p00022b.p00067c)
			{
				return null;
			}
			if (c0005a.p0003ec)
			{
				return null;
			}
			if (c0005a.p00042f.p000238.p00040b)
			{
				return null;
			}
			c0005e2.m001069(ref c0005a);
			return c0005a;
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x00123CC4 File Offset: 0x00121EC4
		private static void m001069(ref c0005a0 p0)
		{
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			if (p0.p0003e8.p0003ec)
			{
				c0005a0 p00020b = p0.p00020b;
				if (p00020b != null)
				{
					if (c0005e2.m00106b(p00020b))
					{
						p0 = null;
					}
					else if (c0005e2.m00106c(p00020b) && (c0005d.p000476 || !c0005e2.m00106a(p00020b)))
					{
						p0 = p00020b;
					}
				}
			}
			else if (!c0005e2.m00106c(p0))
			{
				p0 = null;
			}
			if (c0005e2.m00106b(p0))
			{
				p0 = null;
			}
			if (p0 != null && p0.p00020b != null && p0.p00020b.p0003eb && p0.p00020b.f001a2f == c0005d && !c0005d.p000477)
			{
				p0 = p0.p00020b;
			}
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x00123D74 File Offset: 0x00121F74
		private static bool m00106a(c0005a0 p0)
		{
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			int num = c0005d.m000fcd();
			int[] p00044f = c0005d.p000212.p00022b.p00044f;
			return !c0005d.p00020b.p00003f && p00044f[num - 1] == p00044f[num];
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x00123DC0 File Offset: 0x00121FC0
		private static bool m00106b(c0005a0 p0)
		{
			if (p0 == null)
			{
				return false;
			}
			c0005d4 c0005d = (c0005d4)p0.f001a2f;
			return c0005d.p000477 && p0.p0003e9;
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x00123DF0 File Offset: 0x00121FF0
		private static bool m00106c(c0005a0 p0)
		{
			return p0 != null && (p0.p0003eb || p0.p0003e9);
		}
	}
}
