using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000029 RID: 41
	public class MoreLikeThisHandlerParameters : MoreLikeThisParameters
	{
		// Token: 0x0600009A RID: 154 RVA: 0x000033B0 File Offset: 0x000015B0
		public MoreLikeThisHandlerParameters(IEnumerable<string> fields) : base(fields)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000033BC File Offset: 0x000015BC
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000033D3 File Offset: 0x000015D3
		public bool? MatchInclude { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000033DC File Offset: 0x000015DC
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000033F3 File Offset: 0x000015F3
		public int? MatchOffset { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000033FC File Offset: 0x000015FC
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00003413 File Offset: 0x00001613
		public InterestingTerms? ShowTerms { get; set; }
	}
}
