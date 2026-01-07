using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using System.Xml.XPath;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x020000E1 RID: 225
	public class HeaderResponseParser<T> : ISolrAbstractResponseParser<T>, ISolrHeaderResponseParser
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x000109B8 File Offset: 0x0000EBB8
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			ResponseHeader responseHeader = this.Parse(xml);
			if (responseHeader != null)
			{
				results.Header = responseHeader;
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000109E0 File Offset: 0x0000EBE0
		public ResponseHeader ParseHeader(XElement node)
		{
			ResponseHeader responseHeader = new ResponseHeader();
			responseHeader.Status = int.Parse(node.XPathSelectElement("int[@name='status']").Value, CultureInfo.InvariantCulture.NumberFormat);
			responseHeader.QTime = int.Parse(node.XPathSelectElement("int[@name='QTime']").Value, CultureInfo.InvariantCulture.NumberFormat);
			responseHeader.Params = new Dictionary<string, string>();
			IEnumerable<XElement> enumerable = node.XPathSelectElements("lst[@name='params']/str");
			foreach (XElement xelement in enumerable)
			{
				responseHeader.Params[xelement.Attribute("name").Value] = xelement.Value;
			}
			return responseHeader;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00010AD0 File Offset: 0x0000ECD0
		public ResponseHeader Parse(XDocument response)
		{
			XElement xelement = response.XPathSelectElement("response/lst[@name='responseHeader']");
			ResponseHeader result;
			if (xelement != null)
			{
				result = this.ParseHeader(xelement);
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
