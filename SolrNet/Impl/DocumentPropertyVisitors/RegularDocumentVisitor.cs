using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Impl.DocumentPropertyVisitors
{
	// Token: 0x020000AA RID: 170
	public class RegularDocumentVisitor : ISolrDocumentPropertyVisitor
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x0000C044 File Offset: 0x0000A244
		public RegularDocumentVisitor(ISolrFieldParser parser, IReadOnlyMappingManager mapper)
		{
			this.parser = parser;
			this.mapper = mapper;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000C060 File Offset: 0x0000A260
		public void Visit(object doc, string fieldName, XElement field)
		{
			IDictionary<string, SolrFieldModel> fields = this.mapper.GetFields(doc.GetType());
			SolrFieldModel solrFieldModel;
			if (fields.TryGetValue(fieldName, out solrFieldModel))
			{
				if (solrFieldModel.Property.CanWrite)
				{
					if (this.parser.CanHandleSolrType(field.Name.LocalName) && this.parser.CanHandleType(solrFieldModel.Property.PropertyType))
					{
						object obj = this.parser.Parse(field, solrFieldModel.Property.PropertyType);
						try
						{
							solrFieldModel.Property.SetValue(doc, obj, null);
						}
						catch (ArgumentException innerException)
						{
							throw new ArgumentException(string.Format("Could not convert value '{0}' to property '{1}' of document type {2}", obj, solrFieldModel.Property.Name, solrFieldModel.Property.DeclaringType), innerException);
						}
					}
				}
			}
		}

		// Token: 0x04000181 RID: 385
		private readonly ISolrFieldParser parser;

		// Token: 0x04000182 RID: 386
		private readonly IReadOnlyMappingManager mapper;
	}
}
