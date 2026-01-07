using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x02000079 RID: 121
	public class AggregateResponseParser<T> : ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000297 RID: 663 RVA: 0x0000712D File Offset: 0x0000532D
		public AggregateResponseParser(IEnumerable<ISolrAbstractResponseParser<T>> parsers)
		{
			this.parsers = parsers;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00007140 File Offset: 0x00005340
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			foreach (ISolrAbstractResponseParser<T> solrAbstractResponseParser in this.parsers)
			{
				solrAbstractResponseParser.Parse(xml, results);
			}
		}

		// Token: 0x04000111 RID: 273
		private readonly IEnumerable<ISolrAbstractResponseParser<T>> parsers;
	}
}
