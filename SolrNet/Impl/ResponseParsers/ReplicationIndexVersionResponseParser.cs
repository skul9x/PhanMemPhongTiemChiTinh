using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using System.Xml.XPath;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200004C RID: 76
	public class ReplicationIndexVersionResponseParser<T> : ISolrAbstractResponseParser<T>, ISolrReplicationIndexVersionResponseParser
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00004A0C File Offset: 0x00002C0C
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			ReplicationIndexVersionResponse replicationIndexVersionResponse = this.Parse(xml);
			if (replicationIndexVersionResponse != null)
			{
				results.Header = replicationIndexVersionResponse.responseHeader;
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00004A38 File Offset: 0x00002C38
		public ReplicationIndexVersionResponse Parse(XDocument response)
		{
			ResponseHeader responseHeader = new ResponseHeader();
			long indexVersion = -1L;
			long generation = -1L;
			XElement xelement = response.XPathSelectElement("response/lst[@name='responseHeader']");
			ReplicationIndexVersionResponse result;
			if (xelement != null)
			{
				responseHeader = this.ParseHeader(xelement);
				XElement xelement2 = response.XPathSelectElement("response/long[@name='indexversion']");
				if (xelement2 != null)
				{
					indexVersion = long.Parse(xelement2.Value, CultureInfo.InvariantCulture.NumberFormat);
				}
				XElement xelement3 = response.XPathSelectElement("response/long[@name='generation']");
				if (xelement3 != null)
				{
					generation = long.Parse(xelement3.Value, CultureInfo.InvariantCulture.NumberFormat);
				}
				result = new ReplicationIndexVersionResponse(responseHeader, indexVersion, generation);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00004AE4 File Offset: 0x00002CE4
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
