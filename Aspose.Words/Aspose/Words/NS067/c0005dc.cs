using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS067
{
	// Token: 0x0200055A RID: 1370
	internal class c0005dc
	{
		// Token: 0x060034EA RID: 13546 RVA: 0x00122330 File Offset: 0x00120530
		private c0005dc()
		{
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x00122338 File Offset: 0x00120538
		internal static bool m000f46(c000585 p0)
		{
			c0005a6 c0005a = c0005dc.m001038(p0);
			while (c0005a != null && c0005a.p000212 != p0.p0003e8)
			{
				if (c0005a.p0003f7 || c0005a.p00003f)
				{
					c0005dd.m00103a(c0005a, p0);
				}
				if (c0005a == p0.p000437)
				{
					break;
				}
				c0005a = c0005a.p0003e8;
			}
			p0.p0003fd = false;
			c0005dc.m001039(p0);
			return false;
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x00122394 File Offset: 0x00120594
		internal static c0005a6 m001038(c000585 p0)
		{
			if (p0.p00022b.p000443 != SectionStart.EvenPage && p0.p00022b.p000443 != SectionStart.OddPage)
			{
				if (p0.p000436.p00003f)
				{
					p0.p000436.m000071();
				}
			}
			else
			{
				c0002ca f001a = p0.p000212.f001a98;
				if (!f001a.m0008f8(p0.p000436))
				{
					throw new InvalidOperationException("Page is not in bbt.");
				}
				int num = f001a.p0001fe + 1;
				if ((p0.p00022b.p000443 == SectionStart.EvenPage && 1 == (num & 1)) || (p0.p00022b.p000443 == SectionStart.OddPage && (num & 1) == 0))
				{
					if (!p0.p000436.p00003f && !p0.p000436.p0003f5)
					{
						p0.m000f41(null, p0.p000436, new c0005a6(), true);
					}
				}
				else if (p0.p000436.p00003f)
				{
					p0.p000436.m000071();
				}
			}
			return p0.p000436;
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x00122480 File Offset: 0x00120680
		internal static void m001039(c000587 p0)
		{
		}
	}
}
