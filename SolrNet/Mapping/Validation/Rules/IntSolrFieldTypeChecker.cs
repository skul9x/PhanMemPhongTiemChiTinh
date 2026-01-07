using System;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x0200011A RID: 282
	public class IntSolrFieldTypeChecker : AbstractSolrFieldTypeChecker
	{
		// Token: 0x060005CC RID: 1484 RVA: 0x00015160 File Offset: 0x00013360
		public IntSolrFieldTypeChecker() : base(new string[]
		{
			"solr.TrieIntField",
			"solr.IntField",
			"solr.SortableIntField"
		}, new string[]
		{
			"solr.TextField",
			"solr.StrField"
		})
		{
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x000151B0 File Offset: 0x000133B0
		public override bool CanHandleType(Type propertyType)
		{
			return propertyType == typeof(int) || propertyType == typeof(int?);
		}
	}
}
