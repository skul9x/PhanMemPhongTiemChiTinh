using System;

namespace SolrNet.Mapping.Validation.Rules
{
	// Token: 0x02000128 RID: 296
	public class StringSolrFieldTypeChecker : AbstractSolrFieldTypeChecker
	{
		// Token: 0x06000604 RID: 1540 RVA: 0x0001628C File Offset: 0x0001448C
		public StringSolrFieldTypeChecker() : base(new string[]
		{
			"solr.StrField",
			"solr.TextField"
		}, null)
		{
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x000162BC File Offset: 0x000144BC
		public override bool CanHandleType(Type propertyType)
		{
			return propertyType == typeof(string);
		}
	}
}
