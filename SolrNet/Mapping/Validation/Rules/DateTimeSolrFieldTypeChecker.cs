using System;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x02000116 RID: 278
	public class DateTimeSolrFieldTypeChecker : AbstractSolrFieldTypeChecker
	{
		// Token: 0x060005C3 RID: 1475 RVA: 0x00014E40 File Offset: 0x00013040
		public DateTimeSolrFieldTypeChecker() : base(new string[]
		{
			"solr.TrieDateField",
			"solr.DateField"
		}, new string[]
		{
			"solr.TextField",
			"solr.StrField"
		})
		{
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00014E88 File Offset: 0x00013088
		public override bool CanHandleType(Type propertyType)
		{
			return propertyType == typeof(DateTime) || propertyType == typeof(DateTime?);
		}
	}
}
