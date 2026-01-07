using System;
using Aspose.Words.NS019;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x0200021B RID: 539
	internal class c00012f
	{
		// Token: 0x060012BB RID: 4795 RVA: 0x0004B308 File Offset: 0x00049508
		private c00012f()
		{
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0004B310 File Offset: 0x00049510
		internal static void m0003a5(c0000d6 p0, c000160 p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m0001f1(p00008b, p1.p0000af) && (p0001e = p00008b.p0001e3) != null && p0001e == "align")
				{
					p1.p0000df = c000159.m000453(p00008b.p000158);
				}
			}
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0004B364 File Offset: 0x00049564
		internal static void m0003a6(c0000d6 p0, c00016a p1)
		{
			c0000dc p00008b = p0.p00008b;
			c000066 c = new c000066();
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "min-row-height"))
					{
						if (p0001e == "keep-together")
						{
							if (p00008b.p000158 == "always")
							{
								c.m0005a9(4360, false);
							}
						}
					}
					else
					{
						c.p0000b3 = c000158.m000404(p00008b.p000158);
					}
				}
			}
			if (c.p000006 > 0)
			{
				p1.p0000ba = c;
			}
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x0004B3F4 File Offset: 0x000495F4
		internal static void m0003a7(c0000d6 p0, c000168 p1)
		{
			c0000dc p00008b = p0.p00008b;
			c000068 c = new c000068();
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m0001f1(p00008b, p1.p0000af) && !c0000d6.m000255(p00008b, p1.p00057e) && !c0000d6.m0001ef(p00008b, p1.p000452) && (p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "writing-mode"))
					{
						if (!(p0001e == "vertical-align"))
						{
							if (p0001e == "background-color")
							{
								c.m0005b7(3170, c000158.m000415(p00008b.p000158, (Shading)c.m0005b5(3170)));
							}
						}
						else
						{
							c.m0005b7(3060, c000159.m000452(p00008b.p000158));
						}
					}
					else
					{
						TextOrientation textOrientation = c000159.m000446(p00008b.p000158);
						if (textOrientation != TextOrientation.Horizontal && textOrientation != TextOrientation.Upward)
						{
							c.m0005b7(3050, c000159.m000446(p00008b.p000158));
						}
					}
				}
			}
			c00012f.m00039e(c, p1);
			if (c.p000006 > 0)
			{
				p1.p000180 = c;
			}
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x0004B514 File Offset: 0x00049714
		private static void m00039e(c000068 p0, c000168 p1)
		{
			c000150 p2 = p1.p000452;
			c00014f p00057e = p1.p00057e;
			if (p2.p0000c4 != null)
			{
				p0.SetAttr(3110, c00016f.m00049b(p2.p0000c4));
			}
			if (p00057e.p0000c0 != 0.0)
			{
				p0.p00066e = c000158.m00040b(p00057e.p0000c0);
			}
			if (p2.p0000c5 != null)
			{
				p0.SetAttr(3130, c00016f.m00049b(p2.p0000c5));
			}
			if (p00057e.p0000c1 != 0.0)
			{
				p0.p000670 = c000158.m00040b(p00057e.p0000c1);
			}
			if (p2.p0000c6 != null)
			{
				p0.SetAttr(3120, c00016f.m00049b(p2.p0000c6));
			}
			if (p00057e.p0000c2 != 0.0)
			{
				p0.p00066d = c000158.m00040b(p00057e.p0000c2);
			}
			if (p2.p0000c7 != null)
			{
				p0.SetAttr(3140, c00016f.m00049b(p2.p0000c7));
			}
			if (p00057e.p0000c3 != 0.0)
			{
				p0.p00066f = c000158.m00040b(p00057e.p0000c3);
			}
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x0004B630 File Offset: 0x00049830
		internal static void m0003a8(c0000d6 p0, c000169 p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "column-width")
				{
					p1.p0000e1 = c000158.m000404(p00008b.p000158);
				}
			}
		}
	}
}
