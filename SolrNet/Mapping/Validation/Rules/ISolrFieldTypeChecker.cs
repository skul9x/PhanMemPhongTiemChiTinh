using System;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x02000108 RID: 264
	public interface ISolrFieldTypeChecker
	{
		// Token: 0x06000595 RID: 1429
		ValidationResult Validate(SolrFieldType solrFieldType, string propertyName, Type propertyType);

		// Token: 0x06000596 RID: 1430
		bool CanHandleType(Type propertyType);
	}
}
