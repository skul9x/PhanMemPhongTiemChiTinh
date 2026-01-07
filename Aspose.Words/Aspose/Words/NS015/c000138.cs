using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS014;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000223 RID: 547
	internal class c000138
	{
		// Token: 0x060012DF RID: 4831 RVA: 0x0004C730 File Offset: 0x0004A930
		private c000138()
		{
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x0004C738 File Offset: 0x0004A938
		internal static void m00001a(c0000d6 p0, CompositeNode p1)
		{
			Shape shape = new Shape(p0.p00001f);
			c0001be c0001be = new c0001be();
			c0001be c0001be2 = new c0001be();
			c0001be2.SetAttr(4134, ShapeType.f0015b5);
			c000138.m000079(p0, c0001be2);
			c000139.m0003b6(p0, c0001be);
			c000138.m000078(p0);
			shape.p00027b = c0001be;
			c0001be2.m0006ef(shape.p00027b);
			p1.AppendChild(shape);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x0004C7A0 File Offset: 0x0004A9A0
		private static void m000078(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("connector"))
			{
				string p0001e = p00008b.p0001e3;
				p00008b.m00087d();
			}
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x0004C7D0 File Offset: 0x0004A9D0
		private static void m000079(c0000d6 p0, c0001be p1)
		{
			c0000dc p00008b = p0.p00008b;
			double p2 = 0.0;
			double p3 = 0.0;
			double p4 = 0.0;
			double p5 = 0.0;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m00025a(p0, p1) && (p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "x1"))
					{
						if (!(p0001e == "y1"))
						{
							if (!(p0001e == "x2"))
							{
								if (p0001e == "y2")
								{
									p5 = c000158.m000405(p00008b.p000158);
								}
							}
							else
							{
								p4 = c000158.m000405(p00008b.p000158);
							}
						}
						else
						{
							p3 = c000158.m000405(p00008b.p000158);
						}
					}
					else
					{
						p2 = c000158.m000405(p00008b.p000158);
					}
				}
			}
			c000139.m0003b7(p1, p2, p3, p4, p5);
		}
	}
}
