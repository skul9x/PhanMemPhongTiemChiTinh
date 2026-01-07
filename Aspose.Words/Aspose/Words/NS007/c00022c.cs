using System;
using Aspose.Words.NS003;

namespace Aspose.Words.NS007
{
	// Token: 0x020000DD RID: 221
	internal class c00022c
	{
		// Token: 0x06000958 RID: 2392 RVA: 0x00024E0C File Offset: 0x0002300C
		internal c00022c(c000098 complexPiece, int offset)
		{
			this.f000b1e = complexPiece;
			this.f000b1f = offset;
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00024E24 File Offset: 0x00023024
		internal c000098 p000192
		{
			get
			{
				return this.f000b1e;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x00024E2C File Offset: 0x0002302C
		internal int p000193
		{
			get
			{
				return this.f000b1f;
			}
		}

		// Token: 0x0400081F RID: 2079
		private readonly c000098 f000b1e;

		// Token: 0x04000820 RID: 2080
		private readonly int f000b1f;
	}
}
