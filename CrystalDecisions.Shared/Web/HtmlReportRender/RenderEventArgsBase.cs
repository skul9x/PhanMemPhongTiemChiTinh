using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x020001F8 RID: 504
	public class RenderEventArgsBase : EventArgs
	{
		// Token: 0x06000AEC RID: 2796 RVA: 0x00028ED6 File Offset: 0x00027ED6
		public RenderEventArgsBase()
		{
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00028EE8 File Offset: 0x00027EE8
		public RenderEventArgsBase(CrystalHtmlTextWriter writer)
		{
			this.m_Writer = writer;
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00028F04 File Offset: 0x00027F04
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00028F1C File Offset: 0x00027F1C
		public CrystalHtmlTextWriter Writer
		{
			get
			{
				return this.m_Writer;
			}
			set
			{
				this.m_Writer = value;
			}
		}

		// Token: 0x040011A2 RID: 4514
		private CrystalHtmlTextWriter m_Writer = null;
	}
}
