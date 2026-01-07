using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using System.Xml.XPath;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200004B RID: 75
	public class ReplicationDetailsResponseParser<T> : ISolrAbstractResponseParser<T>, ISolrReplicationDetailsResponseParser
	{
		// Token: 0x0600014A RID: 330 RVA: 0x000046C4 File Offset: 0x000028C4
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			ReplicationDetailsResponse replicationDetailsResponse = this.Parse(xml);
			if (replicationDetailsResponse != null)
			{
				results.Header = replicationDetailsResponse.responseHeader;
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000046F0 File Offset: 0x000028F0
		public ReplicationDetailsResponse Parse(XDocument response)
		{
			ResponseHeader responseHeader = new ResponseHeader();
			string indexSize = string.Empty;
			string indexPath = string.Empty;
			string isMaster = string.Empty;
			string isSlave = string.Empty;
			long indexVersion = -1L;
			long generation = -1L;
			string text = null;
			string totalPercent = null;
			string timeRemaining = null;
			XElement xelement = response.XPathSelectElement("response/lst[@name='responseHeader']");
			ReplicationDetailsResponse result;
			if (xelement != null)
			{
				responseHeader = this.ParseHeader(xelement);
				XElement xelement2 = response.XPathSelectElement("response/lst[@name='details']/str[@name='indexSize']");
				if (xelement2 != null)
				{
					indexSize = xelement2.Value;
				}
				else
				{
					indexSize = string.Empty;
				}
				XElement xelement3 = response.XPathSelectElement("response/lst[@name='details']/str[@name='indexPath']");
				if (xelement3 != null)
				{
					indexPath = xelement3.Value;
				}
				else
				{
					indexPath = string.Empty;
				}
				XElement xelement4 = response.XPathSelectElement("response/lst[@name='details']/str[@name='isMaster']");
				if (xelement4 != null)
				{
					isMaster = xelement4.Value;
				}
				else
				{
					isMaster = string.Empty;
				}
				XElement xelement5 = response.XPathSelectElement("response/lst[@name='details']/str[@name='isSlave']");
				if (xelement5 != null)
				{
					isSlave = xelement5.Value;
				}
				else
				{
					isSlave = string.Empty;
				}
				XElement xelement6 = response.XPathSelectElement("response/lst[@name='details']/long[@name='indexVersion']");
				if (xelement6 != null)
				{
					indexVersion = long.Parse(xelement6.Value, CultureInfo.InvariantCulture.NumberFormat);
				}
				XElement xelement7 = response.XPathSelectElement("response/lst[@name='details']/long[@name='generation']");
				if (xelement7 != null)
				{
					generation = long.Parse(xelement7.Value, CultureInfo.InvariantCulture.NumberFormat);
				}
				XElement xelement8 = response.XPathSelectElement("response/lst[@name='details']/lst[@name='slave']");
				if (xelement8 != null)
				{
					XElement xelement9 = xelement8.XPathSelectElement("str[@name='isReplicating']");
					text = ((xelement9 == null) ? null : xelement9.Value);
					if (text != null && text.ToLower() == "true")
					{
						XElement xelement10 = xelement8.XPathSelectElement("str[@name='totalPercent']");
						totalPercent = ((xelement10 == null) ? null : xelement10.Value);
						XElement xelement11 = xelement8.XPathSelectElement("str[@name='timeRemaining']");
						timeRemaining = ((xelement11 == null) ? null : xelement11.Value);
					}
				}
				result = new ReplicationDetailsResponse(responseHeader, indexSize, indexPath, isMaster, isSlave, indexVersion, generation, text, totalPercent, timeRemaining);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00004914 File Offset: 0x00002B14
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
