using System;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x02000118 RID: 280
	public class DoubleSolrFieldTypeChecker : AbstractSolrFieldTypeChecker
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x00015038 File Offset: 0x00013238
		public DoubleSolrFieldTypeChecker() : base(new string[]
		{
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

		// Token: 0x060005C9 RID: 1481 RVA: 0x00015088 File Offset: 0x00013288
		public override bool CanHandleType(Type propertyType)
		{
			return propertyType == typeof(double) || propertyType == typeof(double?);
		}
	}
}
