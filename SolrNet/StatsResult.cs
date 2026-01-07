using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000142 RID: 322
	public class StatsResult
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x0001E324 File Offset: 0x0001C524
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x0001E33B File Offset: 0x0001C53B
		public double Min { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x0001E344 File Offset: 0x0001C544
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x0001E35B File Offset: 0x0001C55B
		public double Max { get; set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x0001E364 File Offset: 0x0001C564
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x0001E37B File Offset: 0x0001C57B
		public double Sum { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0001E384 File Offset: 0x0001C584
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x0001E39B File Offset: 0x0001C59B
		public long Count { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x0001E3A4 File Offset: 0x0001C5A4
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x0001E3BB File Offset: 0x0001C5BB
		public long Missing { get; set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x0001E3C4 File Offset: 0x0001C5C4
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x0001E3DB File Offset: 0x0001C5DB
		public double SumOfSquares { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x0001E3E4 File Offset: 0x0001C5E4
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x0001E3FB File Offset: 0x0001C5FB
		public double Mean { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x0001E404 File Offset: 0x0001C604
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x0001E41B File Offset: 0x0001C61B
		public double StdDev { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x0001E424 File Offset: 0x0001C624
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x0001E43B File Offset: 0x0001C63B
		public IDictionary<string, Dictionary<string, StatsResult>> FacetResults { get; set; }

		// Token: 0x06000719 RID: 1817 RVA: 0x0001E444 File Offset: 0x0001C644
		public StatsResult()
		{
			this.FacetResults = new Dictionary<string, Dictionary<string, StatsResult>>();
		}
	}
}
