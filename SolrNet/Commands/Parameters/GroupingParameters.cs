using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000036 RID: 54
	public class GroupingParameters
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00003810 File Offset: 0x00001A10
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00003827 File Offset: 0x00001A27
		public ICollection<string> Fields { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00003830 File Offset: 0x00001A30
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00003847 File Offset: 0x00001A47
		public int? Limit { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00003850 File Offset: 0x00001A50
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00003867 File Offset: 0x00001A67
		public int? Offset { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003870 File Offset: 0x00001A70
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00003887 File Offset: 0x00001A87
		public ICollection<SortOrder> OrderBy { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00003890 File Offset: 0x00001A90
		// (set) Token: 0x060000DE RID: 222 RVA: 0x000038A7 File Offset: 0x00001AA7
		public bool? Main { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000038B0 File Offset: 0x00001AB0
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x000038C7 File Offset: 0x00001AC7
		public ICollection<ISolrQuery> Query { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000038D0 File Offset: 0x00001AD0
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x000038E7 File Offset: 0x00001AE7
		public string Func { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000038F0 File Offset: 0x00001AF0
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00003907 File Offset: 0x00001B07
		public bool? Ngroups { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00003910 File Offset: 0x00001B10
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00003927 File Offset: 0x00001B27
		public GroupingFormat Format { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00003930 File Offset: 0x00001B30
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00003947 File Offset: 0x00001B47
		public bool? Truncate { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00003950 File Offset: 0x00001B50
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00003967 File Offset: 0x00001B67
		public int? CachePercent { get; set; }

		// Token: 0x060000EB RID: 235 RVA: 0x00003970 File Offset: 0x00001B70
		public GroupingParameters()
		{
			this.Format = GroupingFormat.Grouped;
		}
	}
}
