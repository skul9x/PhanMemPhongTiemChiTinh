using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x020001FD RID: 509
	public class AfterRenderObjectEvent : RenderEventArgsBase
	{
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00028F9C File Offset: 0x00027F9C
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00028FB4 File Offset: 0x00027FB4
		public virtual object ObjectRender
		{
			get
			{
				return this.m_oObjectRender;
			}
			set
			{
				this.m_oObjectRender = value;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00028FC0 File Offset: 0x00027FC0
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x00028FD8 File Offset: 0x00027FD8
		public virtual object Object
		{
			get
			{
				return this.m_oObject;
			}
			set
			{
				this.m_oObject = value;
			}
		}

		// Token: 0x040011A5 RID: 4517
		private object m_oObjectRender;

		// Token: 0x040011A6 RID: 4518
		private object m_oObject;
	}
}
