using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000042 RID: 66
	public interface ISolrReplicationDetailsResponseParser
	{
		// Token: 0x06000123 RID: 291
		ReplicationDetailsResponse Parse(XDocument xml);
	}
}
