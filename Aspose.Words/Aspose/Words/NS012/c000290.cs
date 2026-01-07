using System;
using System.Reflection;
using Aspose.Words.NS013;

namespace Aspose.Words.NS012
{
	// Token: 0x0200016B RID: 363
	[DefaultMember("Item")]
	internal class c000290
	{
		// Token: 0x06000E9A RID: 3738 RVA: 0x00039D64 File Offset: 0x00037F64
		internal c000290 m0000f3()
		{
			c000290 c = (c000290)base.MemberwiseClone();
			c.f0001e8 = new c00002f();
			for (int i = 0; i < this.f0001e8.p000006; i++)
			{
				c000291 c2 = (c000291)this.f0001e8.m00006b(i);
				c.f0001e8.m000063(this.f0001e8.m00006c(i), c2.m0000f3());
			}
			return c;
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00039DD0 File Offset: 0x00037FD0
		internal void m000063(c000291 p0)
		{
			this.f0001e8.set_p000013((int)p0.p0001d0, p0);
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00039DE4 File Offset: 0x00037FE4
		internal void m000064()
		{
			this.f0001e8.m000064();
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00039DF4 File Offset: 0x00037FF4
		internal c000291 p000013
		{
			get
			{
				return (c000291)this.f0001e8.get_p000013((int)p0);
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x00039E08 File Offset: 0x00038008
		internal c000291 p000013
		{
			get
			{
				return (c000291)this.f0001e8.m00006b(p0);
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x00039E1C File Offset: 0x0003801C
		internal int p000006
		{
			get
			{
				return this.f0001e8.p000006;
			}
		}

		// Token: 0x04000B37 RID: 2871
		private c00002f f0001e8 = new c00002f();
	}
}
