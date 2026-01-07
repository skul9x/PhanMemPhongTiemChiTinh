using System;
using System.Collections.Generic;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x0200010A RID: 266
	public interface IValidationRule
	{
		// Token: 0x0600059A RID: 1434
		IEnumerable<ValidationResult> Validate(Type propertyType, SolrSchema solrSchema, IReadOnlyMappingManager mappingManager);
	}
}
