using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000249 RID: 585
	public class BeforeRenderReportPartBookmarkEvent : EventArgs
	{
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0003B18C File Offset: 0x0003A18C
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x0003B1A4 File Offset: 0x0003A1A4
		public ReportPartBookmark ReportPartBookmark
		{
			get
			{
				return this.m_ReportPartBookmark;
			}
			set
			{
				this.m_ReportPartBookmark = value;
			}
		}

		// Token: 0x04001382 RID: 4994
		private ReportPartBookmark m_ReportPartBookmark = null;
	}
}
