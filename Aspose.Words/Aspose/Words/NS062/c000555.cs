using System;

namespace Aspose.Words.NS062
{
	// Token: 0x020004DD RID: 1245
	internal class c000555
	{
		// Token: 0x06002D3F RID: 11583 RVA: 0x0010646C File Offset: 0x0010466C
		internal c000555(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f001969 = new c000544(this.f0000c2);
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x0010648C File Offset: 0x0010468C
		internal VisitorAction m000e70(Section p0)
		{
			this.f0000c2.p0000e5 = p0;
			Document document = p0.m000c30();
			if (document.Sections.Count > 1 || document.p000619.f0009f2.NoColumnBalance)
			{
				if (this.f0000c2.p0003c0)
				{
					this.f001969.m00079a(p0);
				}
				else
				{
					this.f0000c2.p000277.m000a38("text:section", new object[]
					{
						"text:style-name",
						this.f001969.m000e3d(),
						"text:name",
						this.f001969.m000e3d()
					});
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x00106534 File Offset: 0x00104734
		internal VisitorAction m000e71(Section p0)
		{
			if (!this.f0000c2.p0003c0 && p0.m000c30().Sections.Count > 1)
			{
				this.f0000c2.p000277.m000709();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x040024AF RID: 9391
		private readonly c000539 f0000c2;

		// Token: 0x040024B0 RID: 9392
		private readonly c000544 f001969;
	}
}
