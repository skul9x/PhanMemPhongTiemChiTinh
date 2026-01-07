using System;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x02000115 RID: 277
	public class BoolSolrFieldTypeChecker : AbstractSolrFieldTypeChecker
	{
		// Token: 0x060005C1 RID: 1473 RVA: 0x00014DC8 File Offset: 0x00012FC8
		public BoolSolrFieldTypeChecker() : base(new string[]
		{
			"solr.BoolField"
		}, new string[]
		{
			"solr.TextField",
			"solr.StrField"
		})
		{
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00014E08 File Offset: 0x00013008
		public override bool CanHandleType(Type propertyType)
		{
			return propertyType == typeof(bool) || propertyType == typeof(bool?);
		}
	}
}
