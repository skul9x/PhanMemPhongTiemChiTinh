using System;
using System.Collections.Generic;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation
{
	// Token: 0x02000114 RID: 276
	public interface IMappingValidator
	{
		// Token: 0x060005C0 RID: 1472
		IEnumerable<ValidationResult> EnumerateValidationResults(Type documentType, SolrSchema schema);
	}
}
