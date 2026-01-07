using System;

namespace SolrNet.Commands.Cores
{
	// Token: 0x0200001F RID: 31
	public class RenameCommand : CoreCommand
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00002BA0 File Offset: 0x00000DA0
		public RenameCommand(string coreName, string newName)
		{
			if (string.IsNullOrEmpty(coreName))
			{
				throw new ArgumentException("Core Name must be specified.", "coreName");
			}
			if (string.IsNullOrEmpty(newName))
			{
				throw new ArgumentException("The new Core Name must be specified.", "newName");
			}
			base.AddParameter("action", "RENAME");
			base.AddParameter("core", coreName);
			base.AddParameter("other", newName);
		}
	}
}
