using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x020001FB RID: 507
	public class AfterRenderEvent : RenderEventArgsBase
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00028F6C File Offset: 0x00027F6C
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x00028F84 File Offset: 0x00027F84
		public virtual string AddAtEnd
		{
			get
			{
				return this.m_strAddAtEnd;
			}
			set
			{
				this.m_strAddAtEnd = value;
			}
		}

		// Token: 0x040011A4 RID: 4516
		private string m_strAddAtEnd = null;
	}
}
