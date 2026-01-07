using System;
using System.Collections.Generic;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x0200010D RID: 269
	public class RequiredFieldsAreMappedRule : IValidationRule
	{
		// Token: 0x060005A2 RID: 1442 RVA: 0x00014478 File Offset: 0x00012678
		public IEnumerable<ValidationResult> Validate(Type documentType, SolrSchema solrSchema, IReadOnlyMappingManager mappingManager)
		{
			foreach (SolrField solrField in solrSchema.SolrFields)
			{
				if (solrField.IsRequired)
				{
					bool fieldFoundInMappingOrCopyFields = mappingManager.GetFields(documentType).ContainsKey(solrField.Name);
					if (!fieldFoundInMappingOrCopyFields)
					{
						foreach (SolrCopyField solrCopyField in solrSchema.SolrCopyFields)
						{
							if (solrCopyField.Destination.Equals(solrField.Name))
							{
								fieldFoundInMappingOrCopyFields = true;
								break;
							}
						}
					}
					if (!fieldFoundInMappingOrCopyFields)
					{
						yield return new ValidationError(string.Format("Required field '{0}' in the Solr schema is not mapped in type '{1}'.", solrField.Name, documentType.FullName));
					}
				}
			}
			yield break;
		}
	}
}
