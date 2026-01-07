using System;

namespace SolrNet.Attributes
{
	// Token: 0x0200012D RID: 301
	[AttributeUsage(AttributeTargets.Property)]
	public class SolrFieldAttribute : Attribute
	{
		// Token: 0x0600064C RID: 1612 RVA: 0x0001C51D File Offset: 0x0001A71D
		public SolrFieldAttribute()
		{
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001C528 File Offset: 0x0001A728
		public SolrFieldAttribute(string fieldName)
		{
			this.FieldName = fieldName;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0001C53C File Offset: 0x0001A73C
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x0001C553 File Offset: 0x0001A753
		public string FieldName { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0001C55C File Offset: 0x0001A75C
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x0001C573 File Offset: 0x0001A773
		public float Boost { get; set; }
	}
}
