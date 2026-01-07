using System;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200019F RID: 415
	internal class BoxObject : ReportObject
	{
		// Token: 0x06000832 RID: 2098 RVA: 0x0001E34C File Offset: 0x0001D34C
		internal BoxObject()
		{
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x0001E358 File Offset: 0x0001D358
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x0001E370 File Offset: 0x0001D370
		internal bool TopBotClosed
		{
			get
			{
				return this.m_TopBotClosed;
			}
			set
			{
				this.m_TopBotClosed = value;
			}
		}

		// Token: 0x0400101E RID: 4126
		private bool m_TopBotClosed;
	}
}
