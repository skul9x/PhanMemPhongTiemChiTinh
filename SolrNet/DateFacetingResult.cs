using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x0200006E RID: 110
	public class DateFacetingResult
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000686C File Offset: 0x00004A6C
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00006883 File Offset: 0x00004A83
		public string Gap { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000688C File Offset: 0x00004A8C
		// (set) Token: 0x06000231 RID: 561 RVA: 0x000068A3 File Offset: 0x00004AA3
		public DateTime End { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000232 RID: 562 RVA: 0x000068AC File Offset: 0x00004AAC
		// (set) Token: 0x06000233 RID: 563 RVA: 0x000068C3 File Offset: 0x00004AC3
		public IList<KeyValuePair<DateTime, int>> DateResults { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000234 RID: 564 RVA: 0x000068CC File Offset: 0x00004ACC
		// (set) Token: 0x06000235 RID: 565 RVA: 0x000068E3 File Offset: 0x00004AE3
		public IDictionary<FacetDateOther, int> OtherResults { get; set; }

		// Token: 0x06000236 RID: 566 RVA: 0x000068EC File Offset: 0x00004AEC
		public DateFacetingResult()
		{
			this.DateResults = new List<KeyValuePair<DateTime, int>>();
			this.OtherResults = new Dictionary<FacetDateOther, int>();
		}
	}
}
