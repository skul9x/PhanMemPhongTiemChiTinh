using System;

namespace Aspose.Words.NS015
{
	// Token: 0x0200021F RID: 543
	internal class c000133
	{
		// Token: 0x060012CB RID: 4811 RVA: 0x0004C160 File Offset: 0x0004A360
		private c000133()
		{
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x0004C168 File Offset: 0x0004A368
		internal static void m00001a(c0000d6 p0, CompositeNode p1, c00016e p2)
		{
			c000133.m0003ad(p0, p1);
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0004C174 File Offset: 0x0004A374
		internal static void m0003ac(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "name"))
					{
						if (!(p0001e == "style-name"))
						{
							if (!(p0001e == "protected") && !(p0001e == "protection-key") && !(p0001e == "display") && !(p0001e == "condition"))
							{
							}
						}
						else
						{
							p0.p00009c.p0000ea = p00008b.p000158;
						}
					}
					else
					{
						p0.p00009c.p0000a1 = p00008b.p000158;
					}
				}
			}
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x0004C21C File Offset: 0x0004A41C
		private static void m0003ad(c0000d6 p0, CompositeNode p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("table-of-content"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "table-of-content-source")
					{
						c000133.m0003ae(p0, p1);
						continue;
					}
					if (p0001e == "index-body")
					{
						c00013d.m00001a(p0, "index-body", p1);
						continue;
					}
				}
				p00008b.m00087d();
			}
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0004C284 File Offset: 0x0004A484
		private static void m0003ae(c0000d6 p0, CompositeNode p1)
		{
			c000133.m0003af(p0);
			c000133.m0003b0(p0, p1);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0004C294 File Offset: 0x0004A494
		private static void m0003af(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && !(p0001e == "outline-level") && !(p0001e == "use-outline-level") && !(p0001e == "use-index-marks") && !(p0001e == "use-index-source-styles") && !(p0001e == "index-scope"))
				{
					p0001e == "relative-tab-stop-position";
				}
			}
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0004C30C File Offset: 0x0004A50C
		private static void m0003b0(c0000d6 p0, CompositeNode p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("table-of-content-source"))
			{
				string p0001e = p00008b.p0001e3;
				p00008b.m00087d();
			}
		}
	}
}
