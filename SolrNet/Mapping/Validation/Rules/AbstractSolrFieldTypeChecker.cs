using System;
using System.Collections.Generic;
using SolrNet.Schema;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x02000109 RID: 265
	public abstract class AbstractSolrFieldTypeChecker : ISolrFieldTypeChecker
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x000137AC File Offset: 0x000119AC
		protected AbstractSolrFieldTypeChecker(ICollection<string> safeTypes, ICollection<string> warningTypes)
		{
			this.safeTypes = safeTypes;
			this.warningTypes = warningTypes;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000137C8 File Offset: 0x000119C8
		public virtual ValidationResult Validate(SolrFieldType solrFieldType, string propertyName, Type propertyType)
		{
			ValidationResult result;
			if (this.safeTypes != null && this.safeTypes.Contains(solrFieldType.Type))
			{
				result = null;
			}
			else if (this.warningTypes != null && this.warningTypes.Contains(solrFieldType.Type))
			{
				result = new ValidationWarning(string.Format("Property '{0}' of type '{1}' is mapped to a solr field of type '{2}'. These types are not fully compatible.", propertyName, propertyType.FullName, solrFieldType.Name));
			}
			else
			{
				result = new ValidationError(string.Format("Property '{0}' of type '{1}' cannot be stored in solr field type '{2}'.", propertyName, propertyType.FullName, solrFieldType.Name));
			}
			return result;
		}

		// Token: 0x06000599 RID: 1433
		public abstract bool CanHandleType(Type propertyType);

		// Token: 0x04000205 RID: 517
		protected readonly ICollection<string> safeTypes;

		// Token: 0x04000206 RID: 518
		protected readonly ICollection<string> warningTypes;
	}
}
