using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000E4 RID: 228
	public class ResultsResponseParser<T> : ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x00010E9C File Offset: 0x0000F09C
		public ResultsResponseParser(ISolrDocumentResponseParser<T> docParser)
		{
			this.docParser = docParser;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00010F04 File Offset: 0x0000F104
		private static XElement GetMainResultNode(XDocument xml)
		{
			return xml.Element("response").Elements("result").FirstOrDefault(delegate(XElement e)
			{
				XAttribute xattribute = e.Attribute("name");
				return xattribute == null || string.IsNullOrEmpty(xattribute.Value) || xattribute.Value == "response";
			});
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00010FB4 File Offset: 0x0000F1B4
		private static XElement GetGroupResultNode(XDocument xml)
		{
			XElement xelement = xml.Element("response").Elements("lst").FirstOrDefault((XElement e) => e.Attribute("name").Value == "grouped");
			XElement result;
			if (xelement == null)
			{
				result = null;
			}
			else
			{
				result = xelement.Descendants().FirstOrDefault((XElement e) => e.Name == "result");
			}
			return result;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00011074 File Offset: 0x0000F274
		private static StartOrCursor.Cursor GetNextCursorMark(XDocument xml)
		{
			XElement xelement = xml.Element("response").Elements("str").FirstOrDefault((XElement e) => e.Attribute("name").Value == "nextCursorMark");
			StartOrCursor.Cursor result;
			if (xelement == null)
			{
				result = null;
			}
			else
			{
				result = new StartOrCursor.Cursor(xelement.Value);
			}
			return result;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000110E4 File Offset: 0x0000F2E4
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			XElement xelement = ResultsResponseParser<T>.GetMainResultNode(xml) ?? ResultsResponseParser<T>.GetGroupResultNode(xml);
			if (xelement != null)
			{
				results.NumFound = Convert.ToInt32(xelement.Attribute("numFound").Value);
				XAttribute xattribute = xelement.Attribute("maxScore");
				if (xattribute != null)
				{
					results.MaxScore = new double?(double.Parse(xattribute.Value, CultureInfo.InvariantCulture.NumberFormat));
				}
				results.AddRange(this.docParser.ParseResults(xelement));
				results.NextCursorMark = ResultsResponseParser<T>.GetNextCursorMark(xml);
			}
		}

		// Token: 0x040001AC RID: 428
		private readonly ISolrDocumentResponseParser<T> docParser;
	}
}
