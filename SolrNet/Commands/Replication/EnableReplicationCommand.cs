using System;

namespace SolrNet.Commands.Replication
{
	// Token: 0x02000014 RID: 20
	public class EnableReplicationCommand : ReplicationCommand
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00002798 File Offset: 0x00000998
		public EnableReplicationCommand()
		{
			base.AddParameter("command", "enablereplication");
		}
	}
}
