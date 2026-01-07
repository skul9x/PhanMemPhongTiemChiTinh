using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000048 RID: 72
	public interface ISolrResponseParser<T> : ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000135 RID: 309
		void Parse(XDocument xml, SolrQueryResults<T> results);
	}
}
