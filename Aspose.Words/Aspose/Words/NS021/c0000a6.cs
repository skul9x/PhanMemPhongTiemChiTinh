using System;
using Aspose.Words.NS003;

namespace Aspose.Words.NS021
{
	// Token: 0x02000293 RID: 659
	internal class c0000a6
	{
		// Token: 0x060016B8 RID: 5816 RVA: 0x00063830 File Offset: 0x00061A30
		internal c0000a6(int startFC, int endFC, byte[] data)
		{
			this.f000349 = new c000093(startFC, endFC);
			this.f0001d8 = data;
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060016B9 RID: 5817 RVA: 0x0006384C File Offset: 0x00061A4C
		internal c000093 p00005e
		{
			get
			{
				return this.f000349;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x00063854 File Offset: 0x00061A54
		internal byte[] p00005d
		{
			get
			{
				return this.f0001d8;
			}
		}

		// Token: 0x04001601 RID: 5633
		internal const int f0000d5 = 512;

		// Token: 0x04001602 RID: 5634
		private c000093 f000349;

		// Token: 0x04001603 RID: 5635
		private byte[] f0001d8;
	}
}
