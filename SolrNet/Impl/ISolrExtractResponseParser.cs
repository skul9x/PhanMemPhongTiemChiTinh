using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x020000C8 RID: 200
	public interface ISolrExtractResponseParser
	{
		// Token: 0x06000428 RID: 1064
		ExtractResponse Parse(XDocument response);
	}
}
