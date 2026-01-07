using System;

namespace SolrNet.Commands.Cores
{
	// Token: 0x02000018 RID: 24
	public class AliasCommand : CoreCommand
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00002858 File Offset: 0x00000A58
		public AliasCommand(string coreName, string aliasName)
		{
			if (string.IsNullOrEmpty(coreName))
			{
				throw new ArgumentException("Core Name must be specified.", "coreName");
			}
			if (string.IsNullOrEmpty(aliasName))
			{
				throw new ArgumentException("The new Alias must be specified.", "otherName");
			}
			base.AddParameter("action", "ALIAS");
			base.AddParameter("core", coreName);
			base.AddParameter("other", aliasName);
		}
	}
}
