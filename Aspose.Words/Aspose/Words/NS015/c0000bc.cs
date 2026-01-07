using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS014;

namespace Aspose.Words.NS015
{
	// Token: 0x02000203 RID: 515
	internal class c0000bc
	{
		// Token: 0x06001225 RID: 4645 RVA: 0x000477D4 File Offset: 0x000459D4
		private c0000bc()
		{
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x000477DC File Offset: 0x000459DC
		internal static void m00001a(c0000d6 p0, CompositeNode p1)
		{
			Shape shape = new Shape(p0.p00001f);
			c0001be c0001be = new c0001be();
			c0001be c0001be2 = new c0001be();
			c0001be2.SetAttr(4134, ShapeType.Rectangle);
			c0000bc.m000079(p0, c0001be2);
			c000139.m0003b6(p0, c0001be);
			c0000bc.m000078(p0);
			shape.p00027b = c0001be;
			c0001be2.m0006ef(shape.p00027b);
			p1.AppendChild(shape);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00047844 File Offset: 0x00045A44
		private static void m000078(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("rect"))
			{
				string p0001e = p00008b.p0001e3;
				p00008b.m00087d();
			}
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00047874 File Offset: 0x00045A74
		private static void m000079(c0000d6 p0, c0001be p1)
		{
			p0.p00008f = null;
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m00025a(p0, p1) && !c0000d6.m000256(p00008b, p1) && (p0001e = p00008b.p0001e3) != null)
				{
					p0001e == "corner-radius";
				}
			}
		}
	}
}
