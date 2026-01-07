using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000043 RID: 67
	public interface ISolrReplicationIndexVersionResponseParser
	{
		// Token: 0x06000124 RID: 292
		ReplicationIndexVersionResponse Parse(XDocument xml);
	}
}
