using System;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004D0 RID: 1232
	internal class c000547
	{
		// Token: 0x06002CEE RID: 11502 RVA: 0x001029A4 File Offset: 0x00100BA4
		internal c000547()
		{
			this.f000e6f = new c000548();
			this.f000e71 = new c000548();
			this.f000e70 = new c000548();
			this.f000e72 = new c000548();
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x001029D8 File Offset: 0x00100BD8
		internal void m000006(c00053c p0)
		{
			this.f000e6f.m000006(p0, "top");
			this.f000e71.m000006(p0, "bottom");
			this.f000e70.m000006(p0, "left");
			this.f000e72.m000006(p0, "right");
			if (this.f000a3d)
			{
				p0.m000a3a("style:shadow", string.Format("#000000 {0} {1}", c000158.m000407((double)this.f0019b7), c000158.m000407((double)this.f0019b7)));
			}
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x00102A60 File Offset: 0x00100C60
		internal bool m0001af(Border p0, int p1, c000548 p2)
		{
			if (p0.Shadow)
			{
				this.f000a3d = true;
				if (p0.p0000e6 > this.f0019b7)
				{
					this.f0019b7 = p0.p0000e6;
				}
			}
			return p2.m0001af(p0, p1) || p0.Shadow;
		}

		// Token: 0x04002467 RID: 9319
		internal bool f000a3d;

		// Token: 0x04002468 RID: 9320
		internal float f0019b7;

		// Token: 0x04002469 RID: 9321
		internal c000548 f000e6f;

		// Token: 0x0400246A RID: 9322
		internal c000548 f000e71;

		// Token: 0x0400246B RID: 9323
		internal c000548 f000e70;

		// Token: 0x0400246C RID: 9324
		internal c000548 f000e72;
	}
}
