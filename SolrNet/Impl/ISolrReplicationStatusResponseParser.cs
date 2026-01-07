using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000044 RID: 68
	public interface ISolrReplicationStatusResponseParser
	{
		// Token: 0x06000125 RID: 293
		ReplicationStatusResponse Parse(XDocument xml);
	}
}
