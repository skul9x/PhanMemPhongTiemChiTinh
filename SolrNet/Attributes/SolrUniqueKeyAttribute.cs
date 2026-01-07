using System;

namespace SolrNet.Attributes
{
	// Token: 0x0200013C RID: 316
	[AttributeUsage(AttributeTargets.Property)]
	public class SolrUniqueKeyAttribute : SolrFieldAttribute
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x0001CF4F File Offset: 0x0001B14F
		public SolrUniqueKeyAttribute()
		{
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0001CF5A File Offset: 0x0001B15A
		public SolrUniqueKeyAttribute(string fieldName) : base(fieldName)
		{
		}
	}
}
