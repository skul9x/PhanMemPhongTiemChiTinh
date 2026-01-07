using System;
using Aspose.Words.Lists;

namespace Aspose.Words.NS026
{
	// Token: 0x020002CA RID: 714
	internal class c000237
	{
		// Token: 0x06001917 RID: 6423 RVA: 0x0007587C File Offset: 0x00073A7C
		internal c000237(DocumentBase document, int levelNumber)
		{
			this.f000551 = new ListLevel(document, levelNumber);
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x00075894 File Offset: 0x00073A94
		internal c000237 m0000f3()
		{
			c000237 c = (c000237)base.MemberwiseClone();
			c.f000551 = this.f000551.m0000f3(null);
			return c;
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x000758C0 File Offset: 0x00073AC0
		internal int p0001a2
		{
			get
			{
				if (!this.f000b52 || !this.f000b53)
				{
					return this.f000b51;
				}
				return this.p000093.StartAt;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x000758E4 File Offset: 0x00073AE4
		internal ListLevel p000093
		{
			get
			{
				return this.f000551;
			}
		}

		// Token: 0x040017A6 RID: 6054
		internal int f000b51;

		// Token: 0x040017A7 RID: 6055
		internal bool f000b52;

		// Token: 0x040017A8 RID: 6056
		internal bool f000b53;

		// Token: 0x040017A9 RID: 6057
		internal int f000b54;

		// Token: 0x040017AA RID: 6058
		internal int f000b55;

		// Token: 0x040017AB RID: 6059
		private ListLevel f000551;
	}
}
