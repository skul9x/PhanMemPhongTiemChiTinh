using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000076 RID: 118
	public interface ISolrStatusResponseParser
	{
		// Token: 0x06000294 RID: 660
		List<CoreResult> Parse(XDocument xml);
	}
}
