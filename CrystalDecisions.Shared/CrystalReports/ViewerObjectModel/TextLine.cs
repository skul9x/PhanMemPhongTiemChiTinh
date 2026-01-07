using System;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C3 RID: 451
	public class TextLine
	{
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x00020B28 File Offset: 0x0001FB28
		public ParagraphElements ParagraphElements
		{
			get
			{
				return this.m_ParagraphElements;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x00020B40 File Offset: 0x0001FB40
		public TabUnits TabUnits
		{
			get
			{
				return this.m_TabUnits;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x00020B58 File Offset: 0x0001FB58
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x00020B70 File Offset: 0x0001FB70
		public int BaseLine
		{
			get
			{
				return this.m_BaseLine;
			}
			set
			{
				this.m_BaseLine = value;
			}
		}

		// Token: 0x040010A0 RID: 4256
		private int m_BaseLine = 0;

		// Token: 0x040010A1 RID: 4257
		private ParagraphElements m_ParagraphElements = new ParagraphElements();

		// Token: 0x040010A2 RID: 4258
		private TabUnits m_TabUnits = new TabUnits();
	}
}
