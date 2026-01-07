using System;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x020002FF RID: 767
	internal class c0000d1
	{
		// Token: 0x06001B17 RID: 6935 RVA: 0x00083368 File Offset: 0x00081568
		private c0000d1()
		{
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x00083370 File Offset: 0x00081570
		internal static void m00001a(c0004c1 p0, CompositeNode p1)
		{
			CompositeNode p2 = p0.p000653;
			p0.p000653 = p1;
			c0000d1.m0001ea(p0);
			p0.p000653 = p2;
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x00083398 File Offset: 0x00081598
		private static void m0001ea(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				c0000d1.m000238(p0);
			}
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x000833CC File Offset: 0x000815CC
		internal static bool m000238(c0004c1 p0)
		{
			bool result = false;
			c0004c6 p0000a = p0.p0000a5;
			string p0001e;
			if ((p0001e = p0000a.p0001e3) != null)
			{
				if (p0001e == "p")
				{
					return c0000cf.m00001a(p0);
				}
				if (p0001e == "tbl")
				{
					c0000c1.m00001a(p0);
					return result;
				}
				if (p0001e == "annotation")
				{
					c0000d2.m00001a(p0);
					return result;
				}
			}
			c0000d1.m0001ea(p0);
			return result;
		}
	}
}
