using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200004A RID: 74
	public class CollapseExpandResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000145 RID: 325 RVA: 0x0000452C File Offset: 0x0000272C
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000456E File Offset: 0x0000276E
		public CollapseExpandResponseParser(ISolrDocumentResponseParser<T> docParser)
		{
			this.docParser = docParser;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00004580 File Offset: 0x00002780
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='expanded']");
			if (xelement != null)
			{
				results.CollapseExpand = this.ParseGroupedResults(xelement);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000045B8 File Offset: 0x000027B8
		public CollapseExpandResults<T> ParseGroupedResults(XElement expandElement)
		{
			IEnumerable<XElement> nodes = expandElement.Elements();
			ICollection<Group<T>> groups = this.ParseGroup(nodes);
			return new CollapseExpandResults<T>(groups);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000045E0 File Offset: 0x000027E0
		public ICollection<Group<T>> ParseGroup(IEnumerable<XElement> nodes)
		{
			List<Group<T>> list = new List<Group<T>>();
			foreach (XElement xelement in nodes)
			{
				XAttribute xattribute = xelement.Attribute("name");
				if (xattribute != null)
				{
					int numFound = int.Parse(xelement.Attribute("numFound").Value);
					IList<T> documents = this.docParser.ParseResults(xelement);
					list.Add(new Group<T>
					{
						Documents = documents,
						GroupValue = xattribute.Value,
						NumFound = numFound
					});
				}
			}
			return list;
		}

		// Token: 0x0400009C RID: 156
		private readonly ISolrDocumentResponseParser<T> docParser;
	}
}
