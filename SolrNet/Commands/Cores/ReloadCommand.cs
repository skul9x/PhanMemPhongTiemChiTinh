using System;

namespace SolrNet.Commands.Cores
{
	// Token: 0x0200001E RID: 30
	public class ReloadCommand : CoreCommand
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00002B4C File Offset: 0x00000D4C
		public ReloadCommand(string coreName)
		{
			if (string.IsNullOrEmpty(coreName))
			{
				throw new ArgumentException("Core Name must be specified.", "coreName");
			}
			base.AddParameter("action", "RELOAD");
			base.AddParameter("core", coreName);
		}
	}
}
