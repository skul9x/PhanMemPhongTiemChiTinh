using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000066 RID: 102
	[Obsolete("Use result grouping instead")]
	public class CollapseParameters
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00005E58 File Offset: 0x00004058
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00005E6F File Offset: 0x0000406F
		public string Field { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00005E78 File Offset: 0x00004078
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00005E8F File Offset: 0x0000408F
		public int? Threshold { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00005E98 File Offset: 0x00004098
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x00005EAF File Offset: 0x000040AF
		public int? MaxDocs { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00005EB8 File Offset: 0x000040B8
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x00005ECF File Offset: 0x000040CF
		public CollapseFacetMode FacetMode { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00005ED8 File Offset: 0x000040D8
		// (set) Token: 0x060001DA RID: 474 RVA: 0x00005EEF File Offset: 0x000040EF
		public CollapseType Type { get; set; }

		// Token: 0x060001DB RID: 475 RVA: 0x00005EF8 File Offset: 0x000040F8
		public CollapseParameters(string field)
		{
			this.Field = field;
			this.Type = CollapseType.Normal;
			this.FacetMode = CollapseFacetMode.Before;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00005F1B File Offset: 0x0000411B
		public CollapseParameters()
		{
		}
	}
}
