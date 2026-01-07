using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200020A RID: 522
	public class OnRenderStyleEvent : RenderEventArgsBase
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00029560 File Offset: 0x00028560
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x00029578 File Offset: 0x00028578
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

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00029584 File Offset: 0x00028584
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x0002959C File Offset: 0x0002859C
		public virtual string Style
		{
			get
			{
				return this.m_strStyle;
			}
			set
			{
				this.m_strStyle = value;
			}
		}

		// Token: 0x040011CB RID: 4555
		private bool m_bHandled = false;

		// Token: 0x040011CC RID: 4556
		private string m_strStyle = null;
	}
}
