using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000070 RID: 112
	public class GroupedResults<T>
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00006988 File Offset: 0x00004B88
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000699F File Offset: 0x00004B9F
		public int Matches { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000240 RID: 576 RVA: 0x000069A8 File Offset: 0x00004BA8
		// (set) Token: 0x06000241 RID: 577 RVA: 0x000069BF File Offset: 0x00004BBF
		public ICollection<Group<T>> Groups { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000242 RID: 578 RVA: 0x000069C8 File Offset: 0x00004BC8
		// (set) Token: 0x06000243 RID: 579 RVA: 0x000069DF File Offset: 0x00004BDF
		public int? Ngroups { get; set; }

		// Token: 0x06000244 RID: 580 RVA: 0x000069E8 File Offset: 0x00004BE8
		public GroupedResults()
		{
			this.Groups = new List<Group<T>>();
		}
	}
}
