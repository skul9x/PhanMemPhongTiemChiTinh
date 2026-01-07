using System;
using System.Drawing;

namespace Aspose.Words.NS056
{
	// Token: 0x02000485 RID: 1157
	internal class c0004fc
	{
		// Token: 0x060029A2 RID: 10658 RVA: 0x000E9B30 File Offset: 0x000E7D30
		private c0004fc()
		{
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x000E9B38 File Offset: 0x000E7D38
		internal static void m000006(c0004f0 p0)
		{
			c0004e6 p = p0.p000277;
			p.m0007c7();
			p.m000cc7("\\colortbl");
			p.m000cc0();
			for (int i = 1; i < p0.p00038c.p000006; i++)
			{
				Color color = p0.p00038c.get_p000013(i);
				p.m000cc3("\\red", (int)color.R);
				p.m000cc3("\\green", (int)color.G);
				p.m000cc3("\\blue", (int)color.B);
				p.m000cc0();
			}
			p.m000cc8();
			p.m0007c7();
		}
	}
}
