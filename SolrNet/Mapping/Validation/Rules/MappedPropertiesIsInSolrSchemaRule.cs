using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x0200010B RID: 267
	public class MappedPropertiesIsInSolrSchemaRule : IValidationRule
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00013864 File Offset: 0x00011A64
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x0001387B File Offset: 0x00011A7B
		public ICollection<string> IgnoredFieldNames { get; set; }

		// Token: 0x0600059D RID: 1437 RVA: 0x00013884 File Offset: 0x00011A84
		public MappedPropertiesIsInSolrSchemaRule()
		{
			this.IgnoredFieldNames = new string[]
			{
				"score",
				"geo_distance"
			};
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00013D08 File Offset: 0x00011F08
		public IEnumerable<ValidationResult> Validate(Type documentType, SolrSchema solrSchema, IReadOnlyMappingManager mappingManager)
		{
			foreach (SolrFieldModel mappedField in mappingManager.GetFields(documentType).Values)
			{
				SolrFieldModel field = mappedField;
				if (this.IgnoredFieldNames == null || !this.IgnoredFieldNames.Any((string f) => f == field.FieldName))
				{
					if (!field.FieldName.Contains("*"))
					{
						bool fieldFoundInSolrSchema = false;
						foreach (SolrField solrField in solrSchema.SolrFields)
						{
							if (solrField.Name.Equals(field.FieldName))
							{
								fieldFoundInSolrSchema = true;
								break;
							}
						}
						if (!fieldFoundInSolrSchema)
						{
							foreach (SolrDynamicField solrDynamicField in solrSchema.SolrDynamicFields)
							{
								if (this.IsGlobMatch(solrDynamicField.Name, field.FieldName))
								{
									fieldFoundInSolrSchema = true;
									break;
								}
							}
						}
						if (!fieldFoundInSolrSchema)
						{
							yield return new ValidationError(string.Format("No matching SolrField or DynamicField '{0}' found in the Solr schema for document property '{1}' in type '{2}'.", field.FieldName, field.Property.Name, documentType.FullName));
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00013D40 File Offset: 0x00011F40
		private bool IsGlobMatch(string pattern, string input)
		{
			pattern = "^" + Regex.Escape(pattern).Replace("\\*", ".*") + "$";
			Regex regex = new Regex(pattern);
			return regex.Match(input).Success;
		}
	}
}
