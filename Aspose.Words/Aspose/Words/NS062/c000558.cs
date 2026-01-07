using System;

namespace Aspose.Words.NS062
{
	// Token: 0x020004E0 RID: 1248
	internal class c000558
	{
		// Token: 0x06002D49 RID: 11593 RVA: 0x0010684C File Offset: 0x00104A4C
		internal c000558(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x0010685C File Offset: 0x00104A5C
		internal VisitorAction m000e75(HeaderFooter p0)
		{
			if (this.f0000c2.p0003c2 == enum00054d.f0019d9)
			{
				this.f0000c2.p000277.m000708(p0.IsHeader ? "style:header" : "style:footer");
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x00106894 File Offset: 0x00104A94
		internal VisitorAction m000e76(HeaderFooter p0)
		{
			if (this.f0000c2.p0003c2 == enum00054d.f0019d9)
			{
				this.f0000c2.p000277.m000709();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x040024B4 RID: 9396
		private readonly c000539 f0000c2;
	}
}
