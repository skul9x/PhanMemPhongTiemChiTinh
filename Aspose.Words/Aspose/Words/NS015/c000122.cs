using System;

namespace Aspose.Words.NS015
{
	// Token: 0x0200020E RID: 526
	internal class c000122
	{
		// Token: 0x0600127D RID: 4733 RVA: 0x00049234 File Offset: 0x00047434
		private c000122()
		{
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x0004923C File Offset: 0x0004743C
		internal static void m00001a(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("master-styles"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "master-page")
				{
					c000120.m00001a(p0);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}
	}
}
