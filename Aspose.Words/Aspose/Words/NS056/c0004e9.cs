using System;
using Aspose.Words.NS013;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x02000472 RID: 1138
	internal class c0004e9
	{
		// Token: 0x060028EA RID: 10474 RVA: 0x000E3CFC File Offset: 0x000E1EFC
		private c0004e9()
		{
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x000E3D04 File Offset: 0x000E1F04
		internal static void m000006(c0004f0 p0, Border p1)
		{
			if (p1.IsVisible)
			{
				c0004e9.m000cef(p0, p1);
			}
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x000E3D18 File Offset: 0x000E1F18
		internal static void m000cef(c0004f0 p0, Border p1)
		{
			c0004e6 p2 = p0.p000277;
			p2.m000cc3(c0003a7.m000ad2(p1.LineStyle));
			p2.m000cc3("\\brdrw", c00026e.m00040b(p1.LineWidth));
			p2.m000cc3("\\brdrcf", p0.m000b2b(p1.Color));
			p2.m000cc3("\\brsp", c00026e.m00040b(p1.DistanceFromText));
			p2.m000cc4("\\brdrframe", p1.p0002c6);
			p2.m000cc4("\\brdrsh", p1.Shadow);
		}
	}
}
