using System;

namespace Aspose.Words.NS015
{
	// Token: 0x02000207 RID: 519
	internal class c00011b
	{
		// Token: 0x06001265 RID: 4709 RVA: 0x000488F0 File Offset: 0x00046AF0
		private c00011b()
		{
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000488F8 File Offset: 0x00046AF8
		internal static void m00001a(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("automatic-styles"))
			{
				if (!c00016b.m00048d(p0, true))
				{
					string p0001e;
					if ((p0001e = p00008b.p0001e3) != null && p0001e == "page-layout")
					{
						c00011f.m00001a(p0);
					}
					else
					{
						p00008b.m00087d();
					}
				}
			}
			p0.m00025f(true, true);
		}
	}
}
