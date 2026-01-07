using System;

namespace SolrNet.Commands.Replication
{
	// Token: 0x02000013 RID: 19
	public class EnablePollCommand : ReplicationCommand
	{
		// Token: 0x0600003A RID: 58 RVA: 0x0000277C File Offset: 0x0000097C
		public EnablePollCommand()
		{
			base.AddParameter("command", "enablepoll");
		}
	}
}
