using System;

namespace Aspose.Words.NS015
{
	// Token: 0x0200020F RID: 527
	internal class c000123
	{
		// Token: 0x0600127F RID: 4735 RVA: 0x00049284 File Offset: 0x00047484
		private c000123()
		{
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x0004928C File Offset: 0x0004748C
		internal static c00012b m00001a(c0000d6 p0, string p1)
		{
			c00012b c00012b = new c00012b();
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238(p1))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "header-footer-properties")
				{
					c000124.m00001a(p0, c00012b, p1 == "header-style");
				}
				else
				{
					p00008b.m00087d();
				}
			}
			return c00012b;
		}
	}
}
