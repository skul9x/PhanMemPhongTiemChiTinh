using System;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x0200011C RID: 284
	public class LongSolrFieldTypeChecker : AbstractSolrFieldTypeChecker
	{
		// Token: 0x060005CF RID: 1487 RVA: 0x000151E8 File Offset: 0x000133E8
		public LongSolrFieldTypeChecker() : base(new string[]
		{
			"solr.TrieLongField",
			"solr.LongField",
			"solr.SortableLongField"
		}, new string[]
		{
			"solr.TextField",
			"solr.StrField"
		})
		{
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00015238 File Offset: 0x00013438
		public override bool CanHandleType(Type propertyType)
		{
			return propertyType == typeof(long) || propertyType == typeof(long?);
		}
	}
}
