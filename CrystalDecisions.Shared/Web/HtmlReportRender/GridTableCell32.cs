using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200021B RID: 539
	internal class GridTableCell32 : TableCell32
	{
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x00030070 File Offset: 0x0002F070
		public ReportObjectInstances ReportObjects
		{
			get
			{
				return this.m_ReportObects;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00030088 File Offset: 0x0002F088
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x000300A0 File Offset: 0x0002F0A0
		public bool IsSpaned
		{
			get
			{
				return this.m_bSpaned;
			}
			set
			{
				this.m_bSpaned = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x000300AC File Offset: 0x0002F0AC
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x000300C4 File Offset: 0x0002F0C4
		public bool IsFake
		{
			get
			{
				return this.m_bFake;
			}
			set
			{
				this.m_bFake = value;
			}
		}

		// Token: 0x040012A0 RID: 4768
		private ReportObjectInstances m_ReportObects = new ReportObjectInstances();

		// Token: 0x040012A1 RID: 4769
		private bool m_bSpaned = false;

		// Token: 0x040012A2 RID: 4770
		private bool m_bFake = false;
	}
}
