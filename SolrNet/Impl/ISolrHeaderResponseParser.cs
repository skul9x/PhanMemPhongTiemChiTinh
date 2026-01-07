using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x020000CC RID: 204
	public interface ISolrHeaderResponseParser
	{
		// Token: 0x0600042D RID: 1069
		ResponseHeader Parse(XDocument response);
	}
}
