using System;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x02000486 RID: 1158
	internal class c0004fd
	{
		// Token: 0x060029A4 RID: 10660 RVA: 0x000E9BD0 File Offset: 0x000E7DD0
		private c0004fd()
		{
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x000E9BD8 File Offset: 0x000E7DD8
		internal static void m000d32(c0004f0 p0)
		{
			c0003be p00038d = p0.p00038d;
			c0004e6 p = p0.p000277;
			if (p00038d.p000006 < 2)
			{
				return;
			}
			p.m0007c7();
			p.m000cc7("\\*\\revtbl");
			for (int i = 0; i < p00038d.p000006; i++)
			{
				p.m000cc1();
				p.m000ccb(p00038d.get_p000013(i));
				p.m000cc0();
				p.m000cc2();
			}
			p.m000cc8();
			p.m0007c7();
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x000E9C4C File Offset: 0x000E7E4C
		internal static void m000d33(c0004f0 p0)
		{
			c0003c6 p00038e = p0.p00038e;
			c0004e6 p = p0.p000277;
			if (p00038e.p000006 == 0)
			{
				return;
			}
			p.m0007c7();
			p.m000cc7("\\*\\rsidtbl");
			for (int i = 0; i < p00038e.p000006; i++)
			{
				p.m000cc3("\\rsid", p00038e.get_p000013(i));
			}
			p.m000cc8();
			p.m0007c7();
		}
	}
}
