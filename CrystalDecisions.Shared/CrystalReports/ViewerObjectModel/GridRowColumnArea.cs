using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000189 RID: 393
	public class GridRowColumnArea
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x0001C15C File Offset: 0x0001B15C
		public GridRowColumnArea()
		{
			this.m_Offset.X = 0;
			this.m_Offset.Y = 0;
			this.m_Size.Width = 0;
			this.m_Size.Height = 0;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0001C1B8 File Offset: 0x0001B1B8
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x0001C1D0 File Offset: 0x0001B1D0
		public TwipPoint Offset
		{
			get
			{
				return this.m_Offset;
			}
			set
			{
				this.m_Offset = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0001C1DC File Offset: 0x0001B1DC
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x0001C1F4 File Offset: 0x0001B1F4
		public TwipSize Size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0001C200 File Offset: 0x0001B200
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x0001C218 File Offset: 0x0001B218
		public Color BackColor
		{
			get
			{
				return this.m_BackColor;
			}
			set
			{
				this.m_BackColor = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0001C224 File Offset: 0x0001B224
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x0001C23C File Offset: 0x0001B23C
		public bool IsForRow
		{
			get
			{
				return this.m_ForRow;
			}
			set
			{
				this.m_ForRow = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x0001C248 File Offset: 0x0001B248
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x0001C260 File Offset: 0x0001B260
		public bool GrandTotal
		{
			get
			{
				return this.m_GrandTotal;
			}
			set
			{
				this.m_GrandTotal = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0001C26C File Offset: 0x0001B26C
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x0001C284 File Offset: 0x0001B284
		public short RowOrColumnNumber
		{
			get
			{
				return this.m_RowOrColumnNumber;
			}
			set
			{
				this.m_RowOrColumnNumber = value;
			}
		}

		// Token: 0x04000FC6 RID: 4038
		protected TwipPoint m_Offset;

		// Token: 0x04000FC7 RID: 4039
		protected TwipSize m_Size;

		// Token: 0x04000FC8 RID: 4040
		protected Color m_BackColor;

		// Token: 0x04000FC9 RID: 4041
		protected bool m_ForRow = true;

		// Token: 0x04000FCA RID: 4042
		protected bool m_GrandTotal = false;

		// Token: 0x04000FCB RID: 4043
		protected short m_RowOrColumnNumber = 0;
	}
}
