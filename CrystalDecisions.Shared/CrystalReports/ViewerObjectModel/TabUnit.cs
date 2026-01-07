using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C5 RID: 453
	public class TabUnit
	{
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x00020C3C File Offset: 0x0001FC3C
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x00020C54 File Offset: 0x0001FC54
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

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x00020C60 File Offset: 0x0001FC60
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x00020C78 File Offset: 0x0001FC78
		public int Position
		{
			get
			{
				return this.m_Position;
			}
			set
			{
				this.m_Position = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x00020C84 File Offset: 0x0001FC84
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x00020C9C File Offset: 0x0001FC9C
		public short AlignRunIndex
		{
			get
			{
				return this.m_AlignRunIndex;
			}
			set
			{
				this.m_AlignRunIndex = value;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x00020CA8 File Offset: 0x0001FCA8
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x00020CC0 File Offset: 0x0001FCC0
		public int AlignCharIndex
		{
			get
			{
				return this.m_AlignCharIndex;
			}
			set
			{
				this.m_AlignCharIndex = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00020CCC File Offset: 0x0001FCCC
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x00020CE4 File Offset: 0x0001FCE4
		public short RunCount
		{
			get
			{
				return this.m_RunCount;
			}
			set
			{
				this.m_RunCount = value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00020CF0 File Offset: 0x0001FCF0
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x00020D08 File Offset: 0x0001FD08
		public short[] VisualToLogical
		{
			get
			{
				return this.m_VisualToLogical;
			}
			set
			{
				this.m_VisualToLogical = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x00020D14 File Offset: 0x0001FD14
		public ParagraphElements ParagraphElements
		{
			get
			{
				return this.m_ParagraphElements;
			}
		}

		// Token: 0x040010A4 RID: 4260
		private Alignment m_Alignment;

		// Token: 0x040010A5 RID: 4261
		private int m_Position = 0;

		// Token: 0x040010A6 RID: 4262
		private short m_AlignRunIndex = 0;

		// Token: 0x040010A7 RID: 4263
		private int m_AlignCharIndex = 0;

		// Token: 0x040010A8 RID: 4264
		private short m_RunCount = 0;

		// Token: 0x040010A9 RID: 4265
		private short[] m_VisualToLogical = null;

		// Token: 0x040010AA RID: 4266
		private ParagraphElements m_ParagraphElements = new ParagraphElements();
	}
}
