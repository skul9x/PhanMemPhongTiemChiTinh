using System;
using Aspose.Words.Tables;

namespace Aspose.Words.NS044
{
	// Token: 0x020003BE RID: 958
	internal class c000365
	{
		// Token: 0x06002214 RID: 8724 RVA: 0x000B5040 File Offset: 0x000B3240
		internal c000365(int columnCount, Row rowNode)
		{
			this.f00138c = new c000366[columnCount];
			this.f00138b = rowNode;
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06002215 RID: 8725 RVA: 0x000B505C File Offset: 0x000B325C
		internal Row p000272
		{
			get
			{
				return this.f00138b;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x000B5064 File Offset: 0x000B3264
		internal c000366[] p000273
		{
			get
			{
				return this.f00138c;
			}
		}

		// Token: 0x04001D6E RID: 7534
		private Row f00138b;

		// Token: 0x04001D6F RID: 7535
		private c000366[] f00138c;
	}
}
