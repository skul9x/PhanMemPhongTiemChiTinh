using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A9 RID: 425
	public class Paragraph
	{
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0001F47C File Offset: 0x0001E47C
		public TextLines TextLines
		{
			get
			{
				return this.m_TextLines;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x0001F494 File Offset: 0x0001E494
		public TabStops TabStops
		{
			get
			{
				return this.m_TabStops;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0001F4AC File Offset: 0x0001E4AC
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x0001F4C4 File Offset: 0x0001E4C4
		public int FirstLineIndent
		{
			get
			{
				return this.m_FirstLineIndent;
			}
			set
			{
				this.m_FirstLineIndent = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0001F4D0 File Offset: 0x0001E4D0
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0001F4E8 File Offset: 0x0001E4E8
		public int LeftIndent
		{
			get
			{
				return this.m_LeftIndent;
			}
			set
			{
				this.m_LeftIndent = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0001F4F4 File Offset: 0x0001E4F4
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0001F50C File Offset: 0x0001E50C
		public int RightIndent
		{
			get
			{
				return this.m_RightIndent;
			}
			set
			{
				this.m_RightIndent = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0001F518 File Offset: 0x0001E518
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x0001F530 File Offset: 0x0001E530
		public Alignment Alignment
		{
			get
			{
				return this.m_Alignment;
			}
			set
			{
				this.m_Alignment = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x0001F53C File Offset: 0x0001E53C
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x0001F554 File Offset: 0x0001E554
		public LineSpacingType SpacingType
		{
			get
			{
				return this.m_SpacingType;
			}
			set
			{
				this.m_SpacingType = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0001F560 File Offset: 0x0001E560
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x0001F578 File Offset: 0x0001E578
		public int LineSpacing
		{
			get
			{
				return this.m_LineSpacing;
			}
			set
			{
				this.m_LineSpacing = value;
			}
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0001F584 File Offset: 0x0001E584
		public TextLine getLastLine()
		{
			return this.m_TextLines[this.m_TextLines.Count - 1];
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0001F5B0 File Offset: 0x0001E5B0
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x0001F5C8 File Offset: 0x0001E5C8
		public bool RightToLeftReading
		{
			get
			{
				return this.m_RightToLeftReading;
			}
			set
			{
				this.m_RightToLeftReading = value;
			}
		}

		// Token: 0x04001058 RID: 4184
		private int m_FirstLineIndent = 0;

		// Token: 0x04001059 RID: 4185
		private int m_LeftIndent = 0;

		// Token: 0x0400105A RID: 4186
		private int m_RightIndent = 0;

		// Token: 0x0400105B RID: 4187
		private Alignment m_Alignment = Alignment.LeftAlign;

		// Token: 0x0400105C RID: 4188
		private TextLines m_TextLines = new TextLines();

		// Token: 0x0400105D RID: 4189
		private TabStops m_TabStops = new TabStops();

		// Token: 0x0400105E RID: 4190
		private LineSpacingType m_SpacingType = LineSpacingType.MultipleSpacing;

		// Token: 0x0400105F RID: 4191
		private int m_LineSpacing = 0;

		// Token: 0x04001060 RID: 4192
		private bool m_RightToLeftReading = false;
	}
}
