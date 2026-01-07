using System;
using System.Xml.Linq;

namespace SolrNet.Schema
{
	// Token: 0x0200011B RID: 283
	public interface ISolrSchemaParser
	{
		// Token: 0x060005CE RID: 1486
		SolrSchema Parse(XDocument solrSchemaXml);
	}
}
