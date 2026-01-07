using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x020001F9 RID: 505
	public class AfterRenderContentEvent : RenderEventArgsBase
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00028F38 File Offset: 0x00027F38
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x00028F50 File Offset: 0x00027F50
		public virtual string AddAfterContent
		{
			get
			{
				return this.m_strAddAfterContent;
			}
			set
			{
				this.m_strAddAfterContent = value;
			}
		}

		// Token: 0x040011A3 RID: 4515
		private string m_strAddAfterContent = null;
	}
}
