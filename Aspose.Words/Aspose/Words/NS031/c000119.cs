using System;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x0200033B RID: 827
	internal class c000119
	{
		// Token: 0x06001CCD RID: 7373 RVA: 0x000976D8 File Offset: 0x000958D8
		private c000119()
		{
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000976E0 File Offset: 0x000958E0
		internal static void m00001a(c0004c1 p0, CompositeNode p1)
		{
			CompositeNode p2 = p0.p000653;
			p0.p000653 = p1;
			c000119.m0001ea(p0);
			p0.p000653 = p2;
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x00097708 File Offset: 0x00095908
		internal static void m0001ea(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				c000119.m000238(p0);
			}
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x0009773C File Offset: 0x0009593C
		internal static bool m000238(c0004c1 p0)
		{
			bool result = false;
			c0004c6 p0000a = p0.p0000a5;
			string p0001e;
			if ((p0001e = p0000a.p0001e3) != null)
			{
				if (p0001e == "p")
				{
					return c000117.m00001a(p0);
				}
				if (p0001e == "tbl")
				{
					c000115.m00001a(p0);
					return result;
				}
				if (p0001e == "bookmarkStart")
				{
					c0000f9.m000329(p0);
					return result;
				}
				if (p0001e == "bookmarkEnd")
				{
					c0000f9.m00032a(p0);
					return result;
				}
				if (p0001e == "sdt")
				{
					c000118.m000386(p0);
					return result;
				}
			}
			c000119.m0001ea(p0);
			return result;
		}
	}
}
