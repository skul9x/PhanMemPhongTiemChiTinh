using System;

namespace SolrNet.Commands.Replication
{
	// Token: 0x02000012 RID: 18
	public class DisablePollCommand : ReplicationCommand
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002760 File Offset: 0x00000960
		public DisablePollCommand()
		{
			base.AddParameter("command", "disablepoll");
		}
	}
}
