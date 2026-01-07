using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000047 RID: 71
	public interface ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000134 RID: 308
		void Parse(XDocument xml, AbstractSolrQueryResults<T> results);
	}
}
