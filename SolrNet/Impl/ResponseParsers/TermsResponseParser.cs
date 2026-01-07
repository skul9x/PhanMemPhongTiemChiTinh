using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200008D RID: 141
	public class TermsResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x0600031C RID: 796 RVA: 0x0000982C File Offset: 0x00007A2C
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00009870 File Offset: 0x00007A70
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='terms']");
			if (xelement != null)
			{
				results.Terms = this.ParseTerms(xelement);
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x000098A0 File Offset: 0x00007AA0
		public TermsResults ParseTerms(XElement node)
		{
			TermsResults termsResults = new TermsResults();
			IEnumerable<XElement> enumerable = node.Elements("lst");
			foreach (XElement xelement in enumerable)
			{
				TermsResult termsResult = new TermsResult();
				termsResult.Field = xelement.Attribute("name").Value;
				List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
				IEnumerable<XElement> enumerable2 = xelement.XPathSelectElements("int");
				foreach (XElement xelement2 in enumerable2)
				{
					list.Add(new KeyValuePair<string, int>(xelement2.Attribute("name").Value, int.Parse(xelement2.Value)));
				}
				termsResult.Terms = list;
				termsResults.Add(termsResult);
			}
			return termsResults;
		}
	}
}
