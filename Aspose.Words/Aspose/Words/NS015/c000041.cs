using System;
using Aspose.Words.NS032;

namespace Aspose.Words.NS015
{
	// Token: 0x02000202 RID: 514
	internal class c000041
	{
		// Token: 0x0600121E RID: 4638 RVA: 0x00047544 File Offset: 0x00045744
		private c000041()
		{
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0004754C File Offset: 0x0004574C
		internal static void m00001a(c0000d6 p0)
		{
			p0.p000091 = true;
			c0000de c0000de = p0.p00008a.m00024d("/content.xml");
			if (c0000de == null)
			{
				return;
			}
			c0000dc c0000dc = new c0000dc(c0000de);
			p0.p00008b = c0000dc;
			while (c0000dc.m000238("document-content"))
			{
				string p0001e;
				if ((p0001e = c0000dc.p0001e3) != null)
				{
					if (p0001e == "font-face-decls")
					{
						c00003f.m00001a(p0);
						continue;
					}
					if (p0001e == "automatic-styles")
					{
						c00011b.m00001a(p0);
						continue;
					}
					if (p0001e == "body")
					{
						c000041.m00007a(p0);
						continue;
					}
				}
				c0000dc.m00087d();
			}
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x000475E4 File Offset: 0x000457E4
		private static void m00007a(c0000d6 p0)
		{
			p0.m00025f(false, true);
			while (p0.p00008b.m000238("body"))
			{
				string p0001e;
				if ((p0001e = p0.p00008b.p0001e3) != null && p0001e == "text")
				{
					c000041.m00007b(p0);
				}
				else
				{
					p0.p00008b.m00087d();
				}
			}
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x0004763C File Offset: 0x0004583C
		private static void m00007b(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			CompositeNode compositeNode = null;
			while (p00008b.m000238("text"))
			{
				p0.p00008f = p0.p00008b.m00087e("style-name", "Standard");
				c00016e c00016e = c00013d.m0003c8(p0);
				compositeNode = c00013d.m0003c4(p0, c00016e, compositeNode);
				if (!c00013d.m000238(p0, compositeNode, c00016e))
				{
					string p0001e;
					if ((p0001e = p00008b.p0001e3) != null && p0001e == "forms")
					{
						c000041.m00007c(p0);
					}
					else
					{
						p00008b.m00087d();
					}
				}
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x000476BC File Offset: 0x000458BC
		private static void m00007c(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("forms"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "form")
				{
					c000041.m00007d(p0);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00047704 File Offset: 0x00045904
		private static void m00007d(c0000d6 p0)
		{
			c00016d c00016d = new c00016d();
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("form"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "checkbox")
				{
					c00016d.p0000e2.m000063(c000041.m00007e(p0));
				}
				else
				{
					p00008b.m00087d();
				}
			}
			p0.p00008e.Add(c00016d);
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x0004776C File Offset: 0x0004596C
		private static c000136 m00007e(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			c000136 c = new c000136();
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "id"))
					{
						if (p0001e == "current-state")
						{
							c.p000578 = p00008b.p000158;
						}
					}
					else
					{
						c.p0000a6 = p00008b.p000158;
					}
				}
			}
			return c;
		}
	}
}
