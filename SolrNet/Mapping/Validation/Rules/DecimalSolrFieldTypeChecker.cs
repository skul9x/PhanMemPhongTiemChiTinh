using System;
using System.Linq;
using System.Text.RegularExpressions;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x02000117 RID: 279
	public class DecimalSolrFieldTypeChecker : ISolrFieldTypeChecker
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x00014F10 File Offset: 0x00013110
		public ValidationResult Validate(SolrFieldType solrFieldType, string propertyName, Type propertyType)
		{
			ValidationResult result;
			if (new string[]
			{
				"solr.TextField",
				"solr.StrField"
			}.Any((string st) => st == solrFieldType.Type))
			{
				result = new ValidationWarning(string.Format("Property '{0}' of type '{1}' is mapped to a solr field of type '{2}'. These types are not fully compatible. You won't be able to use this field for range queries.", propertyName, propertyType.FullName, solrFieldType.Name));
			}
			else if (new string[]
			{
				"FloatField",
				"DoubleField"
			}.Any((string st) => Regex.IsMatch(solrFieldType.Type, st)))
			{
				result = new ValidationWarning(string.Format("Property '{0}' of type '{1}' is mapped to a solr field of type '{2}'. These types are not fully compatible. You might lose precision or get OverflowExceptions", propertyName, propertyType.FullName, solrFieldType.Name));
			}
			else
			{
				result = new ValidationError(string.Format("Property '{0}' of type '{1}' cannot be stored in solr field type '{2}'.", propertyName, propertyType.FullName, solrFieldType.Name));
			}
			return result;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00014FF8 File Offset: 0x000131F8
		public bool CanHandleType(Type propertyType)
		{
			return propertyType == typeof(decimal) || propertyType == typeof(decimal?);
		}
	}
}
