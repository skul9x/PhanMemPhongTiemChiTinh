using System;

namespace Aspose.Words.NS042
{
	// Token: 0x020003AD RID: 941
	internal struct c00022a
	{
		// Token: 0x0600213E RID: 8510 RVA: 0x000B01C8 File Offset: 0x000AE3C8
		internal c00022a(c0002c3 cssValue)
		{
			enum0002bf p0001e = cssValue.p0001e8;
			if (p0001e != enum0002bf.f000b62)
			{
				this.f000926 = cssValue;
				this.f000929 = cssValue;
				this.f000928 = cssValue;
				this.f000927 = cssValue;
				return;
			}
			c0002c2 c0002c = cssValue.m0008dc();
			switch (c0002c.Count)
			{
			case 0:
				this.f000927 = (this.f000928 = (this.f000929 = (this.f000926 = null)));
				return;
			case 1:
				this.f000927 = (this.f000928 = (this.f000929 = (this.f000926 = c0002c.get_p000013(0))));
				return;
			case 2:
				this.f000927 = (this.f000929 = c0002c.get_p000013(0));
				this.f000926 = (this.f000928 = c0002c.get_p000013(1));
				return;
			case 3:
				this.f000927 = c0002c.get_p000013(0);
				this.f000926 = (this.f000928 = c0002c.get_p000013(1));
				this.f000929 = c0002c.get_p000013(2);
				return;
			default:
				this.f000927 = c0002c.get_p000013(0);
				this.f000928 = c0002c.get_p000013(1);
				this.f000929 = c0002c.get_p000013(2);
				this.f000926 = c0002c.get_p000013(3);
				return;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x0600213F RID: 8511 RVA: 0x000B0324 File Offset: 0x000AE524
		internal c0002c3 p000171
		{
			get
			{
				return this.f000926;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x000B032C File Offset: 0x000AE52C
		internal c0002c3 p000173
		{
			get
			{
				return this.f000928;
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x000B0334 File Offset: 0x000AE534
		internal c0002c3 p000172
		{
			get
			{
				return this.f000927;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x000B033C File Offset: 0x000AE53C
		internal c0002c3 p000174
		{
			get
			{
				return this.f000929;
			}
		}

		// Token: 0x04001D05 RID: 7429
		private readonly c0002c3 f000926;

		// Token: 0x04001D06 RID: 7430
		private readonly c0002c3 f000928;

		// Token: 0x04001D07 RID: 7431
		private readonly c0002c3 f000927;

		// Token: 0x04001D08 RID: 7432
		private readonly c0002c3 f000929;
	}
}
