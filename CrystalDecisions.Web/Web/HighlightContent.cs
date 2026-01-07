using System;

namespace CrystalDecisions.Web
{
	// Token: 0x02000028 RID: 40
	internal class HighlightContent
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600027D RID: 637 RVA: 0x000102D8 File Offset: 0x0000F2D8
		// (set) Token: 0x0600027E RID: 638 RVA: 0x000102F0 File Offset: 0x0000F2F0
		public string Name
		{
			get
			{
				return this.m_sName;
			}
			set
			{
				this.m_sName = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600027F RID: 639 RVA: 0x000102FC File Offset: 0x0000F2FC
		// (set) Token: 0x06000280 RID: 640 RVA: 0x00010314 File Offset: 0x0000F314
		public string Value
		{
			get
			{
				return this.m_sValue;
			}
			set
			{
				this.m_sValue = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00010320 File Offset: 0x0000F320
		// (set) Token: 0x06000282 RID: 642 RVA: 0x00010338 File Offset: 0x0000F338
		public string DataContext
		{
			get
			{
				return this.m_sDataContext;
			}
			set
			{
				this.m_sDataContext = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00010344 File Offset: 0x0000F344
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0001035C File Offset: 0x0000F35C
		public int SectionNumber
		{
			get
			{
				return this.m_nSectionNumber;
			}
			set
			{
				this.m_nSectionNumber = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00010368 File Offset: 0x0000F368
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00010380 File Offset: 0x0000F380
		public bool FirstOccurrenceOnly
		{
			get
			{
				return this.m_bFirstOccurrenceOnly;
			}
			set
			{
				this.m_bFirstOccurrenceOnly = value;
			}
		}

		// Token: 0x040001E5 RID: 485
		private int m_nSectionNumber = -1;

		// Token: 0x040001E6 RID: 486
		private string m_sName = null;

		// Token: 0x040001E7 RID: 487
		private string m_sValue = null;

		// Token: 0x040001E8 RID: 488
		private string m_sDataContext = null;

		// Token: 0x040001E9 RID: 489
		private bool m_bFirstOccurrenceOnly = true;
	}
}
