using System;
using System.Collections.Generic;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x0200011D RID: 285
	public class MappingTypesAreCompatibleWithSolrTypesRule : IValidationRule
	{
		// Token: 0x060005D1 RID: 1489 RVA: 0x00015270 File Offset: 0x00013470
		public MappingTypesAreCompatibleWithSolrTypesRule(ISolrFieldTypeChecker[] fieldTypeCheckers)
		{
			this.fieldTypeCheckers = fieldTypeCheckers;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00015608 File Offset: 0x00013808
		public IEnumerable<ValidationResult> Validate(Type documentType, SolrSchema solrSchema, IReadOnlyMappingManager mappingManager)
		{
			foreach (KeyValuePair<string, SolrFieldModel> x in mappingManager.GetFields(documentType))
			{
				KeyValuePair<string, SolrFieldModel> keyValuePair = x;
				SolrField solrField = solrSchema.FindSolrFieldByName(keyValuePair.Key);
				if (solrField != null)
				{
					foreach (ISolrFieldTypeChecker checker in this.fieldTypeCheckers)
					{
						ISolrFieldTypeChecker solrFieldTypeChecker = checker;
						keyValuePair = x;
						if (solrFieldTypeChecker.CanHandleType(keyValuePair.Value.Property.PropertyType))
						{
							ISolrFieldTypeChecker solrFieldTypeChecker2 = checker;
							SolrFieldType type = solrField.Type;
							keyValuePair = x;
							string name = keyValuePair.Value.Property.Name;
							keyValuePair = x;
							ValidationResult i = solrFieldTypeChecker2.Validate(type, name, keyValuePair.Value.Property.PropertyType);
							if (i != null)
							{
								yield return i;
							}
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x04000216 RID: 534
		private readonly ISolrFieldTypeChecker[] fieldTypeCheckers;
	}
}
