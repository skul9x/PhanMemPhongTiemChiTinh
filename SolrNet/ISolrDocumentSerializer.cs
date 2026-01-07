using System;
using System.Xml.Linq;

namespace SolrNet
{
	// Token: 0x020000EA RID: 234
	public interface ISolrDocumentSerializer<in T>
	{
		// Token: 0x060004A9 RID: 1193
		XElement Serialize(T doc, double? boost);
	}
}
