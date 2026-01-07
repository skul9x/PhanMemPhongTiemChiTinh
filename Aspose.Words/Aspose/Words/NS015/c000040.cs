using System;
using System.Collections.Generic;
using Aspose.Words.Drawing;
using Aspose.Words.NS014;

namespace Aspose.Words.NS015
{
	// Token: 0x02000201 RID: 513
	internal class c000040
	{
		// Token: 0x0600121A RID: 4634 RVA: 0x000473AC File Offset: 0x000455AC
		private c000040()
		{
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x000473B4 File Offset: 0x000455B4
		internal static void m00001a(c0000d6 p0, CompositeNode p1)
		{
			string p0001e = p0.p00008b.p0001e3;
			Shape shape = new Shape(p0.p00001f);
			c0001be c0001be = new c0001be();
			c0001be c0001be2 = new c0001be();
			c0001be2.SetAttr(4134, ShapeType.Ellipse);
			c000040.m000079(p0, c0001be2);
			c000139.m0003b6(p0, c0001be);
			c000040.m000078(p0, p0001e);
			shape.p00027b = c0001be;
			c0001be2.m0006ef(shape.p00027b);
			p1.AppendChild(shape);
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00047428 File Offset: 0x00045628
		private static void m000078(c0000d6 p0, string p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238(p1))
			{
				string p0001e = p00008b.p0001e3;
				p00008b.m00087d();
			}
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x00047454 File Offset: 0x00045654
		private static void m000079(c0000d6 p0, c0001be p1)
		{
			p0.p00008f = null;
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m00025a(p0, p1) && !c0000d6.m000256(p00008b, p1) && (p0001e = p00008b.p0001e3) != null)
				{
					if (c000341.f0012fe == null)
					{
						c000341.f0012fe = new Dictionary<string, int>(7)
						{
							{
								"rx",
								0
							},
							{
								"ry",
								1
							},
							{
								"cx",
								2
							},
							{
								"cy",
								3
							},
							{
								"kind",
								4
							},
							{
								"start-angle",
								5
							},
							{
								"end-angle",
								6
							}
						};
					}
					int num;
					if (c000341.f0012fe.TryGetValue(p0001e, out num))
					{
						switch (num)
						{
						}
					}
				}
			}
		}
	}
}
