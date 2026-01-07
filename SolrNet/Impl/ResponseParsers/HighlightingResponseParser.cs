using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000E2 RID: 226
	public class HighlightingResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x00010B28 File Offset: 0x0000ED28
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00010B6C File Offset: 0x0000ED6C
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='highlighting']");
			if (xelement != null)
			{
				results.Highlights = HighlightingResponseParser<T>.ParseHighlighting(results, xelement);
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00010B9C File Offset: 0x0000ED9C
		public static IDictionary<string, HighlightedSnippets> ParseHighlighting(IEnumerable<T> results, XElement node)
		{
			Dictionary<string, HighlightedSnippets> dictionary = new Dictionary<string, HighlightedSnippets>();
			IEnumerable<XElement> enumerable = node.Elements("lst");
			foreach (XElement xelement in enumerable)
			{
				string value = xelement.Attribute("name").Value;
				dictionary.Add(value, HighlightingResponseParser<T>.ParseHighlightingFields(xelement.Elements()));
			}
			return dictionary;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00010C54 File Offset: 0x0000EE54
		public static HighlightedSnippets ParseHighlightingFields(IEnumerable<XElement> nodes)
		{
			HighlightedSnippets highlightedSnippets = new HighlightedSnippets();
			foreach (XElement xelement in nodes)
			{
				string value = xelement.Attribute("name").Value;
				ICollection<string> collection = (from str in xelement.Elements("str")
				select str.Value).ToList<string>();
				if (collection.Count == 0 && !string.IsNullOrEmpty(xelement.Value))
				{
					collection = new string[]
					{
						xelement.Value
					};
				}
				highlightedSnippets.Add(value, collection);
			}
			return highlightedSnippets;
		}
	}
}
