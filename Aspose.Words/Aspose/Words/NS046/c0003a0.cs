using System;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F6 RID: 1014
	internal abstract class c0003a0
	{
		// Token: 0x0600245C RID: 9308 RVA: 0x000C4970 File Offset: 0x000C2B70
		internal c0003a0(c000395 context)
		{
			this.f000129 = context;
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000C4980 File Offset: 0x000C2B80
		internal bool m00001a(c000389 p0)
		{
			return this.ParseSingleToken(p0) || this.SearchInEnums(p0);
		}

		// Token: 0x0600245E RID: 9310
		protected abstract bool ParseSingleToken(c000389 token);

		// Token: 0x0600245F RID: 9311
		protected abstract bool SearchInEnums(c000389 token);

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x000C4994 File Offset: 0x000C2B94
		protected c000395 p000275
		{
			get
			{
				return this.f000129;
			}
		}

		// Token: 0x04001E61 RID: 7777
		private readonly c000395 f000129;
	}
}
