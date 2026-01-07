using System;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x0200021E RID: 542
	internal class c000132
	{
		// Token: 0x060012C7 RID: 4807 RVA: 0x0004BEFC File Offset: 0x0004A0FC
		private c000132()
		{
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x0004BF04 File Offset: 0x0004A104
		internal static void m00001a(c0000d6 p0, CompositeNode p1)
		{
			p0.p00008f = null;
			c000175 c = c000132.m0003aa(p0);
			c000132.m0003ab(p0);
			if (c is c000136)
			{
				c00013a.m0002e7(p0, p1, c as c000136);
			}
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x0004BF3C File Offset: 0x0004A13C
		private static c000175 m0003aa(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			c000175 c = p0.p00008e.m000499(p00008b.m00087e("control", ""));
			if (c == null)
			{
				return null;
			}
			p00008b.m000880();
			while (p00008b.m000881())
			{
				string p0001e;
				switch (p0001e = p00008b.p0001e3)
				{
				case "style-name":
					p0.p00008f = p00008b.p000158;
					break;
				case "width":
					c.p0000e9 = c000158.m000405(p00008b.p000158);
					break;
				case "height":
					c.p0000b3 = c000158.m000405(p00008b.p000158);
					break;
				}
			}
			return c;
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x0004C128 File Offset: 0x0004A328
		private static void m0003ab(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("control"))
			{
				string p0001e = p0.p00008b.p0001e3;
				p00008b.m00087d();
			}
		}
	}
}
