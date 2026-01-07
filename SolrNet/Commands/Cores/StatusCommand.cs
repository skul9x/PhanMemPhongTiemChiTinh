using System;

namespace SolrNet.Commands.Cores
{
	// Token: 0x02000020 RID: 32
	public class StatusCommand : CoreCommand
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00002C1B File Offset: 0x00000E1B
		public StatusCommand()
		{
			base.AddParameter("action", "STATUS");
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002C38 File Offset: 0x00000E38
		public StatusCommand(string coreName) : this()
		{
			if (!string.IsNullOrEmpty(coreName))
			{
				base.AddParameter("core", coreName);
			}
		}
	}
}
