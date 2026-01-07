using System;

namespace Aspose.Words.NS015
{
	// Token: 0x0200022D RID: 557
	internal class c000143
	{
		// Token: 0x06001327 RID: 4903 RVA: 0x0004F0E4 File Offset: 0x0004D2E4
		private c000143()
		{
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0004F0EC File Offset: 0x0004D2EC
		internal static void m00001a(c0000d6 p0, c000160 p1)
		{
			p0.p00008f = null;
			c0000dc p00008b = p0.p00008b;
			int num = 1;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "style-name"))
					{
						if (p0001e == "number-columns-repeated")
						{
							num = int.Parse(p00008b.p000158);
						}
					}
					else
					{
						p0.p00008f = p00008b.p000158;
					}
				}
			}
			if (p1 != null)
			{
				while (num-- > 0)
				{
					c000169 c = p0.p00008c.get_p000013(p0.p00008f, "table-column", p0.p000091, true) as c000169;
					if (c == null)
					{
						c = new c000169();
					}
					p1.p0000e0.m000063(c);
				}
			}
		}
	}
}
