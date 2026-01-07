using System;
using Aspose.Words.NS012;
using Aspose.Words.NS028;

namespace Aspose.Words.NS059
{
	// Token: 0x020004BB RID: 1211
	internal class c000532
	{
		// Token: 0x06002BC1 RID: 11201 RVA: 0x000FB0C4 File Offset: 0x000F92C4
		private c000532()
		{
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x000FB0CC File Offset: 0x000F92CC
		internal static void m00016e(c000528 p0, c000212 p1, bool p2)
		{
			if (p0.p0003b0)
			{
				c000532.m00016e(p0, FootnoteType.Footnote, p1, p2);
			}
			if (p0.p0003b1)
			{
				c000532.m00016e(p0, FootnoteType.Endnote, p1, p2);
			}
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x000FB0F0 File Offset: 0x000F92F0
		private static void m00016e(c000528 p0, FootnoteType p1, c000212 p2, bool p3)
		{
			bool flag = p1 == FootnoteType.Endnote;
			int num = flag ? 100 : 0;
			object obj = p2.m0006ed(2500 + num);
			object obj2 = p2.m0006ed(2530 + num);
			object obj3 = p2.m0006ed(2520 + num);
			object obj4 = p2.m0006ed(2510 + num);
			if (obj == null && obj2 == null && obj3 == null && obj4 == null && !p3)
			{
				return;
			}
			c000529 p4 = p0.p000277;
			p4.m000708(flag ? "w:endnotePr" : "w:footnotePr");
			p4.m000a33("w:pos", c0000e4.m000293(obj));
			p4.m000a33("w:numFmt", c0000fe.m00033b(obj2));
			if (obj3 != null)
			{
				p4.m000a33("w:numStart", (int)obj3, 1);
			}
			p4.m000a33("w:numRestart", c0000e4.m000291(obj4), "continuous");
			if (p3)
			{
				c000532.m00016f(p0, flag, flag ? enum0000ad.f000363 : enum0000ad.f000360);
				c000532.m00016f(p0, flag, flag ? enum0000ad.f000364 : enum0000ad.f000361);
			}
			p4.m000709();
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x000FB1F0 File Offset: 0x000F93F0
		private static void m00016f(c000528 p0, bool p1, enum0000ad p2)
		{
			c0000af c0000af = p0.p00001f.p00061c.get_p000013(p2);
			if (c0000af == null)
			{
				return;
			}
			c000529 p3 = p0.p000277;
			p3.m000708(p1 ? "w:endnote" : "w:footnote");
			p3.m000a3a("w:type", c0000fe.m000343(p2, p1), "normal");
			c0000af.Accept(p0);
			p3.m000709();
		}
	}
}
