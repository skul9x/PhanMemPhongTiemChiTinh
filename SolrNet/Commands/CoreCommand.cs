using System;
using System.Collections.Generic;

namespace SolrNet.Commands
{
	// Token: 0x02000017 RID: 23
	public class CoreCommand : ISolrCommand
	{
		// Token: 0x0600003E RID: 62 RVA: 0x000027EC File Offset: 0x000009EC
		public string Execute(ISolrConnection connection)
		{
			return connection.Get("/admin/cores", this.Parameters.ToArray());
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002814 File Offset: 0x00000A14
		protected void AddParameter(string key, string value)
		{
			this.Parameters.Add(new KeyValuePair<string, string>(key, value));
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000282C File Offset: 0x00000A2C
		public IEnumerable<KeyValuePair<string, string>> GetParameters()
		{
			return this.Parameters;
		}

		// Token: 0x04000014 RID: 20
		protected readonly List<KeyValuePair<string, string>> Parameters = new List<KeyValuePair<string, string>>();
	}
}
