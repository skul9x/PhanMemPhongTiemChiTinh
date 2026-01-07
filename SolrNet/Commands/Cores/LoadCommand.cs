using System;

namespace SolrNet.Commands.Cores
{
	// Token: 0x0200001A RID: 26
	public class LoadCommand : CoreCommand
	{
		// Token: 0x06000045 RID: 69 RVA: 0x000029A4 File Offset: 0x00000BA4
		public LoadCommand(string coreName)
		{
			if (string.IsNullOrEmpty(coreName))
			{
				throw new ArgumentException("Core Name must be specified.", "coreName");
			}
			base.AddParameter("action", "LOAD");
			base.AddParameter("core", coreName);
		}
	}
}
