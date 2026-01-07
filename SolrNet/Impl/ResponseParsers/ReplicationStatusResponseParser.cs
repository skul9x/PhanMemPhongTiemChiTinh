using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using System.Xml.XPath;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200004D RID: 77
	public class ReplicationStatusResponseParser<T> : ISolrAbstractResponseParser<T>, ISolrReplicationStatusResponseParser
	{
		// Token: 0x06000152 RID: 338 RVA: 0x00004BDC File Offset: 0x00002DDC
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			ReplicationStatusResponse replicationStatusResponse = this.Parse(xml);
			if (replicationStatusResponse != null)
			{
				results.Header = replicationStatusResponse.responseHeader;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00004C08 File Offset: 0x00002E08
		public ReplicationStatusResponse Parse(XDocument response)
		{
			ResponseHeader responseHeader = new ResponseHeader();
			string status = string.Empty;
			string message = string.Empty;
			XElement xelement = response.XPathSelectElement("response/lst[@name='responseHeader']");
			ReplicationStatusResponse result;
			if (xelement != null)
			{
				responseHeader = this.ParseHeader(xelement);
				XElement xelement2 = response.XPathSelectElement("response/str[@name='status']");
				if (xelement2 != null)
				{
					status = xelement2.Value;
				}
				else
				{
					status = null;
				}
				XElement xelement3 = response.XPathSelectElement("response/str[@name='message']");
				if (xelement3 != null)
				{
					message = xelement3.Value;
				}
				else
				{
					message = null;
				}
				result = new ReplicationStatusResponse(responseHeader, status, message);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00004CA4 File Offset: 0x00002EA4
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
	}
}
