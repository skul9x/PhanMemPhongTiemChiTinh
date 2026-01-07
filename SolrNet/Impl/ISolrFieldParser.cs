using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x02000050 RID: 80
	public interface ISolrFieldParser
	{
		// Token: 0x0600016D RID: 365
		bool CanHandleSolrType(string solrType);

		// Token: 0x0600016E RID: 366
		bool CanHandleType(Type t);

		// Token: 0x0600016F RID: 367
		object Parse(XElement field, Type t);
	}
}
