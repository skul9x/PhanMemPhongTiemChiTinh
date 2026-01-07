using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C0 RID: 1216
	public sealed class SelectResult
	{
		// Token: 0x06003C9C RID: 15516 RVA: 0x000C443B File Offset: 0x000C263B
		public SelectResult(int totalRowCount, IEnumerable results)
		{
			if (totalRowCount < 0)
			{
				throw new ArgumentOutOfRangeException("totalRowCount");
			}
			this.TotalRowCount = totalRowCount;
			this.Results = results;
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06003C9D RID: 15517 RVA: 0x000C4460 File Offset: 0x000C2660
		// (set) Token: 0x06003C9E RID: 15518 RVA: 0x000C4468 File Offset: 0x000C2668
		public int TotalRowCount { get; private set; }

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06003C9F RID: 15519 RVA: 0x000C4471 File Offset: 0x000C2671
		// (set) Token: 0x06003CA0 RID: 15520 RVA: 0x000C4479 File Offset: 0x000C2679
		public IEnumerable Results { get; private set; }
	}
}
