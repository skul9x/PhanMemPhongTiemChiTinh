using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000198 RID: 408
	public class OlapGridSectionHeadInstance : ReportObjectInstance
	{
		// Token: 0x060007EF RID: 2031 RVA: 0x0001D212 File Offset: 0x0001C212
		public OlapGridSectionHeadInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.OlapGridSectionHeadInstance;
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x0001D230 File Offset: 0x0001C230
		public ReportObjectInstances ReportObjectInstances
		{
			get
			{
				return this.m_ReportObjects;
			}
		}

		// Token: 0x04001003 RID: 4099
		private ReportObjectInstances m_ReportObjects = new ReportObjectInstances();
	}
}
