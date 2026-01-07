using System;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004D1 RID: 1233
	internal class c000548
	{
		// Token: 0x06002CF2 RID: 11506 RVA: 0x00102AA8 File Offset: 0x00100CA8
		internal void m000006(c00053c p0, string p1)
		{
			p0.m000a3a(string.Format("fo:padding-{0}", p1), this.f0019b9);
			p0.m000a3a(string.Format("fo:border-{0}", p1), this.f000a23);
			p0.m000a3a(string.Format("style:border-line-width-{0}", p1), this.f0019b8);
			p0.m000a3a(string.Format("fo:margin-{0}", p1), this.f000c82);
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x00102B14 File Offset: 0x00100D14
		internal bool m0001af(Border p0, int p1)
		{
			if (p1 == 0)
			{
				this.f0019b9 = ((p0.DistanceFromText == 0.0) ? null : c000158.m000407(p0.DistanceFromText));
			}
			else
			{
				this.f0019b9 = (((double)p1 - p0.DistanceFromText == 0.0) ? null : c000158.m0003ff(p1, p0.DistanceFromText));
			}
			this.f000a23 = c000158.m000413(p0);
			this.f0019b8 = c000159.m000441(p0, false);
			return this.f0019b9 != null || this.f000a23 != null || this.f0019b8 != null;
		}

		// Token: 0x0400246D RID: 9325
		internal string f000a23;

		// Token: 0x0400246E RID: 9326
		internal string f0019b8;

		// Token: 0x0400246F RID: 9327
		internal string f0019b9;

		// Token: 0x04002470 RID: 9328
		internal string f000c82;
	}
}
