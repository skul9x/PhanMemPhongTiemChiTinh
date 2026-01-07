using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000201 RID: 513
	public class BeforeRenderEvent : RenderEventArgsBase
	{
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0002905C File Offset: 0x0002805C
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x00029074 File Offset: 0x00028074
		public virtual bool NeedRenderHTMLTag
		{
			get
			{
				return this.m_bNeedRenderHTMLTag;
			}
			set
			{
				this.m_bNeedRenderHTMLTag = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x00029080 File Offset: 0x00028080
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x00029098 File Offset: 0x00028098
		public virtual string AddAtBeginning
		{
			get
			{
				return this.m_strAddAtBeginning;
			}
			set
			{
				this.m_strAddAtBeginning = value;
			}
		}

		// Token: 0x040011A9 RID: 4521
		private bool m_bNeedRenderHTMLTag = false;

		// Token: 0x040011AA RID: 4522
		private string m_strAddAtBeginning = null;
	}
}
