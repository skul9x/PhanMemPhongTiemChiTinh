using System;
using System.Collections.Generic;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x0200010E RID: 270
	public class UniqueKeyMatchesMappingRule : IValidationRule
	{
		// Token: 0x060005A4 RID: 1444 RVA: 0x00014754 File Offset: 0x00012954
		public IEnumerable<ValidationResult> Validate(Type documentType, SolrSchema solrSchema, IReadOnlyMappingManager mappingManager)
		{
			SolrFieldModel mappedKey = mappingManager.GetUniqueKey(documentType);
			if (mappedKey != null || solrSchema.UniqueKey != null)
			{
				if (mappedKey == null && solrSchema.UniqueKey != null)
				{
					yield return new ValidationWarning(string.Format("Solr schema has unique key field '{0}' but mapped type '{1}' doesn't have a declared unique key", solrSchema.UniqueKey, documentType));
				}
				else if (mappedKey != null && solrSchema.UniqueKey == null)
				{
					yield return new ValidationError(string.Format("Type '{0}' has a declared unique key '{1}' but Solr schema doesn't have a unique key", documentType, mappedKey.FieldName));
				}
				else if (!mappedKey.FieldName.Equals(solrSchema.UniqueKey))
				{
					yield return new ValidationError(string.Format("Solr schema unique key '{0}' does not match document unique key '{1}' in type '{2}'.", solrSchema.UniqueKey, mappedKey, documentType));
				}
			}
			yield break;
		}
	}
}
