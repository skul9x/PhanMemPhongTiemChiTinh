using System;
using Aspose.Words.NS032;

namespace Aspose.Words.NS015
{
	// Token: 0x0200024B RID: 587
	internal class c000173
	{
		// Token: 0x060013DF RID: 5087 RVA: 0x00050EA0 File Offset: 0x0004F0A0
		private c000173()
		{
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x00050EA8 File Offset: 0x0004F0A8
		internal static void m00001a(c0000d6 p0)
		{
			p0.p000091 = false;
			c0000de c0000de = p0.p00008a.m00024d("/styles.xml");
			if (c0000de == null)
			{
				return;
			}
			c0000dc c0000dc = new c0000dc(c0000de);
			p0.p00008b = c0000dc;
			while (c0000dc.m000238("document-styles"))
			{
				string p0001e;
				if ((p0001e = c0000dc.p0001e3) != null)
				{
					if (p0001e == "styles")
					{
						c00016b.m00001a(p0);
						continue;
					}
					if (p0001e == "automatic-styles")
					{
						c00011b.m00001a(p0);
						continue;
					}
					if (p0001e == "master-styles")
					{
						c000122.m00001a(p0);
						continue;
					}
				}
				c0000dc.m00087d();
			}
		}
	}
}
