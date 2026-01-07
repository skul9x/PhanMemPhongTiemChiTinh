using System;
using System.Drawing;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000219 RID: 537
	public class PageTableElement32
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0002FF00 File Offset: 0x0002EF00
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x0002FF18 File Offset: 0x0002EF18
		public int Offset
		{
			get
			{
				return this.m_lOffset;
			}
			set
			{
				this.m_lOffset = value;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0002FF24 File Offset: 0x0002EF24
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x0002FF3C File Offset: 0x0002EF3C
		public Color BackGroundColor
		{
			get
			{
				return this.m_BGColor;
			}
			set
			{
				this.m_BGColor = value;
			}
		}

		// Token: 0x0400129C RID: 4764
		private int m_lOffset = 0;

		// Token: 0x0400129D RID: 4765
		private Color m_BGColor;
	}
}
