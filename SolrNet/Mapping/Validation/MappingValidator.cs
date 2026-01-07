using System;
using System.Collections.Generic;
using SolrNet.Mapping.Validation.Rules;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation
{
	// Token: 0x02000126 RID: 294
	public class MappingValidator : IMappingValidator
	{
		// Token: 0x06000600 RID: 1536 RVA: 0x00015AE6 File Offset: 0x00013CE6
		public MappingValidator(IReadOnlyMappingManager mappingManager, IValidationRule[] rules)
		{
			this.mappingManager = mappingManager;
			this.rules = rules;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00015DD8 File Offset: 0x00013FD8
		public IEnumerable<ValidationResult> EnumerateValidationResults(Type documentType, SolrSchema schema)
		{
			foreach (IValidationRule rule in this.rules)
			{
				IEnumerable<ValidationResult> items = rule.Validate(documentType, schema, this.mappingManager);
				foreach (ValidationResult i in items)
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x04000229 RID: 553
		private readonly IReadOnlyMappingManager mappingManager;

		// Token: 0x0400022A RID: 554
		private readonly IValidationRule[] rules;
	}
}
