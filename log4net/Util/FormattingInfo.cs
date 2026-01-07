using System;

namespace log4net.Util
{
	// Token: 0x020000F7 RID: 247
	public class FormattingInfo
	{
		// Token: 0x06000711 RID: 1809 RVA: 0x00015789 File Offset: 0x00014789
		public FormattingInfo()
		{
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000157A3 File Offset: 0x000147A3
		public FormattingInfo(int min, int max, bool leftAlign)
		{
			this.m_min = min;
			this.m_max = max;
			this.m_leftAlign = leftAlign;
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x000157D2 File Offset: 0x000147D2
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x000157DA File Offset: 0x000147DA
		public int Min
		{
			get
			{
				return this.m_min;
			}
			set
			{
				this.m_min = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x000157E3 File Offset: 0x000147E3
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x000157EB File Offset: 0x000147EB
		public int Max
		{
			get
			{
				return this.m_max;
			}
			set
			{
				this.m_max = value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x000157F4 File Offset: 0x000147F4
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x000157FC File Offset: 0x000147FC
		public bool LeftAlign
		{
			get
			{
				return this.m_leftAlign;
			}
			set
			{
				this.m_leftAlign = value;
			}
		}

		// Token: 0x04000284 RID: 644
		private int m_min = -1;

		// Token: 0x04000285 RID: 645
		private int m_max = int.MaxValue;

		// Token: 0x04000286 RID: 646
		private bool m_leftAlign;
	}
}
