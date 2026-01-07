using System;
using System.Xml.Linq;

namespace SolrNet.Impl.DocumentPropertyVisitors
{
	// Token: 0x020000A8 RID: 168
	public class DefaultDocumentVisitor : ISolrDocumentPropertyVisitor
	{
		// Token: 0x060003AA RID: 938 RVA: 0x0000BCA0 File Offset: 0x00009EA0
		public DefaultDocumentVisitor(IReadOnlyMappingManager mapper, ISolrFieldParser parser)
		{
			this.visitor = new AggregateDocumentVisitor(new ISolrDocumentPropertyVisitor[]
			{
				new RegularDocumentVisitor(parser, mapper),
				new GenericDictionaryDocumentVisitor(mapper, parser)
			});
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000BCDD File Offset: 0x00009EDD
		public void Visit(object doc, string fieldName, XElement field)
		{
			this.visitor.Visit(doc, fieldName, field);
		}

		// Token: 0x0400017C RID: 380
		private readonly AggregateDocumentVisitor visitor;
	}
}
