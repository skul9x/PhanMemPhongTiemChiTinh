using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x0200002A RID: 42
	public class MoreLikeThisHandlerQueryOptions : CommonQueryOptions
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x0000341C File Offset: 0x0000161C
		public MoreLikeThisHandlerQueryOptions(MoreLikeThisHandlerParameters parameters)
		{
			this.Parameters = parameters;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00003430 File Offset: 0x00001630
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00003447 File Offset: 0x00001647
		public MoreLikeThisHandlerParameters Parameters { get; set; }
	}
}
