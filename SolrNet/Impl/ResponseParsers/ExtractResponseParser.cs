using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000DE RID: 222
	public class ExtractResponseParser : ISolrExtractResponseParser
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x0000FE47 File Offset: 0x0000E047
		public ExtractResponseParser(ISolrHeaderResponseParser headerResponseParser)
		{
			this.headerResponseParser = headerResponseParser;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0000FE5C File Offset: 0x0000E05C
		public ExtractResponse Parse(XDocument response)
		{
			ResponseHeader responseHeader = this.headerResponseParser.Parse(response);
			XElement xelement = response.Element("response").Element("str");
			ExtractResponse extractResponse = new ExtractResponse(responseHeader)
			{
				Content = ((xelement != null) ? xelement.Value : null)
			};
			extractResponse.Metadata = this.ParseMetadata(response);
			return extractResponse;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0000FEF0 File Offset: 0x0000E0F0
		private List<ExtractField> ParseMetadata(XDocument response)
		{
			IEnumerable<XElement> enumerable = response.Element("response").Elements("lst").Where(X.AttrEq("name", "null_metadata")).SelectMany((XElement x) => x.Elements("att"));
			List<ExtractField> list = new List<ExtractField>(enumerable.Count<XElement>());
			foreach (XElement xelement in enumerable)
			{
				XAttribute xattribute = xelement.Attribute("name");
				if (xattribute == null)
				{
					throw new NotSupportedException("Metadata node has no name attribute: " + xelement);
				}
				XElement xelement2 = xelement.Element("str");
				string value;
				if (xelement2 != null)
				{
					value = xelement2.Value;
				}
				else
				{
					if (xelement.Element("null") == null)
					{
						throw new NotSupportedException("No support for metadata element type: " + xelement);
					}
					value = null;
				}
				list.Add(new ExtractField(xattribute.Value, value));
			}
			return list;
		}

		// Token: 0x040001A6 RID: 422
		private readonly ISolrHeaderResponseParser headerResponseParser;
	}
}
