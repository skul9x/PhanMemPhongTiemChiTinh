using System;
using Aspose.Words.NS012;

namespace Aspose.Words.NS015
{
	// Token: 0x02000214 RID: 532
	internal class c000128
	{
		// Token: 0x0600129C RID: 4764 RVA: 0x00049EC4 File Offset: 0x000480C4
		private c000128()
		{
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x00049ECC File Offset: 0x000480CC
		internal static void m00001a(c0000d6 p0, c000164 p1)
		{
			c0001e0 c0001e = new c0001e0();
			c000128.m00039b(p0);
			c000128.m00039c(p0, c0001e);
			if (c0001e.p000006 > 0)
			{
				p1.p0000ae = c0001e;
			}
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x00049EFC File Offset: 0x000480FC
		private static void m00039b(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "dont-balance-text-columns")
				{
					p0.p00001f.CompatibilityOptions.NoColumnBalance = true;
				}
			}
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x00049F44 File Offset: 0x00048144
		internal static void m00039c(c0000d6 p0, c0001e0 p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("section-properties"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "columns")
				{
					c000126.m000395(p0, p1);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}
	}
}
