using System;

namespace SolrNet.Commands
{
	// Token: 0x0200006D RID: 109
	public class RollbackCommand : ISolrCommand
	{
		// Token: 0x0600022C RID: 556 RVA: 0x00006840 File Offset: 0x00004A40
		public string Execute(ISolrConnection connection)
		{
			return connection.Post("/update", "<rollback/>");
		}
	}
}
