using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000094 RID: 148
	public class PivotFacetingResult
	{
		// Token: 0x06000336 RID: 822 RVA: 0x00009F8C File Offset: 0x0000818C
		public PivotFacetingResult()
		{
			this.Result = new Dictionary<string, Pivot>();
		}

		// Token: 0x0400014E RID: 334
		public IDictionary<string, Pivot> Result;
	}
}
