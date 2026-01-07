using System;

namespace SolrNet.Commands.Replication
{
	// Token: 0x0200000F RID: 15
	public class AbortFetchCommand : ReplicationCommand
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000026A2 File Offset: 0x000008A2
		public AbortFetchCommand()
		{
			base.AddParameter("command", "abortfetch");
		}
	}
}
