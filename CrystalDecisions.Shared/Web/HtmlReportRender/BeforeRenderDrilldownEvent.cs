using System;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200023C RID: 572
	public class BeforeRenderDrilldownEvent : EventArgs
	{
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x00039B3C File Offset: 0x00038B3C
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x00039B54 File Offset: 0x00038B54
		public virtual string Value
		{
			get
			{
				return this.m_strDrilldownValue;
			}
			set
			{
				this.m_strDrilldownValue = value;
			}
		}

		// Token: 0x04001357 RID: 4951
		private string m_strDrilldownValue = null;
	}
}
