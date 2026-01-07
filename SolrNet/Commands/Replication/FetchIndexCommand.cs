using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Replication
{
	// Token: 0x02000011 RID: 17
	public class FetchIndexCommand : ReplicationCommand
	{
		// Token: 0x06000038 RID: 56 RVA: 0x000026DC File Offset: 0x000008DC
		public FetchIndexCommand(IEnumerable<KeyValuePair<string, string>> parameters)
		{
			base.AddParameter("command", "fetchindex");
			if (parameters != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in parameters)
				{
					base.AddParameter(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}
	}
}
