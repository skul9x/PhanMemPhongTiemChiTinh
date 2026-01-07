using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Impl.FieldParsers;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x02000083 RID: 131
	public class InterestingTermsResponseParser<T> : ISolrMoreLikeThisHandlerResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x060002EE RID: 750 RVA: 0x00008D20 File Offset: 0x00006F20
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(new Action<SolrQueryResults<T>>(F.DoNothing<SolrQueryResults<T>>), delegate(SolrMoreLikeThisHandlerResults<T> r)
			{
				this.Parse(xml, r);
			});
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00008DBC File Offset: 0x00006FBC
		public static IEnumerable<KeyValuePair<string, float>> ParseList(XDocument xml)
		{
			XElement xelement = xml.Element("response").Elements("arr").FirstOrDefault((XElement e) => e.Attribute("name").Value == "interestingTerms");
			IEnumerable<KeyValuePair<string, float>> result;
			if (xelement == null)
			{
				result = Enumerable.Empty<KeyValuePair<string, float>>();
			}
			else
			{
				result = from x in xelement.Elements()
				select new KeyValuePair<string, float>(x.Value.Trim(), 0f);
			}
			return result;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00008EB4 File Offset: 0x000070B4
		public static IEnumerable<KeyValuePair<string, float>> ParseDetails(XDocument xml)
		{
			XElement xelement = xml.Element("response").Elements("lst").FirstOrDefault((XElement e) => e.Attribute("name").Value == "interestingTerms");
			IEnumerable<KeyValuePair<string, float>> result;
			if (xelement == null)
			{
				result = Enumerable.Empty<KeyValuePair<string, float>>();
			}
			else
			{
				result = from x in xelement.Elements()
				select new KeyValuePair<string, float>(x.Attribute("name").Value, FloatFieldParser.Parse(x));
			}
			return result;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00008F48 File Offset: 0x00007148
		public static IList<KeyValuePair<string, float>> ParseListOrDetails(XDocument xml)
		{
			List<KeyValuePair<string, float>> list = InterestingTermsResponseParser<T>.ParseList(xml).ToList<KeyValuePair<string, float>>();
			IList<KeyValuePair<string, float>> result;
			if (list.Count > 0)
			{
				result = list;
			}
			else
			{
				result = InterestingTermsResponseParser<T>.ParseDetails(xml).ToList<KeyValuePair<string, float>>();
			}
			return result;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00008F85 File Offset: 0x00007185
		public void Parse(XDocument xml, SolrMoreLikeThisHandlerResults<T> results)
		{
			results.InterestingTerms = InterestingTermsResponseParser<T>.ParseListOrDetails(xml);
		}
	}
}
