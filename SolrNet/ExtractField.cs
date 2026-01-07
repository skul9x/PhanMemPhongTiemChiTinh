using System;

namespace SolrNet
{
	// Token: 0x0200005C RID: 92
	public class ExtractField
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600019B RID: 411 RVA: 0x000057E8 File Offset: 0x000039E8
		// (set) Token: 0x0600019C RID: 412 RVA: 0x000057FF File Offset: 0x000039FF
		public string FieldName { get; private set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00005808 File Offset: 0x00003A08
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000581F File Offset: 0x00003A1F
		public string Value { get; private set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00005828 File Offset: 0x00003A28
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000583F File Offset: 0x00003A3F
		public string Boost { get; set; }

		// Token: 0x060001A1 RID: 417 RVA: 0x00005848 File Offset: 0x00003A48
		public ExtractField(string fieldName, string value)
		{
			this.FieldName = fieldName;
			this.Value = value;
		}
	}
}
