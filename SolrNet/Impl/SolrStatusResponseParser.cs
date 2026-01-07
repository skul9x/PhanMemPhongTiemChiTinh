using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;

namespace SolrNet.Impl
{
	// Token: 0x02000081 RID: 129
	public class SolrStatusResponseParser : ISolrStatusResponseParser
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x0000878C File Offset: 0x0000698C
		public List<CoreResult> Parse(XDocument xml)
		{
			XElement xelement = xml.XPathSelectElement("response/lst[@name='status']");
			List<CoreResult> result;
			if (xelement == null || !xelement.HasElements)
			{
				result = new List<CoreResult>();
			}
			else
			{
				List<CoreResult> list = xelement.Elements().Select(new Func<XElement, CoreResult>(SolrStatusResponseParser.ParseCore)).ToList<CoreResult>();
				result = list;
			}
			return result;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000087E4 File Offset: 0x000069E4
		private static CoreResult ParseCore(XElement node)
		{
			CoreResult coreResult = new CoreResult();
			foreach (XElement xelement in node.Elements())
			{
				string value = xelement.Value;
				string text = xelement.Attribute("name").Value.ToLower();
				switch (text)
				{
				case "name":
					if (!string.IsNullOrEmpty(value))
					{
						coreResult.Name = value;
					}
					break;
				case "isdefaultcore":
					coreResult.IsDefaultCore = bool.Parse(value);
					break;
				case "instancedir":
					if (!string.IsNullOrEmpty(value))
					{
						coreResult.InstanceDir = value;
					}
					break;
				case "datadir":
					if (!string.IsNullOrEmpty(value))
					{
						coreResult.DataDir = value;
					}
					break;
				case "starttime":
					if (!string.IsNullOrEmpty(value))
					{
						coreResult.StartTime = DateTime.Parse(value);
					}
					break;
				case "uptime":
					if (!string.IsNullOrEmpty(value))
					{
						coreResult.Uptime = long.Parse(value);
					}
					break;
				case "index":
					coreResult.Index = SolrStatusResponseParser.ParseCoreIndex(xelement);
					break;
				}
			}
			return coreResult;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000089C8 File Offset: 0x00006BC8
		private static CoreIndexResult ParseCoreIndex(XElement node)
		{
			CoreIndexResult coreIndexResult = new CoreIndexResult();
			foreach (XElement xelement in node.Elements())
			{
				string value = xelement.Value;
				string text = xelement.Attribute("name").Value.ToLower();
				switch (text)
				{
				case "numdocs":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.SearchableDocumentCount = long.Parse(value);
					}
					break;
				case "maxdoc":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.TotalDocumentCount = long.Parse(value);
					}
					break;
				case "version":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.Version = long.Parse(value);
					}
					break;
				case "segmentcount":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.SegmentCount = int.Parse(value);
					}
					break;
				case "current":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.IsCurrent = bool.Parse(value);
					}
					break;
				case "hasdeletions":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.HasDeletions = bool.Parse(value);
					}
					break;
				case "optimized":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.IsOptimized = bool.Parse(value);
					}
					break;
				case "directory":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.Directory = value;
					}
					break;
				case "lastmodified":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.LastModified = DateTime.Parse(value);
					}
					break;
				case "sizeinbytes":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.SizeInBytes = long.Parse(value);
					}
					break;
				case "size":
					if (!string.IsNullOrEmpty(value))
					{
						coreIndexResult.Size = value;
					}
					break;
				}
			}
			return coreIndexResult;
		}
	}
}
