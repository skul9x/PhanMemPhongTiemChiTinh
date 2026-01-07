using System;
using Aspose.Words.Drawing;

namespace Aspose.Words.NS015
{
	// Token: 0x02000229 RID: 553
	internal class c00013f
	{
		// Token: 0x06001308 RID: 4872 RVA: 0x0004DC54 File Offset: 0x0004BE54
		private c00013f()
		{
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0004DC5C File Offset: 0x0004BE5C
		internal static void m00001a(c0000d6 p0, CompositeNode p1, Shape p2)
		{
			p0.p00008f = null;
			c00013f.m0003cc(p0);
			c00013f.m0003cd(p0, p2);
			p1.AppendChild(p2);
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0004DC7C File Offset: 0x0004BE7C
		private static void m0003cc(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && !(p0001e == "chain-next-name") && !(p0001e == "corner-radius") && !(p0001e == "min-height") && !(p0001e == "min-width") && !(p0001e == "max-height"))
				{
					p0001e == "max-width";
				}
			}
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0004DCF4 File Offset: 0x0004BEF4
		internal static void m0003cd(c0000d6 p0, Shape p1)
		{
			c00013d.m00001a(p0, "text-box", p1);
		}
	}
}
