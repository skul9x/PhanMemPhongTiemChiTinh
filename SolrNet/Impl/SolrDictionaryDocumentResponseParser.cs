using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x020000E9 RID: 233
	public class SolrDictionaryDocumentResponseParser : ISolrDocumentResponseParser<Dictionary<string, object>>
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x0001193B File Offset: 0x0000FB3B
		public SolrDictionaryDocumentResponseParser(ISolrFieldParser fieldParser)
		{
			this.fieldParser = fieldParser;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00011950 File Offset: 0x0000FB50
		public IList<Dictionary<string, object>> ParseResults(XElement parentNode)
		{
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			IList<Dictionary<string, object>> result;
			if (parentNode == null)
			{
				result = list;
			}
			else
			{
				IEnumerable<XElement> enumerable = parentNode.Elements("doc");
				foreach (XElement node in enumerable)
				{
					list.Add(this.ParseDocument(node));
				}
				result = list;
			}
			return result;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000119E4 File Offset: 0x0000FBE4
		public Dictionary<string, object> ParseDocument(XElement node)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (XElement xelement in node.Elements())
			{
				string value = xelement.Attribute("name").Value;
				dictionary[value] = this.fieldParser.Parse(xelement, typeof(object));
			}
			return dictionary;
		}

		// Token: 0x040001B6 RID: 438
		private readonly ISolrFieldParser fieldParser;
	}
}
