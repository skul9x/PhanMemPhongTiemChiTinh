using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000E6 RID: 230
	public class StatsResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x00011404 File Offset: 0x0000F604
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00011448 File Offset: 0x0000F648
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='stats']");
			if (xelement != null)
			{
				results.Stats = this.ParseStats(xelement, "stats_fields");
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00011480 File Offset: 0x0000F680
		public Dictionary<string, StatsResult> ParseStats(XElement node, string selector)
		{
			Dictionary<string, StatsResult> dictionary = new Dictionary<string, StatsResult>();
			XElement xelement = node.XPathSelectElement(string.Format("lst[@name='{0}']", selector));
			foreach (XElement xelement2 in xelement.Elements())
			{
				string value = xelement2.Attribute("name").Value;
				dictionary[value] = this.ParseStatsNode(xelement2);
			}
			return dictionary;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00011520 File Offset: 0x0000F720
		public IDictionary<string, Dictionary<string, StatsResult>> ParseFacetNode(XElement node)
		{
			Dictionary<string, Dictionary<string, StatsResult>> dictionary = new Dictionary<string, Dictionary<string, StatsResult>>();
			foreach (XElement xelement in node.Elements())
			{
				string value = xelement.Attribute("name").Value;
				dictionary[value] = this.ParseStats(xelement.Parent, value);
			}
			return dictionary;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000115B4 File Offset: 0x0000F7B4
		public StatsResult ParseStatsNode(XElement node)
		{
			StatsResult statsResult = new StatsResult();
			foreach (XElement xelement in node.Elements())
			{
				string value = xelement.Attribute("name").Value;
				string text = value;
				if (text == null)
				{
					goto IL_189;
				}
				if (<PrivateImplementationDetails>{F327EEF3-4E6C-491F-BB5E-6DB998C85E46}.$$method0x6000452-1 == null)
				{
					<PrivateImplementationDetails>{F327EEF3-4E6C-491F-BB5E-6DB998C85E46}.$$method0x6000452-1 = new Dictionary<string, int>(8)
					{
						{
							"min",
							0
						},
						{
							"max",
							1
						},
						{
							"sum",
							2
						},
						{
							"sumOfSquares",
							3
						},
						{
							"mean",
							4
						},
						{
							"stddev",
							5
						},
						{
							"count",
							6
						},
						{
							"missing",
							7
						}
					};
				}
				int num;
				if (!<PrivateImplementationDetails>{F327EEF3-4E6C-491F-BB5E-6DB998C85E46}.$$method0x6000452-1.TryGetValue(text, out num))
				{
					goto IL_189;
				}
				switch (num)
				{
				case 0:
					statsResult.Min = StatsResponseParser<T>.GetDoubleValue(xelement);
					break;
				case 1:
					statsResult.Max = StatsResponseParser<T>.GetDoubleValue(xelement);
					break;
				case 2:
					statsResult.Sum = StatsResponseParser<T>.GetDoubleValue(xelement);
					break;
				case 3:
					statsResult.SumOfSquares = StatsResponseParser<T>.GetDoubleValue(xelement);
					break;
				case 4:
					statsResult.Mean = StatsResponseParser<T>.GetDoubleValue(xelement);
					break;
				case 5:
					statsResult.StdDev = StatsResponseParser<T>.GetDoubleValue(xelement);
					break;
				case 6:
					statsResult.Count = Convert.ToInt64(xelement.Value, CultureInfo.InvariantCulture);
					break;
				case 7:
					statsResult.Missing = Convert.ToInt64(xelement.Value, CultureInfo.InvariantCulture);
					break;
				default:
					goto IL_189;
				}
				continue;
				IL_189:
				statsResult.FacetResults = this.ParseFacetNode(xelement);
			}
			return statsResult;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000117A4 File Offset: 0x0000F9A4
		private static double GetDoubleValue(XElement statNode)
		{
			double naN;
			if (!double.TryParse(statNode.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out naN))
			{
				naN = double.NaN;
			}
			return naN;
		}
	}
}
