using System;

namespace SolrNet.Commands.Replication
{
	// Token: 0x02000015 RID: 21
	public class DisableReplicationCommand : ReplicationCommand
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000027B4 File Offset: 0x000009B4
		public DisableReplicationCommand()
		{
			base.AddParameter("command", "disablereplication");
		}
	}
}
