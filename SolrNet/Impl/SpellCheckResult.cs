using System;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x020000EE RID: 238
	public class SpellCheckResult
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00011D84 File Offset: 0x0000FF84
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00011D9B File Offset: 0x0000FF9B
		public string Query { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00011DA4 File Offset: 0x0000FFA4
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x00011DBB File Offset: 0x0000FFBB
		public int NumFound { get; set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00011DC4 File Offset: 0x0000FFC4
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x00011DDB File Offset: 0x0000FFDB
		public int StartOffset { get; set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00011DE4 File Offset: 0x0000FFE4
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x00011DFB File Offset: 0x0000FFFB
		public int EndOffset { get; set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00011E04 File Offset: 0x00010004
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00011E1B File Offset: 0x0001001B
		public ICollection<string> Suggestions { get; set; }
	}
}
