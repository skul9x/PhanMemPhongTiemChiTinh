using System;

namespace Aspose.Words.NS017
{
	// Token: 0x02000265 RID: 613
	internal class c000083
	{
		// Token: 0x060014CE RID: 5326 RVA: 0x00056D3C File Offset: 0x00054F3C
		internal c000083(c000063 writer)
		{
			this.f0000c2 = writer;
			this.f0001cd = this.f0000c2.p000568;
			this.f00012d = this.f0000c2.m001291("comments.xml", "application/vnd.openxmlformats-officedocument.wordprocessingml.comments+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments");
			this.f00012d.m001281("w:comments");
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x00056D98 File Offset: 0x00054F98
		internal void m0000df(Comment p0)
		{
			this.f00012d.m000708("w:comment");
			this.f0001ce = this.f0000c2.m000dc7();
			this.f00012d.m000a3a("w:id", this.f0001ce);
			this.f00012d.m000a3a("w:author", p0.Author);
			this.f00012d.m000a3a("w:date", p0.DateTime);
			this.f00012d.m000a3a("w:initials", p0.Initial);
			this.f0000c2.p000568 = this.f00012d;
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00056E34 File Offset: 0x00055034
		internal int m000151()
		{
			this.f00012d.m000709();
			this.f0000c2.p000568 = this.f0001cd;
			return this.f0001ce;
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x00056E58 File Offset: 0x00055058
		internal void m000011()
		{
			this.f00012d.m000707();
		}

		// Token: 0x04001562 RID: 5474
		private readonly c000063 f0000c2;

		// Token: 0x04001563 RID: 5475
		private readonly c00005f f00012d;

		// Token: 0x04001564 RID: 5476
		private readonly c00005f f0001cd;

		// Token: 0x04001565 RID: 5477
		private int f0001ce;
	}
}
