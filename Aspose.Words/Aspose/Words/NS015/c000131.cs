using System;

namespace Aspose.Words.NS015
{
	// Token: 0x0200021D RID: 541
	internal class c000131
	{
		// Token: 0x060012C4 RID: 4804 RVA: 0x0004BDFC File Offset: 0x00049FFC
		private c000131()
		{
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x0004BE04 File Offset: 0x0004A004
		internal static void m00001a(c0000d6 p0, c00016e p1)
		{
			Section section = p1.p0000e5.Clone();
			section.p0000ae.p000443 = SectionStart.Continuous;
			section.AppendChild(new Body(p0.p00001f));
			c000131.m0003a9(p0);
			c000164 c = (c000164)p0.p00008c.get_p000013(p0.p00008f, "section", p0.p000091);
			if (c != null && c.p0000ae != null)
			{
				c.p0000ae.m0006ef(section.p0000ae);
			}
			p0.p000097.Push(section);
			p0.p000098 = true;
			c00013d.m00001a(p0, "section", section.Body);
			p0.p000099 = true;
			p0.p000097.Pop();
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0004BEB8 File Offset: 0x0004A0B8
		private static void m0003a9(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "style-name")
				{
					p0.p00008f = p00008b.p000158;
				}
			}
		}
	}
}
