using System;

namespace Aspose.Words.NS042
{
	// Token: 0x020003AC RID: 940
	internal struct c000213
	{
		// Token: 0x0600213B RID: 8507 RVA: 0x000B0128 File Offset: 0x000AE328
		internal c000213(c0002c3 cssValue)
		{
			enum0002bf p0001e = cssValue.p0001e8;
			if (p0001e != enum0002bf.f000b62)
			{
				this.f0006b6 = cssValue;
				this.f00072f = cssValue;
				return;
			}
			c0002c2 c0002c = cssValue.m0008dc();
			switch (c0002c.Count)
			{
			case 0:
				this.f00072f = (this.f0006b6 = null);
				return;
			case 1:
				this.f00072f = (this.f0006b6 = c0002c.get_p000013(0));
				return;
			default:
				this.f00072f = c0002c.get_p000013(0);
				this.f0006b6 = c0002c.get_p000013(1);
				return;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x000B01B8 File Offset: 0x000AE3B8
		internal c0002c3 p0000e9
		{
			get
			{
				return this.f00072f;
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x000B01C0 File Offset: 0x000AE3C0
		internal c0002c3 p0000b3
		{
			get
			{
				return this.f0006b6;
			}
		}

		// Token: 0x04001D03 RID: 7427
		private readonly c0002c3 f00072f;

		// Token: 0x04001D04 RID: 7428
		private readonly c0002c3 f0006b6;
	}
}
