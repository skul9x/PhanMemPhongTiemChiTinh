using System;
using System.Collections.Generic;

namespace SolrNet.Commands
{
	// Token: 0x020000F8 RID: 248
	public class PingCommand : ISolrCommand
	{
		// Token: 0x06000518 RID: 1304 RVA: 0x000128B0 File Offset: 0x00010AB0
		public string Execute(ISolrConnection connection)
		{
			return connection.Get("/admin/ping", new Dictionary<string, string>());
		}
	}
}
