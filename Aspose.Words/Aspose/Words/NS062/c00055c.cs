using System;

namespace Aspose.Words.NS062
{
	// Token: 0x020004E4 RID: 1252
	internal class c00055c
	{
		// Token: 0x06002D62 RID: 11618 RVA: 0x0010771C File Offset: 0x0010591C
		internal c00055c(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x0010772C File Offset: 0x0010592C
		internal VisitorAction m000e88(Comment p0)
		{
			if (this.f0000c2.p0003c2 == enum00054d.f0019d5)
			{
				c00053c p = this.f0000c2.p000277;
				if (this.f0000c2.p0002a8 is Comment)
				{
					p.m00070f("\n");
				}
				p.m000708("office:annotation");
				p.m00070d("dc:creator", p0.Author);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x00107790 File Offset: 0x00105990
		internal VisitorAction m000e89(Comment p0)
		{
			if (this.f0000c2.p0003c2 == enum00054d.f0019d5)
			{
				this.f0000c2.p000277.m000709();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x040024C4 RID: 9412
		private readonly c000539 f0000c2;
	}
}
