using System;

namespace Aspose.Words.NS015
{
	// Token: 0x02000228 RID: 552
	internal class c00013e
	{
		// Token: 0x06001303 RID: 4867 RVA: 0x0004DA58 File Offset: 0x0004BC58
		private c00013e()
		{
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x0004DA60 File Offset: 0x0004BC60
		internal static void m00001a(c0000d6 p0, CompositeNode p1, c00011d p2)
		{
			c0000dc p00008b = p0.p00008b;
			c00013e.m0003c9(p0);
			if (p2 == null || (p0.p00008f != null && p0.p00008f != p2.p0000a1))
			{
				p2 = (p0.p00008c.get_p000013(p0.p00008f, null, p0.p000091) as c00011d);
			}
			p0.p000093++;
			while (p00008b.m000238("list"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "list-header")
					{
						c00013e.m0003cb(p0, p1, "list-header", p2);
						continue;
					}
					if (p0001e == "list-item")
					{
						c00013e.m0003ca(p0, p1, p2);
						continue;
					}
				}
				p00008b.m00087d();
			}
			p0.p000093--;
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x0004DB28 File Offset: 0x0004BD28
		private static void m0003c9(c0000d6 p0)
		{
			p0.p00008f = null;
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "style-name")
				{
					p0.p00008f = p00008b.p000158;
				}
			}
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x0004DB70 File Offset: 0x0004BD70
		private static void m0003ca(c0000d6 p0, CompositeNode p1, c00011d p2)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "start-value" && p2 != null)
				{
					p2.p0006bb.ListLevels[p0.p000093].StartAt = int.Parse(p00008b.p000158);
				}
			}
			c00013e.m0003cb(p0, p1, "list-item", p2);
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x0004DBDC File Offset: 0x0004BDDC
		private static void m0003cb(c0000d6 p0, CompositeNode p1, string p2, c00011d p3)
		{
			c0000dc p00008b = p0.p00008b;
			bool p4 = true;
			while (p00008b.m000238(p2))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "p" || p0001e == "h")
					{
						c000140.m00001a(p0, p00008b.p0001e3, p1, p3, p4);
						p4 = false;
						continue;
					}
					if (p0001e == "list")
					{
						c00013e.m00001a(p0, p1, p3);
						continue;
					}
				}
				p00008b.m00087d();
			}
		}
	}
}
