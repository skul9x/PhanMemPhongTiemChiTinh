using System;
using Aspose.Words.NS012;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000210 RID: 528
	internal class c000124
	{
		// Token: 0x06001281 RID: 4737 RVA: 0x000492E4 File Offset: 0x000474E4
		private c000124()
		{
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x000492EC File Offset: 0x000474EC
		internal static void m00001a(c0000d6 p0, c00012b p1, bool p2)
		{
			c0001e0 c0001e = new c0001e0();
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m0001f1(p00008b, p1.p0000af) && (p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "height"))
					{
						if (!(p0001e == "min-height"))
						{
							if (!(p0001e == "dynamic-spacing") && !(p0001e == "shadow") && !(p0001e == "background-color"))
							{
							}
						}
						else
						{
							p1.p0000b2 = c000158.m000404(p00008b.p000158);
						}
					}
					else
					{
						p1.p0000b3 = c000158.m000404(p00008b.p000158);
					}
				}
			}
			if (c0001e.p000006 > 0)
			{
				p1.p0000ae = c0001e;
			}
		}
	}
}
