using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Impl.FieldParsers;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000E0 RID: 224
	public class FacetsResponseParser<T> : ISolrAbstractResponseParser<T>
	{
		// Token: 0x0600046E RID: 1134 RVA: 0x00010234 File Offset: 0x0000E434
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			XElement xelement = xml.Element("response").Elements("lst").FirstOrDefault(X.AttrEq("name", "facet_counts"));
			if (xelement != null)
			{
				results.FacetQueries = this.ParseFacetQueries(xelement);
				results.FacetFields = this.ParseFacetFields(xelement);
				results.FacetDates = this.ParseFacetDates(xelement);
				results.FacetPivots = this.ParseFacetPivots(xelement);
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x000102B8 File Offset: 0x0000E4B8
		public IDictionary<string, int> ParseFacetQueries(XElement node)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			IEnumerable<XElement> enumerable = node.Elements("lst").Where(X.AttrEq("name", "facet_queries")).Elements<XElement>();
			foreach (XElement xelement in enumerable)
			{
				string value = xelement.Attribute("name").Value;
				int value2 = Convert.ToInt32(xelement.Value);
				dictionary[value] = value2;
			}
			return dictionary;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001038C File Offset: 0x0000E58C
		public IDictionary<string, ICollection<KeyValuePair<string, int>>> ParseFacetFields(XElement node)
		{
			Dictionary<string, ICollection<KeyValuePair<string, int>>> dictionary = new Dictionary<string, ICollection<KeyValuePair<string, int>>>();
			IEnumerable<XElement> enumerable = node.Elements("lst").Where(X.AttrEq("name", "facet_fields")).SelectMany((XElement x) => x.Elements());
			foreach (XElement xelement in enumerable)
			{
				string value = xelement.Attribute("name").Value;
				List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
				foreach (XElement xelement2 in xelement.Elements())
				{
					XAttribute xattribute = xelement2.Attribute("name");
					string key = (xattribute == null) ? "" : xattribute.Value;
					int value2 = Convert.ToInt32(xelement2.Value);
					list.Add(new KeyValuePair<string, int>(key, value2));
				}
				dictionary[value] = list;
			}
			return dictionary;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x000104F8 File Offset: 0x0000E6F8
		public IDictionary<string, DateFacetingResult> ParseFacetDates(XElement node)
		{
			Dictionary<string, DateFacetingResult> dictionary = new Dictionary<string, DateFacetingResult>();
			IEnumerable<XElement> enumerable = node.Elements("lst").Where(X.AttrEq("name", "facet_dates"));
			if (enumerable != null)
			{
				foreach (XElement xelement in enumerable.Elements<XElement>())
				{
					string value = xelement.Attribute("name").Value;
					dictionary[value] = this.ParseDateFacetingNode(xelement);
				}
			}
			return dictionary;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000105B8 File Offset: 0x0000E7B8
		public DateFacetingResult ParseDateFacetingNode(XElement node)
		{
			DateFacetingResult dateFacetingResult = new DateFacetingResult();
			IntFieldParser intFieldParser = new IntFieldParser();
			foreach (XElement xelement in node.Elements())
			{
				string value = xelement.Attribute("name").Value;
				string text = value;
				if (text == null)
				{
					goto IL_8D;
				}
				if (!(text == "gap"))
				{
					if (!(text == "end"))
					{
						goto IL_8D;
					}
					dateFacetingResult.End = DateTimeFieldParser.ParseDate(xelement.Value);
				}
				else
				{
					dateFacetingResult.Gap = xelement.Value;
				}
				continue;
				IL_8D:
				if (!(xelement.Name != "int"))
				{
					int value2 = (int)intFieldParser.Parse(xelement, typeof(int));
					if (value == FacetDateOther.After.ToString())
					{
						dateFacetingResult.OtherResults[FacetDateOther.After] = value2;
					}
					else if (value == FacetDateOther.Before.ToString())
					{
						dateFacetingResult.OtherResults[FacetDateOther.Before] = value2;
					}
					else if (value == FacetDateOther.Between.ToString())
					{
						dateFacetingResult.OtherResults[FacetDateOther.Between] = value2;
					}
					else
					{
						DateTime key = DateTimeFieldParser.ParseDate(value);
						dateFacetingResult.DateResults.Add(KV.Create<DateTime, int>(key, value2));
					}
				}
			}
			return dateFacetingResult;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00010784 File Offset: 0x0000E984
		public IDictionary<string, IList<Pivot>> ParseFacetPivots(XElement node)
		{
			Dictionary<string, IList<Pivot>> dictionary = new Dictionary<string, IList<Pivot>>();
			IEnumerable<XElement> source = node.Elements("lst").Where(X.AttrEq("name", "facet_pivot"));
			foreach (XElement xelement in source.Elements<XElement>())
			{
				string value = xelement.Attribute("name").Value;
				dictionary[value] = xelement.Elements("lst").Select(new Func<XElement, Pivot>(this.ParsePivotNode)).ToArray<Pivot>();
			}
			return dictionary;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00010858 File Offset: 0x0000EA58
		public Pivot ParsePivotNode(XElement node)
		{
			Pivot pivot = new Pivot();
			pivot.Field = node.Elements("str").First(X.AttrEq("name", "field")).Value;
			pivot.Value = node.Elements().First(X.AttrEq("name", "value")).Value;
			pivot.Count = int.Parse(node.Elements("int").First(X.AttrEq("name", "count")).Value);
			List<XElement> list = node.Elements("arr").Where(X.AttrEq("name", "pivot")).ToList<XElement>();
			if (list.Count > 0)
			{
				pivot.HasChildPivots = true;
				pivot.ChildPivots = new List<Pivot>();
				foreach (XElement node2 in list.Elements<XElement>())
				{
					pivot.ChildPivots.Add(this.ParsePivotNode(node2));
				}
			}
			return pivot;
		}
	}
}
