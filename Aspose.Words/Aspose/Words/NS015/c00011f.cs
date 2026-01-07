using System;

namespace Aspose.Words.NS015
{
	// Token: 0x0200020B RID: 523
	internal class c00011f
	{
		// Token: 0x06001274 RID: 4724 RVA: 0x00048E78 File Offset: 0x00047078
		private c00011f()
		{
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x00048E80 File Offset: 0x00047080
		internal static void m00001a(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			c000127 c = new c000127();
			c00011f.m00038d(p0, c);
			while (p00008b.m000238("page-layout"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "page-layout-properties")
					{
						c000126.m00001a(p0, c);
						continue;
					}
					if (p0001e == "header-style")
					{
						c.p0000b0 = c000123.m00001a(p0, p00008b.p0001e3);
						continue;
					}
					if (p0001e == "footer-style")
					{
						c.p0000b1 = c000123.m00001a(p0, p00008b.p0001e3);
						continue;
					}
				}
				p00008b.m00087d();
			}
			p0.p00008c.m000063(c, p0.p000091, true);
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00048F34 File Offset: 0x00047134
		private static void m00038d(c0000d6 p0, c000127 p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "name"))
					{
						if (!(p0001e == "page-usage"))
						{
						}
					}
					else
					{
						p1.p0000a1 = p00008b.p000158;
					}
				}
			}
		}
	}
}
