using System;

namespace SolrNet.Commands.Cores
{
	// Token: 0x02000021 RID: 33
	public class SwapCommand : CoreCommand
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00002C68 File Offset: 0x00000E68
		public SwapCommand(string coreName, string otherName)
		{
			if (string.IsNullOrEmpty(coreName))
			{
				throw new ArgumentException("Core Name must be specified.", "coreName");
			}
			if (string.IsNullOrEmpty(otherName))
			{
				throw new ArgumentException("Other Core Name must be specified.", "otherName");
			}
			base.AddParameter("action", "SWAP");
			base.AddParameter("core", coreName);
			base.AddParameter("other", otherName);
		}
	}
}
