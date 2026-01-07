using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000078 RID: 120
	public interface ISolrMoreLikeThisHandlerResponseParser<T> : ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000296 RID: 662
		void Parse(XDocument xml, SolrMoreLikeThisHandlerResults<T> results);
	}
}
