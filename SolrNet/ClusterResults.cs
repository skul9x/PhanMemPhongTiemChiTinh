using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class ClusterResults
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000022C0 File Offset: 0x000004C0
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000022D7 File Offset: 0x000004D7
		public ICollection<Cluster> Clusters { get; set; }

		// Token: 0x06000015 RID: 21 RVA: 0x000022E0 File Offset: 0x000004E0
		public ClusterResults()
		{
			this.Clusters = new List<Cluster>();
		}
	}
}
