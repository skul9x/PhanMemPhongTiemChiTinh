using System;
using System.Collections.Generic;

namespace SolrNet.Commands
{
	// Token: 0x0200000E RID: 14
	public class ReplicationCommand : ISolrCommand
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00002650 File Offset: 0x00000850
		public string Execute(ISolrConnection connection)
		{
			return connection.Get("/replication", this.Parameters.ToArray());
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002678 File Offset: 0x00000878
		protected void AddParameter(string key, string value)
		{
			this.Parameters.Add(new KeyValuePair<string, string>(key, value));
		}

		// Token: 0x04000013 RID: 19
		protected readonly List<KeyValuePair<string, string>> Parameters = new List<KeyValuePair<string, string>>();
	}
}
