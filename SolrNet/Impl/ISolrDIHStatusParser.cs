using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x0200008B RID: 139
	public interface ISolrDIHStatusParser
	{
		// Token: 0x06000315 RID: 789
		SolrDIHStatus Parse(XDocument solrDIHStatusXml);
	}
}
