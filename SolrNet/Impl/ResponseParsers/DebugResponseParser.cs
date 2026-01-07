using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x02000049 RID: 73
	public class DebugResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00004090 File Offset: 0x00002290
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000040D2 File Offset: 0x000022D2
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			results.Debug = DebugResponseParser<T>.ParseDebugResults(xml);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00004154 File Offset: 0x00002354
		private static DebugResults ParseDebugResults(XDocument xml)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='debug']");
			DebugResults result;
			if (xelement == null)
			{
				result = null;
			}
			else
			{
				XElement docNode = xml.XPathSelectElement("response/lst[@name='debug']/lst[@name='timing']/double[@name='time']");
				double value = DebugResponseParser<T>.GetValue(docNode);
				XElement rootNode = xml.XPathSelectElement("response/lst[@name='debug']/lst[@name='timing']/lst[@name='process']");
				IDictionary<string, double> process = DebugResponseParser<T>.ParseDocuments(rootNode);
				XElement rootNode2 = xml.XPathSelectElement("response/lst[@name='debug']/lst[@name='timing']/lst[@name='prepare']");
				IDictionary<string, double> prepare = DebugResponseParser<T>.ParseDocuments(rootNode2);
				string parsedQuery = xml.XPathSelectElement("response/lst[@name='debug']/str[@name='parsedquery']").Value;
				string parsedQueryString = xml.XPathSelectElement("response/lst[@name='debug']/str[@name='parsedquery_toString']").Value;
				TimingResults timing = new TimingResults(value, prepare, process);
				XElement explainNode = xml.XPathSelectElement("response/lst[@name='debug']/lst[@name='explain']");
				DebugResults debugResults = F.Func<DebugResults>(delegate
				{
					IDictionary<string, ExplanationModel> dictionary = DebugResponseParser<T>.TryParseStructuredExplanations(explainNode);
					DebugResults result2;
					if (dictionary != null)
					{
						result2 = new DebugResults.StructuredDebugResults(timing, parsedQuery, parsedQueryString, dictionary);
					}
					else
					{
						IDictionary<string, string> explanation = DebugResponseParser<T>.ParseSimpleExplanations(explainNode);
						result2 = new DebugResults.PlainDebugResults(timing, parsedQuery, parsedQueryString, explanation);
					}
					return result2;
				})();
				result = debugResults;
			}
			return result;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000427C File Offset: 0x0000247C
		private static IDictionary<string, string> ParseSimpleExplanations(XElement rootNode)
		{
			return rootNode.Elements().ToDictionary((XElement x) => x.Attribute("name").Value, (XElement x) => x.Value);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000042F4 File Offset: 0x000024F4
		private static IDictionary<string, ExplanationModel> TryParseStructuredExplanations(XElement rootNode)
		{
			IDictionary<string, ExplanationModel> result;
			if (rootNode == null)
			{
				result = null;
			}
			else
			{
				IEnumerable<XElement> source = rootNode.XPathSelectElements("lst");
				if (!source.Any<XElement>())
				{
					result = null;
				}
				else
				{
					Dictionary<string, ExplanationModel> dictionary = source.ToDictionary((XElement x) => x.FirstAttribute.Value, new Func<XElement, ExplanationModel>(DebugResponseParser<T>.ParseExplanationModel));
					result = dictionary;
				}
			}
			return result;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00004364 File Offset: 0x00002564
		private static ExplanationModel ParseExplanationModel(XElement item)
		{
			IEnumerable<XElement> source = item.XPathSelectElements("arr[@name='details']/lst");
			List<ExplanationModel> details = source.Select(new Func<XElement, ExplanationModel>(DebugResponseParser<T>.ParseExplanationModel)).ToList<ExplanationModel>();
			return DebugResponseParser<T>.CreateExplanationModel(item, details);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000043A4 File Offset: 0x000025A4
		private static ExplanationModel CreateExplanationModel(XElement item, ICollection<ExplanationModel> details)
		{
			bool match = bool.Parse(item.XPathSelectElement("bool[@name='match']").Value);
			string value = item.XPathSelectElement("str[@name='description']").Value;
			double value2 = double.Parse(item.XPathSelectElement("float[@name='value']").Value, CultureInfo.InvariantCulture);
			return new ExplanationModel(match, value2, value, details);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00004450 File Offset: 0x00002650
		private static IDictionary<string, double> ParseDocuments(XElement rootNode)
		{
			IDictionary<string, double> result;
			if (rootNode == null)
			{
				result = new Dictionary<string, double>();
			}
			else
			{
				IEnumerable<XElement> source = rootNode.Elements("lst");
				result = source.ToDictionary((XElement docNode) => docNode.Attribute("name").Value, (XElement docNode) => DebugResponseParser<T>.GetValue(docNode.Elements().FirstOrDefault<XElement>()));
			}
			return result;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000044CC File Offset: 0x000026CC
		private static double GetValue(XElement docNode)
		{
			double result;
			if (docNode == null)
			{
				result = 0.0;
			}
			else
			{
				double num = double.Parse(docNode.Value, CultureInfo.InvariantCulture);
				result = num;
			}
			return result;
		}
	}
}
