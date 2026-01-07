using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000E5 RID: 229
	public class SpellCheckResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x0600048E RID: 1166 RVA: 0x000111A8 File Offset: 0x0000F3A8
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000111EC File Offset: 0x0000F3EC
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='spellcheck']");
			if (xelement != null)
			{
				results.SpellChecking = this.ParseSpellChecking(xelement);
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001121C File Offset: 0x0000F41C
		public SpellCheckResults ParseSpellChecking(XElement node)
		{
			SpellCheckResults spellCheckResults = new SpellCheckResults();
			XElement xelement = node.XPathSelectElement("lst[@name='suggestions']");
			XElement xelement2 = xelement.XPathSelectElement("str[@name='collation']");
			if (xelement2 != null)
			{
				spellCheckResults.Collation = xelement2.Value;
			}
			IEnumerable<XElement> enumerable = xelement.Elements("lst");
			foreach (XElement xelement3 in enumerable)
			{
				SpellCheckResult spellCheckResult = new SpellCheckResult();
				spellCheckResult.Query = xelement3.Attribute("name").Value;
				spellCheckResult.NumFound = Convert.ToInt32(xelement3.XPathSelectElement("int[@name='numFound']").Value);
				spellCheckResult.EndOffset = Convert.ToInt32(xelement3.XPathSelectElement("int[@name='endOffset']").Value);
				spellCheckResult.StartOffset = Convert.ToInt32(xelement3.XPathSelectElement("int[@name='startOffset']").Value);
				List<string> list = new List<string>();
				IEnumerable<XElement> enumerable2 = xelement3.XPathSelectElements("arr[@name='suggestion']/str");
				foreach (XElement xelement4 in enumerable2)
				{
					list.Add(xelement4.Value);
				}
				spellCheckResult.Suggestions = list;
				spellCheckResults.Add(spellCheckResult);
			}
			return spellCheckResults;
		}
	}
}
