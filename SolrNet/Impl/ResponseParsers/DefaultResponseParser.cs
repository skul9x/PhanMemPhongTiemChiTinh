using System;
using System.Xml.Linq;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200007B RID: 123
	public class DefaultResponseParser<T> : ISolrAbstractResponseParser<T>
	{
		// Token: 0x0600029C RID: 668 RVA: 0x000071D8 File Offset: 0x000053D8
		public DefaultResponseParser(ISolrDocumentResponseParser<T> docParser)
		{
			this.parser = new AggregateResponseParser<T>(new ISolrAbstractResponseParser<T>[]
			{
				new ResultsResponseParser<T>(docParser),
				new HeaderResponseParser<T>(),
				new FacetsResponseParser<T>(),
				new HighlightingResponseParser<T>(),
				new MoreLikeThisResponseParser<T>(docParser),
				new SpellCheckResponseParser<T>(),
				new StatsResponseParser<T>(),
				new CollapseResponseParser<T>(),
				new GroupingResponseParser<T>(docParser),
				new CollapseExpandResponseParser<T>(docParser),
				new ClusterResponseParser<T>(),
				new TermsResponseParser<T>(),
				new MoreLikeThisHandlerMatchResponseParser<T>(docParser),
				new InterestingTermsResponseParser<T>(),
				new TermVectorResultsParser<T>(),
				new DebugResponseParser<T>()
			});
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000728E File Offset: 0x0000548E
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			this.parser.Parse(xml, results);
		}

		// Token: 0x04000112 RID: 274
		private readonly AggregateResponseParser<T> parser;
	}
}
