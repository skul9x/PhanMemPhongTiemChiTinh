using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS037;

namespace Aspose.Words.NS056
{
	// Token: 0x0200048A RID: 1162
	internal class c000501
	{
		// Token: 0x060029C1 RID: 10689 RVA: 0x000EACA0 File Offset: 0x000E8EA0
		private c000501()
		{
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x000EACA8 File Offset: 0x000E8EA8
		internal static void m000006(c0004f0 p0)
		{
			c0004e6 p = p0.p000277;
			c000238 p00027d = p0.p00001f.Styles.p00027d;
			p.m000cc7("\\*\\latentstyles");
			p.m000cc3("\\lsdstimax", p00027d.p0001a8);
			p.m000cc6("\\lsdlockeddef", p00027d.p0001a3);
			p.m000cc6("\\lsdsemihiddendef", p00027d.p0001a5);
			p.m000cc6("\\lsdunhideuseddef", p00027d.p0001a7);
			p.m000cc6("\\lsdqformatdef", p00027d.p0001a4);
			p.m000cc3("\\lsdprioritydef", p00027d.p0001a6);
			p.m000cc7("\\lsdlockedexcept");
			for (int i = 0; i < p00027d.p0001a9.p000006; i++)
			{
				c000291 c = p00027d.p0001a9.get_p000013(i);
				string p2 = c0001b3.m0005e3(c.p0001d0, "");
				if (c0001c3.m00064e(p2))
				{
					if (c.p0001d3 != p00027d.p0001a5)
					{
						p.m000cc6("\\lsdsemihidden", c.p0001d3);
					}
					if (c.p0001d5 != p00027d.p0001a7)
					{
						p.m000cc6("\\lsdunhideused", c.p0001d5);
					}
					if (c.p0001d2 != p00027d.p0001a4)
					{
						p.m000cc6("\\lsdqformat", c.p0001d2);
					}
					if (c.p0001d4 != p00027d.p0001a6)
					{
						p.m000cc3("\\lsdpriority", c.p0001d4);
					}
					if (c.p0001d1 != p00027d.p0001a3)
					{
						p.m000cc6("\\lsdlocked", c.p0001d1);
					}
					p.m000ccb(p2);
					p.m000cc0();
				}
			}
			p.m000cc8();
			p.m000cc8();
		}
	}
}
