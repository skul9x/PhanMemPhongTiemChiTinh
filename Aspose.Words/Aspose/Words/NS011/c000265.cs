using System;

namespace Aspose.Words.NS011
{
	// Token: 0x02000120 RID: 288
	internal abstract class c000265
	{
		// Token: 0x06000B93 RID: 2963 RVA: 0x00030038 File Offset: 0x0002E238
		internal c000265(int id)
		{
			this.f0001ce = id;
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x00030048 File Offset: 0x0002E248
		internal int p0000a6
		{
			get
			{
				return this.f0001ce;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000B95 RID: 2965
		internal abstract bool p0001c8 { get; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000B96 RID: 2966
		internal abstract int p0001c9 { get; }

		// Token: 0x04000916 RID: 2326
		private readonly int f0001ce;
	}
}
