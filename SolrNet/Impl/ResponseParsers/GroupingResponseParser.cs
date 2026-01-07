using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x02000095 RID: 149
	public class GroupingResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000337 RID: 823 RVA: 0x00009FC0 File Offset: 0x000081C0
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000A002 File Offset: 0x00008202
		public GroupingResponseParser(ISolrDocumentResponseParser<T> docParser)
		{
			this.docParser = docParser;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000A498 File Offset: 0x00008698
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.Element("response").Elements("lst").FirstOrDefault(X.AttrEq("name", "grouped"));
			if (xelement != null)
			{
				var source = from groupNode in xelement.Elements()
				let groupName = groupNode.Attribute("name").Value
				let groupResults = this.ParseGroupedResults(groupNode)
				select new
				{
					groupName,
					groupResults
				};
				results.Grouping = source.ToDictionary(x => x.groupName, x => x.groupResults);
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000A598 File Offset: 0x00008798
		public GroupedResults<T> ParseGroupedResults(XElement groupNode)
		{
			XElement xelement = groupNode.Elements("int").FirstOrDefault(X.AttrEq("name", "ngroups"));
			int matches = int.Parse(groupNode.Elements("int").First(X.AttrEq("name", "matches")).Value);
			return new GroupedResults<T>
			{
				Groups = this.ParseGroup(groupNode).ToList<Group<T>>(),
				Matches = matches,
				Ngroups = ((xelement == null) ? null : new int?(int.Parse(xelement.Value)))
			};
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000AE58 File Offset: 0x00009058
		public IEnumerable<Group<T>> ParseGroup(XElement node)
		{
			return from docNode in node.Elements("arr").Where(X.AttrEq("name", "groups")).Elements<XElement>()
			let groupValueNode = docNode.Elements().FirstOrDefault(X.AttrEq("name", "groupValue"))
			where groupValueNode != null
			let groupValue = (groupValueNode.Name == "null") ? "UNMATCHED" : groupValueNode.Value
			let resultNode = docNode.Elements("result").First(X.AttrEq("name", "doclist"))
			let numFound = Convert.ToInt32(resultNode.Attribute("numFound").Value)
			let docs = this.docParser.ParseResults(resultNode).ToList<T>()
			select new Group<T>
			{
				GroupValue = groupValue,
				Documents = docs,
				NumFound = numFound
			};
		}

		// Token: 0x0400014F RID: 335
		private readonly ISolrDocumentResponseParser<T> docParser;
	}
}
