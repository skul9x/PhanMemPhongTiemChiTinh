using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000E3 RID: 227
	public class MoreLikeThisResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000481 RID: 1153 RVA: 0x00010D74 File Offset: 0x0000EF74
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00010DB6 File Offset: 0x0000EFB6
		public MoreLikeThisResponseParser(ISolrDocumentResponseParser<T> docParser)
		{
			this.docParser = docParser;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00010DC8 File Offset: 0x0000EFC8
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='moreLikeThis']");
			if (xelement != null)
			{
				results.SimilarResults = this.ParseMoreLikeThis(results, xelement);
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00010DFC File Offset: 0x0000EFFC
		public IDictionary<string, IList<T>> ParseMoreLikeThis(IEnumerable<T> results, XElement node)
		{
			Dictionary<string, IList<T>> dictionary = new Dictionary<string, IList<T>>();
			IEnumerable<XElement> enumerable = node.Elements("result");
			foreach (XElement xelement in enumerable)
			{
				string value = xelement.Attribute("name").Value;
				dictionary[value] = this.docParser.ParseResults(xelement);
			}
			return dictionary;
		}

		// Token: 0x040001AB RID: 427
		private readonly ISolrDocumentResponseParser<T> docParser;
	}
}
