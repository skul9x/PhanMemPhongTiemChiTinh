using System;
using System.Collections;
using Aspose.Words.Tables;

namespace Aspose.Words.NS067
{
	// Token: 0x02000505 RID: 1285
	internal class c00057c : c000592
	{
		// Token: 0x06002F6D RID: 12141 RVA: 0x001101E8 File Offset: 0x0010E3E8
		internal c00057c(c000589 context) : base(context)
		{
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x001101F4 File Offset: 0x0010E3F4
		// (set) Token: 0x06002F6F RID: 12143 RVA: 0x001101FC File Offset: 0x0010E3FC
		internal HeightRule p000674
		{
			get
			{
				return this.f001f45;
			}
			set
			{
				base.m000f60();
				this.f001f45 = value;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002F70 RID: 12144 RVA: 0x0011020C File Offset: 0x0010E40C
		// (set) Token: 0x06002F71 RID: 12145 RVA: 0x00110214 File Offset: 0x0010E414
		internal int p0000b3
		{
			get
			{
				return this.f0006b6;
			}
			set
			{
				base.m000f60();
				this.f0006b6 = value;
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002F72 RID: 12146 RVA: 0x00110224 File Offset: 0x0010E424
		// (set) Token: 0x06002F73 RID: 12147 RVA: 0x0011022C File Offset: 0x0010E42C
		internal bool p000675
		{
			get
			{
				return this.f001f46;
			}
			set
			{
				base.m000f60();
				this.f001f46 = value;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06002F74 RID: 12148 RVA: 0x0011023C File Offset: 0x0010E43C
		// (set) Token: 0x06002F75 RID: 12149 RVA: 0x00110244 File Offset: 0x0010E444
		internal bool p000676
		{
			get
			{
				return this.f001f47;
			}
			set
			{
				base.m000f60();
				this.f001f47 = value;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06002F76 RID: 12150 RVA: 0x00110254 File Offset: 0x0010E454
		// (set) Token: 0x06002F77 RID: 12151 RVA: 0x0011025C File Offset: 0x0010E45C
		internal int p0005d3
		{
			get
			{
				return this.f001783;
			}
			set
			{
				base.m000f60();
				this.f001783 = value;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06002F78 RID: 12152 RVA: 0x0011026C File Offset: 0x0010E46C
		// (set) Token: 0x06002F79 RID: 12153 RVA: 0x00110274 File Offset: 0x0010E474
		internal RowAlignment p0005cb
		{
			get
			{
				return this.f0015e3;
			}
			set
			{
				base.m000f60();
				this.f0015e3 = value;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002F7A RID: 12154 RVA: 0x00110284 File Offset: 0x0010E484
		// (set) Token: 0x06002F7B RID: 12155 RVA: 0x0011028C File Offset: 0x0010E48C
		internal int p000045
		{
			get
			{
				return this.f0001c9;
			}
			set
			{
				this.f0001c9 = value;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002F7C RID: 12156 RVA: 0x00110298 File Offset: 0x0010E498
		// (set) Token: 0x06002F7D RID: 12157 RVA: 0x001102A0 File Offset: 0x0010E4A0
		internal int p000047
		{
			get
			{
				return this.f0001cb;
			}
			set
			{
				this.f0001cb = value;
			}
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x001102AC File Offset: 0x0010E4AC
		internal static c00057c m000f62(c00057c p0)
		{
			if (p0 == null)
			{
				p0 = new c00057c(null);
			}
			if (p0.f001a74 == null)
			{
				return p0;
			}
			if (!p0.p000412)
			{
				return p0;
			}
			c00057c c00057c = p0.f001a74.f001a58[p0.Key] as c00057c;
			if (c00057c == null)
			{
				p0.f001a74.f001a58.Add(p0.Key, c00057c = p0);
			}
			return c00057c;
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002F7F RID: 12159 RVA: 0x00110314 File Offset: 0x0010E514
		protected internal override c000593 Key
		{
			get
			{
				if (base.Key == null)
				{
					base.Key = new c000593(new ArrayList
					{
						this.p000674,
						this.p0000b3,
						this.p000675,
						this.p000676,
						this.p0005d3,
						this.p0005cb,
						this.p000045,
						this.p000047
					});
				}
				return base.Key;
			}
		}

		// Token: 0x04002569 RID: 9577
		private HeightRule f001f45;

		// Token: 0x0400256A RID: 9578
		private int f0006b6;

		// Token: 0x0400256B RID: 9579
		private bool f001f46;

		// Token: 0x0400256C RID: 9580
		private bool f001f47;

		// Token: 0x0400256D RID: 9581
		private int f001783;

		// Token: 0x0400256E RID: 9582
		private RowAlignment f0015e3;

		// Token: 0x0400256F RID: 9583
		private int f0001c9;

		// Token: 0x04002570 RID: 9584
		private int f0001cb;
	}
}
