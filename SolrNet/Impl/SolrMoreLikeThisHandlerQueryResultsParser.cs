using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000085 RID: 133
	public class SolrMoreLikeThisHandlerQueryResultsParser<T> : ISolrMoreLikeThisHandlerQueryResultsParser<T>
	{
		// Token: 0x060002FC RID: 764 RVA: 0x000090B9 File Offset: 0x000072B9
		public SolrMoreLikeThisHandlerQueryResultsParser(ISolrAbstractResponseParser<T>[] parsers)
		{
			this.parsers = parsers;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000090CC File Offset: 0x000072CC
		public SolrMoreLikeThisHandlerResults<T> Parse(string r)
		{
			SolrMoreLikeThisHandlerResults<T> solrMoreLikeThisHandlerResults = new SolrMoreLikeThisHandlerResults<T>();
			XDocument xml = XDocument.Parse(r);
			foreach (ISolrAbstractResponseParser<T> solrAbstractResponseParser in this.parsers)
			{
				solrAbstractResponseParser.Parse(xml, solrMoreLikeThisHandlerResults);
			}
			return solrMoreLikeThisHandlerResults;
		}

		// Token: 0x04000136 RID: 310
		private readonly ISolrAbstractResponseParser<T>[] parsers;
	}
}
