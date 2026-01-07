using System;

namespace SolrNet.Commands.Replication
{
	// Token: 0x02000010 RID: 16
	public class DetailsCommand : ReplicationCommand
	{
		// Token: 0x06000037 RID: 55 RVA: 0x000026BE File Offset: 0x000008BE
		public DetailsCommand()
		{
			base.AddParameter("command", "details");
		}
	}
}
