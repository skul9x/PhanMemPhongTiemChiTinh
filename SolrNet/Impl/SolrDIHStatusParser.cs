using System;
using System.Xml.Linq;
using System.Xml.XPath;

namespace SolrNet.Impl
{
	// Token: 0x020000A0 RID: 160
	public class SolrDIHStatusParser : ISolrDIHStatusParser
	{
		// Token: 0x06000382 RID: 898 RVA: 0x0000B468 File Offset: 0x00009668
		public SolrDIHStatus Parse(XDocument solrDIHStatusXml)
		{
			SolrDIHStatus solrDIHStatus = new SolrDIHStatus();
			SolrDIHStatus result;
			if (solrDIHStatusXml == null)
			{
				result = solrDIHStatus;
			}
			else
			{
				foreach (XElement xelement in solrDIHStatusXml.Element("response").Elements("str"))
				{
					string value = xelement.Attribute("name").Value;
					if (value != null)
					{
						if (!(value == "status"))
						{
							if (value == "importResponse")
							{
								solrDIHStatus.ImportResponse = xelement.Value;
							}
						}
						else
						{
							value = xelement.Value;
							if (value != null)
							{
								if (!(value == "idle"))
								{
									if (value == "busy")
									{
										solrDIHStatus.Status = DIHStatus.BUSY;
									}
								}
								else
								{
									solrDIHStatus.Status = DIHStatus.IDLE;
								}
							}
						}
					}
				}
				foreach (XElement xelement in solrDIHStatusXml.XPathSelectElement("//lst[@name='statusMessages']").Elements())
				{
					string value = xelement.Attribute("name").Value;
					switch (value)
					{
					case "Time Elapsed":
					{
						string[] array = xelement.Value.Split(new char[]
						{
							':'
						});
						if (array.Length == 3)
						{
							solrDIHStatus.TimeElapsed = new TimeSpan(0, Convert.ToInt32(array[0]), Convert.ToInt32(array[1]), Convert.ToInt32(array[2].Split(new char[]
							{
								'.'
							})[0]), Convert.ToInt32(array[2].Split(new char[]
							{
								'.'
							})[1]));
						}
						break;
					}
					case "Total Requests made to DataSource":
						solrDIHStatus.TotalRequestToDataSource = Convert.ToInt32(xelement.Value);
						break;
					case "Total Rows Fetched":
						solrDIHStatus.TotalRowsFetched = Convert.ToInt32(xelement.Value);
						break;
					case "Total Documents Processed":
						solrDIHStatus.TotalDocumentsProcessed = Convert.ToInt32(xelement.Value);
						break;
					case "Total Documents Skipped":
						solrDIHStatus.TotalDocumentsSkipped = Convert.ToInt32(xelement.Value);
						break;
					case "Full Dump Started":
					{
						DateTime dateTime;
						if (DateTime.TryParse(xelement.Value, out dateTime))
						{
							solrDIHStatus.FullDumpStarted = dateTime;
						}
						break;
					}
					case "Committed":
					{
						DateTime dateTime;
						if (DateTime.TryParse(xelement.Value, out dateTime))
						{
							solrDIHStatus.Committed = dateTime;
						}
						break;
					}
					case "Optimized":
					{
						DateTime dateTime;
						if (DateTime.TryParse(xelement.Value, out dateTime))
						{
							solrDIHStatus.Optimized = dateTime;
						}
						break;
					}
					case "Total Documents Failed":
						solrDIHStatus.TotalDocumentsFailed = Convert.ToInt32(xelement.Value);
						break;
					case "Time taken ":
					{
						string[] array = xelement.Value.Split(new char[]
						{
							':'
						});
						if (array.Length == 3)
						{
							solrDIHStatus.TimeTaken = new TimeSpan(0, Convert.ToInt32(array[0]), Convert.ToInt32(array[1]), Convert.ToInt32(array[2].Split(new char[]
							{
								'.'
							})[0]), Convert.ToInt32(array[2].Split(new char[]
							{
								'.'
							})[1]));
						}
						break;
					}
					case "":
						solrDIHStatus.Summary = xelement.Value;
						break;
					}
				}
				result = solrDIHStatus;
			}
			return result;
		}
	}
}
