using System;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x02000119 RID: 281
	public class FloatSolrFieldTypeChecker : AbstractSolrFieldTypeChecker
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x000150C0 File Offset: 0x000132C0
		public FloatSolrFieldTypeChecker() : base(new string[]
		{
			"solr.TrieFloatField",
			"solr.FloatField",
			"solr.SortableFloatField",
			"solr.TrieDoubleField",
			"solr.SortableDoubleField",
			"solr.DoubleField"
		}, new string[]
		{
			"solr.TextField",
			"solr.StrField"
		})
		{
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00015128 File Offset: 0x00013328
		public override bool CanHandleType(Type propertyType)
		{
			return propertyType == typeof(float) || propertyType == typeof(float?);
		}
	}
}
