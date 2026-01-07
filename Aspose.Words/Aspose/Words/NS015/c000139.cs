using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS014;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000224 RID: 548
	internal class c000139
	{
		// Token: 0x060012E3 RID: 4835 RVA: 0x0004C8B4 File Offset: 0x0004AAB4
		private c000139()
		{
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x0004C8BC File Offset: 0x0004AABC
		internal static void m00001a(c0000d6 p0, CompositeNode p1)
		{
			Shape shape = new Shape(p0.p00001f);
			c0001be c0001be = new c0001be();
			c0001be c0001be2 = new c0001be();
			c0001be2.SetAttr(4134, ShapeType.Line);
			c000139.m000079(p0, c0001be2);
			c000139.m0003b6(p0, c0001be);
			c000139.m000078(p0);
			shape.p00027b = c0001be;
			c0001be2.m0006ef(shape.p00027b);
			p1.AppendChild(shape);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0004C924 File Offset: 0x0004AB24
		private static void m000078(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("line"))
			{
				string p0001e = p00008b.p0001e3;
				p00008b.m00087d();
			}
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0004C954 File Offset: 0x0004AB54
		private static void m000079(c0000d6 p0, c0001be p1)
		{
			p0.p00008f = null;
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

		// Token: 0x060012E7 RID: 4839 RVA: 0x0004CA40 File Offset: 0x0004AC40
		internal static void m0003b6(c0000d6 p0, c0001be p1)
		{
			c000166 c = (c000166)p0.p00008c.get_p000013(p0.p00008f, "graphic", p0.p000091, true);
			if (c != null && c.p00027b != null)
			{
				c.p00027b.m0006ef(p1);
				if (!c.p00027b.m000066(385))
				{
					p1.SetAttr(385, c000158.m000421("#99ccff"));
				}
			}
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0004CAB4 File Offset: 0x0004ACB4
		internal static void m0003b7(c0001be p0, double p1, double p2, double p3, double p4)
		{
			p0.m000063(4129, Math.Min(p1, p3));
			p0.m000063(4130, Math.Min(p2, p4));
			p0.m000063(4131, Math.Abs(p1 - p3));
			p0.m000063(4132, Math.Abs(p2 - p4));
			if (p1 > p3 && p2 > p4)
			{
				p0.SetAttr(4096, FlipOrientation.Both);
				return;
			}
			if (p1 > p3)
			{
				p0.SetAttr(4096, FlipOrientation.Horizontal);
				return;
			}
			if (p2 > p4)
			{
				p0.SetAttr(4096, FlipOrientation.Vertical);
			}
		}
	}
}
