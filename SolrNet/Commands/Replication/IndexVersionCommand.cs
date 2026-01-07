using System;

namespace SolrNet.Commands.Replication
{
	// Token: 0x02000016 RID: 22
	public class IndexVersionCommand : ReplicationCommand
	{
		// Token: 0x0600003D RID: 61 RVA: 0x000027D0 File Offset: 0x000009D0
		public IndexVersionCommand()
		{
			base.AddParameter("command", "indexversion");
		}
	}
}
