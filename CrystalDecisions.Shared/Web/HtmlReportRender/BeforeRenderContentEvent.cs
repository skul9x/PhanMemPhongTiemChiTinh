using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x020001FF RID: 511
	public class BeforeRenderContentEvent : RenderEventArgsBase
	{
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00028FFC File Offset: 0x00027FFC
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x00029014 File Offset: 0x00028014
		public virtual bool NeedRenderBodyTag
		{
			get
			{
				return this.m_bNeedRenderBodyTag;
			}
			set
			{
				this.m_bNeedRenderBodyTag = value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x00029020 File Offset: 0x00028020
		// (set) Token: 0x06000B0B RID: 2827 RVA: 0x00029038 File Offset: 0x00028038
		public virtual string AddBeforeContent
		{
			get
			{
				return this.m_strAddBeforeContent;
			}
			set
			{
				this.m_strAddBeforeContent = value;
			}
		}

		// Token: 0x040011A7 RID: 4519
		private bool m_bNeedRenderBodyTag = false;

		// Token: 0x040011A8 RID: 4520
		private string m_strAddBeforeContent = null;
	}
}
