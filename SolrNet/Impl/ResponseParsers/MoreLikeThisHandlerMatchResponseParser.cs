using System;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x02000084 RID: 132
	public class MoreLikeThisHandlerMatchResponseParser<T> : ISolrMoreLikeThisHandlerResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x060002F8 RID: 760 RVA: 0x00008F9D File Offset: 0x0000719D
		public MoreLikeThisHandlerMatchResponseParser(ISolrDocumentResponseParser<T> docParser)
		{
			this.docParser = docParser;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00008FCC File Offset: 0x000071CC
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(new Action<SolrQueryResults<T>>(F.DoNothing<SolrQueryResults<T>>), delegate(SolrMoreLikeThisHandlerResults<T> r)
			{
				this.Parse(xml, r);
			});
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00009040 File Offset: 0x00007240
		public void Parse(XDocument xml, SolrMoreLikeThisHandlerResults<T> results)
		{
			XElement xelement = xml.Element("response").Elements("result").FirstOrDefault((XElement e) => e.Attribute("name").Value == "match");
			results.Match = ((xelement == null) ? default(T) : this.docParser.ParseResults(xelement).FirstOrDefault<T>());
		}

		// Token: 0x04000134 RID: 308
		private readonly ISolrDocumentResponseParser<T> docParser;
	}
}
