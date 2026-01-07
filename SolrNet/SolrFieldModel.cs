using System;
using System.Reflection;

namespace SolrNet
{
	// Token: 0x0200012E RID: 302
	public class SolrFieldModel
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x0001C57C File Offset: 0x0001A77C
		public SolrFieldModel(PropertyInfo property, string fieldName, float? boost = null)
		{
			this.Property = property;
			this.FieldName = fieldName;
			this.Boost = boost;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0001C5A0 File Offset: 0x0001A7A0
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x0001C5B7 File Offset: 0x0001A7B7
		public PropertyInfo Property { get; private set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0001C5C0 File Offset: 0x0001A7C0
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x0001C5D7 File Offset: 0x0001A7D7
		public string FieldName { get; private set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0001C5E0 File Offset: 0x0001A7E0
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0001C5F7 File Offset: 0x0001A7F7
		public float? Boost { get; private set; }
	}
}
