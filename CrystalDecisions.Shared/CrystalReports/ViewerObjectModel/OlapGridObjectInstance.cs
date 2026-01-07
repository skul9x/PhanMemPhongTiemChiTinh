using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000197 RID: 407
	public class OlapGridObjectInstance : ReportObjectInstance
	{
		// Token: 0x060007E8 RID: 2024 RVA: 0x0001D159 File Offset: 0x0001C159
		public OlapGridObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.OlapGridObjectInstance;
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x0001D16C File Offset: 0x0001C16C
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x0001D184 File Offset: 0x0001C184
		internal override ReportObject ReportObject
		{
			get
			{
				return this.m_ReportObject;
			}
			set
			{
				this.m_ReportObject = value;
				if (this.m_ReportObject != null && this.m_ReportObject is GridObject)
				{
					((GridObject)this.m_ReportObject).UseOLAPGridTooltip = true;
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x0001D1CC File Offset: 0x0001C1CC
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x0001D1E4 File Offset: 0x0001C1E4
		public GridObjectInstance GridObjectInstance
		{
			get
			{
				return this.m_GridObjectInstance;
			}
			set
			{
				this.m_GridObjectInstance = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x0001D1F0 File Offset: 0x0001C1F0
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x0001D208 File Offset: 0x0001C208
		public OlapGridSectionHeadInstance OlapSectionHead
		{
			get
			{
				return this.m_OlapSectionHead;
			}
			set
			{
				this.m_OlapSectionHead = value;
			}
		}

		// Token: 0x04001001 RID: 4097
		protected GridObjectInstance m_GridObjectInstance;

		// Token: 0x04001002 RID: 4098
		protected OlapGridSectionHeadInstance m_OlapSectionHead;
	}
}
