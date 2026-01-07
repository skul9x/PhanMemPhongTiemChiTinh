using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A2 RID: 418
	public class ChartObjectInstance : ImageObjectInstance
	{
		// Token: 0x06000844 RID: 2116 RVA: 0x0001E509 File Offset: 0x0001D509
		public ChartObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.ChartObjectInstance;
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0001E524 File Offset: 0x0001D524
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x0001E53C File Offset: 0x0001D53C
		public ChartDataType GraphType
		{
			get
			{
				return this.m_GraphType;
			}
			set
			{
				this.m_GraphType = value;
			}
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0001E548 File Offset: 0x0001D548
		public override bool canDrillDown()
		{
			return this.m_GraphType == ChartDataType.GroupChart;
		}

		// Token: 0x04001026 RID: 4134
		private ChartDataType m_GraphType = ChartDataType.GroupChart;
	}
}
