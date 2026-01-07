using System;
using Aspose.Words.Fields;

namespace Aspose.Words.NS066
{
	// Token: 0x020004FE RID: 1278
	internal class c000575 : c000576
	{
		// Token: 0x06002ECC RID: 11980 RVA: 0x0010F05C File Offset: 0x0010D25C
		internal static c000574 m0013b8(Node p0)
		{
			c000575 c = new c000575();
			c.m000cab(p0);
			c.p000658.m000f27();
			return c.p000658;
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002ECD RID: 11981 RVA: 0x0010F088 File Offset: 0x0010D288
		internal c000574 p000658
		{
			get
			{
				return this.f001f2e;
			}
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x0010F090 File Offset: 0x0010D290
		protected override void RegionStart(string regionName, Field regionStart)
		{
			base.RegionStart(regionName, regionStart);
			this.f001b44 = regionStart;
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x0010F0A4 File Offset: 0x0010D2A4
		protected override void RegionEnd(string regionName, Field regionEnd)
		{
			base.RegionEnd(regionName, regionEnd);
			c00056c value = new c00056c(regionName, this.f001b44, regionEnd);
			this.f001f2e.Add(value);
		}

		// Token: 0x04002544 RID: 9540
		private c000574 f001f2e = new c000574();

		// Token: 0x04002545 RID: 9541
		private Field f001b44;
	}
}
