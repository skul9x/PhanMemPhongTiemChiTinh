using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000DF RID: 223
	public class CollapseResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000469 RID: 1129 RVA: 0x00010058 File Offset: 0x0000E258
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			if (results is SolrQueryResults<T>)
			{
				this.Parse(xml, (SolrQueryResults<T>)results);
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00010084 File Offset: 0x0000E284
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.Element("response").Elements("lst").FirstOrDefault(X.AttrEq("name", "collapse_counts"));
			if (xelement != null)
			{
				string value = xelement.Elements("str").First(X.AttrEq("name", "field")).Value;
				results.Collapsing = new CollapseResults
				{
					CollapsedDocuments = CollapseResponseParser<T>.ParseCollapsedResults(xelement).ToArray<CollapsedDocument>(),
					Field = value
				};
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000101C8 File Offset: 0x0000E3C8
		public static IEnumerable<CollapsedDocument> ParseCollapsedResults(XElement node)
		{
			IEnumerable<XElement> source = node.Elements("lst").Where(X.AttrEq("name", "results")).Elements<XElement>();
			return source.Select(delegate(XElement docNode)
			{
				string value = docNode.Elements("str").First(X.AttrEq("name", "fieldValue")).Value;
				string value2 = docNode.Elements("int").First(X.AttrEq("name", "collapseCount")).Value;
				int collapseCount = int.Parse(value2);
				return new CollapsedDocument
				{
					Id = docNode.Attribute("name").Value,
					FieldValue = value,
					CollapseCount = collapseCount
				};
			});
		}
	}
}
