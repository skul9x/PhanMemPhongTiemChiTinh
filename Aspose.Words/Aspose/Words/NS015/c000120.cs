using System;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x0200020C RID: 524
	internal class c000120
	{
		// Token: 0x06001277 RID: 4727 RVA: 0x00048F84 File Offset: 0x00047184
		private c000120()
		{
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00048F8C File Offset: 0x0004718C
		internal static void m00001a(c0000d6 p0)
		{
			c00016e c00016e = new c00016e();
			c000120.m00038e(p0, c00016e);
			c000127 c = p0.p00008c.get_p000013(c00016e.p0000e3, null, p0.p000091, true) as c000127;
			if (c != null && c.p0000ae != null)
			{
				c00016e.p0000e5 = new Section(p0.p00001f, c.p0000ae);
			}
			else
			{
				c00016e.p0000e5 = new Section(p0.p00001f);
			}
			p0.p00008d.m000063(c00016e);
			c000120.m00038f(p0, c00016e);
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00049010 File Offset: 0x00047210
		private static void m00038e(c0000d6 p0, c00016e p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m00025b(p00008b, p1) && (p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "page-layout-name"))
					{
						if (p0001e == "next-style-name")
						{
							p1.p0000e4 = c000158.m00042b(p00008b.p000158);
						}
					}
					else
					{
						p1.p0000e3 = p00008b.p000158;
					}
				}
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0004907C File Offset: 0x0004727C
		private static void m00038f(c0000d6 p0, c00016e p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("master-page"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && (p0001e == "header" || p0001e == "footer"))
				{
					c000121.m00001a(p0, p1, p00008b.p0001e3);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}
	}
}
