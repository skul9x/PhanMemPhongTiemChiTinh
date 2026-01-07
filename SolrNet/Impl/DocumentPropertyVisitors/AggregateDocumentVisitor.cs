using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Impl.DocumentPropertyVisitors
{
	// Token: 0x020000A7 RID: 167
	public class AggregateDocumentVisitor : ISolrDocumentPropertyVisitor
	{
		// Token: 0x060003A8 RID: 936 RVA: 0x0000BC2C File Offset: 0x00009E2C
		public AggregateDocumentVisitor(IEnumerable<ISolrDocumentPropertyVisitor> visitors)
		{
			this.visitors = visitors;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000BC40 File Offset: 0x00009E40
		public void Visit(object doc, string fieldName, XElement field)
		{
			foreach (ISolrDocumentPropertyVisitor solrDocumentPropertyVisitor in this.visitors)
			{
				solrDocumentPropertyVisitor.Visit(doc, fieldName, field);
			}
		}

		// Token: 0x0400017B RID: 379
		private readonly IEnumerable<ISolrDocumentPropertyVisitor> visitors;
	}
}
