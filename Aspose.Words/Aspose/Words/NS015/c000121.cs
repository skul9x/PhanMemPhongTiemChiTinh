using System;
using Aspose.Words.NS012;

namespace Aspose.Words.NS015
{
	// Token: 0x0200020D RID: 525
	internal class c000121
	{
		// Token: 0x0600127B RID: 4731 RVA: 0x000490D8 File Offset: 0x000472D8
		private c000121()
		{
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x000490E0 File Offset: 0x000472E0
		internal static void m00001a(c0000d6 p0, c00016e p1, string p2)
		{
			c000127 c = p0.p00008c.get_p000013(p1.p0000e3, null, p0.p000091, true) as c000127;
			c0001e0 c0001e = null;
			if (c != null)
			{
				HeaderFooter headerFooter;
				if (p2 == "header")
				{
					headerFooter = new HeaderFooter(p0.p00001f, HeaderFooterType.HeaderPrimary);
					if (c.p0000b0 != null)
					{
						c0001e = c.p0000b0.p0000ae;
					}
				}
				else
				{
					headerFooter = new HeaderFooter(p0.p00001f, HeaderFooterType.FooterPrimary);
					if (c.p0000b1 != null)
					{
						c0001e = c.p0000b1.p0000ae;
					}
				}
				if (c0001e != null)
				{
					c0001e.m0006ef(p1.p0000e5.p0000ae);
				}
				while (p0.p00008b.m000238(p2))
				{
					string p0001e;
					if ((p0001e = p0.p00008b.p0001e3) != null)
					{
						if (p0001e == "p" || p0001e == "h")
						{
							c000140.m00001a(p0, p0.p00008b.p0001e3, headerFooter);
							continue;
						}
						if (p0001e == "list")
						{
							c00013e.m00001a(p0, headerFooter, null);
							continue;
						}
						if (p0001e == "table")
						{
							c000142.m00001a(p0, headerFooter);
							continue;
						}
						if (p0001e == "table-of-content")
						{
							c000133.m00001a(p0, headerFooter, p1);
							continue;
						}
					}
					p0.p00008b.m00087d();
				}
				p1.p0000e5.HeadersFooters.Add(headerFooter);
				return;
			}
		}
	}
}
