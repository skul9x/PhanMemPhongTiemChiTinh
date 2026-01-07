using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200007C RID: 124
	public class TermVectorResultsParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x0600029E RID: 670 RVA: 0x000072BC File Offset: 0x000054BC
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00007300 File Offset: 0x00005500
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='termVectors']");
			if (xelement != null)
			{
				results.TermVectorResults = this.ParseDocuments(xelement).ToList<TermVectorDocumentResult>();
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000075CC File Offset: 0x000057CC
		public IEnumerable<TermVectorDocumentResult> ParseDocuments(XElement rootNode)
		{
			IEnumerable<XElement> docNodes = rootNode.Elements("lst");
			foreach (XElement docNode in docNodes)
			{
				string docNodeName = docNode.Attribute("name").Value;
				if (!(docNodeName == "warnings"))
				{
					if (!(docNodeName == "uniqueKeyFieldName"))
					{
						yield return TermVectorResultsParser<T>.ParseDoc(docNode);
					}
				}
			}
			yield break;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00007638 File Offset: 0x00005838
		private static TermVectorDocumentResult ParseDoc(XElement docNode)
		{
			IEnumerable<XElement> source = docNode.Elements();
			string uniqueKey = (from x in source.Where(X.AttrEq("name", "uniqueKey"))
			select x.Value).FirstOrDefault<string>();
			List<TermVectorResult> termVector = (from x in source
			where !X.AttrEq("name", "uniqueKey")(x)
			select x).SelectMany(new Func<XElement, IEnumerable<TermVectorResult>>(TermVectorResultsParser<T>.ParseField)).ToList<TermVectorResult>();
			return new TermVectorDocumentResult(uniqueKey, termVector);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00007710 File Offset: 0x00005910
		private static IEnumerable<TermVectorResult> ParseField(XElement fieldNode)
		{
			return from termNode in fieldNode.Elements()
			select TermVectorResultsParser<T>.ParseTerm(termNode, fieldNode.Attribute("name").Value);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000079AC File Offset: 0x00005BAC
		private static TermVectorResult ParseTerm(XElement termNode, string fieldName)
		{
			var source = (from e in termNode.Elements()
			select new
			{
				name = e.Attribute("name").Value,
				value = e.Value
			}).ToList();
			int? tf = (from x in source
			where x.name == "tf"
			select new int?(int.Parse(x.value))).FirstOrDefault<int?>();
			int? df = (from x in source
			where x.name == "df"
			select new int?(int.Parse(x.value))).FirstOrDefault<int?>();
			double? tfIdf = (from x in source
			where x.name == "tf-idf"
			select new double?(double.Parse(x.value, CultureInfo.InvariantCulture.NumberFormat))).FirstOrDefault<double?>();
			List<Offset> offsets = termNode.Elements().SelectMany(new Func<XElement, IEnumerable<Offset>>(TermVectorResultsParser<T>.ParseOffsets)).ToList<Offset>();
			List<int> positions = termNode.Elements().SelectMany(new Func<XElement, IEnumerable<int>>(TermVectorResultsParser<T>.ParsePositions)).ToList<int>();
			return new TermVectorResult(fieldName, termNode.Attribute("name").Value, tf, df, tfIdf, offsets, positions);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00007BA0 File Offset: 0x00005DA0
		private static IEnumerable<int> ParsePositions(XElement valueNode)
		{
			return from e in new XElement[]
			{
				valueNode
			}
			where e.Attribute("name").Value == "positions"
			from p in e.Elements()
			select int.Parse(p.Value);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x000081BC File Offset: 0x000063BC
		private static IEnumerable<Offset> ParseOffsets(XElement valueNode)
		{
			return from e in new XElement[]
			{
				valueNode
			}
			where e.Attribute("name").Value == "offsets"
			let startEnd = e.Elements()
			let start = startEnd.FirstOrDefault((XElement x) => x.Attribute("name").Value == "start")
			let end = startEnd.FirstOrDefault((XElement x) => x.Attribute("name").Value == "end")
			where start != null
			where end != null
			select new Offset(int.Parse(start.Value), int.Parse(end.Value));
		}
	}
}
