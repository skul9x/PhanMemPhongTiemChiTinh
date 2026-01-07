using System;
using System.Xml.Linq;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200007A RID: 122
	public class CoreStatusResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000299 RID: 665 RVA: 0x0000719C File Offset: 0x0000539C
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			if (results is SolrQueryResults<T>)
			{
				this.Parse(xml, (SolrQueryResults<T>)results);
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000071C8 File Offset: 0x000053C8
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			throw new NotImplementedException();
		}
	}
}
