using System;
using System.Collections.Generic;
using SolrNet.Impl.FieldParsers;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x0200010C RID: 268
	public class MultivaluedMappedToCollectionRule : IValidationRule
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x0001412C File Offset: 0x0001232C
		public IEnumerable<ValidationResult> Validate(Type documentType, SolrSchema solrSchema, IReadOnlyMappingManager mappingManager)
		{
			CollectionFieldParser collectionFieldParser = new CollectionFieldParser(null);
			foreach (KeyValuePair<string, SolrFieldModel> prop in mappingManager.GetFields(documentType))
			{
				KeyValuePair<string, SolrFieldModel> keyValuePair = prop;
				SolrField solrField = solrSchema.FindSolrFieldByName(keyValuePair.Key);
				if (solrField != null)
				{
					CollectionFieldParser collectionFieldParser2 = collectionFieldParser;
					keyValuePair = prop;
					bool isCollection = collectionFieldParser2.CanHandleType(keyValuePair.Value.Property.PropertyType);
					if (solrField.IsMultiValued && !isCollection)
					{
						string format = "SolrField '{0}' is multivalued while property '{1}.{2}' is not mapped as a collection.";
						object name = solrField.Name;
						keyValuePair = prop;
						object declaringType = keyValuePair.Value.Property.DeclaringType;
						keyValuePair = prop;
						yield return new ValidationError(string.Format(format, name, declaringType, keyValuePair.Value.Property.Name));
					}
					else if (!solrField.IsMultiValued && isCollection)
					{
						string format2 = "SolrField '{0}' is not multivalued while property '{1}.{2}' is mapped as a collection.";
						object name2 = solrField.Name;
						keyValuePair = prop;
						object declaringType2 = keyValuePair.Value.Property.DeclaringType;
						keyValuePair = prop;
						yield return new ValidationError(string.Format(format2, name2, declaringType2, keyValuePair.Value.Property.Name));
					}
				}
			}
			yield break;
		}
	}
}
