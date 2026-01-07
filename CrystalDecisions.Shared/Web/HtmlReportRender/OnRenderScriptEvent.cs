using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000208 RID: 520
	public class OnRenderScriptEvent : RenderEventArgsBase
	{
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x00029500 File Offset: 0x00028500
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x00029518 File Offset: 0x00028518
		public virtual bool Handled
		{
			get
			{
				return this.m_bHandled;
			}
			set
			{
				this.m_bHandled = value;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x00029524 File Offset: 0x00028524
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x0002953C File Offset: 0x0002853C
		public virtual string Script
		{
			get
			{
				return this.m_strScript;
			}
			set
			{
				this.m_strScript = value;
			}
		}

		// Token: 0x040011C9 RID: 4553
		private bool m_bHandled = false;

		// Token: 0x040011CA RID: 4554
		private string m_strScript = null;
	}
}
