using System;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x020000A6 RID: 166
	public interface ISolrDocumentPropertyVisitor
	{
		// Token: 0x060003A7 RID: 935
		void Visit(object doc, string fieldName, XElement field);
	}
}
