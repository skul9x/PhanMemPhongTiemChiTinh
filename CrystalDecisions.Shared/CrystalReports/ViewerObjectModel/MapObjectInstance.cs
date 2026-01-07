using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000191 RID: 401
	public class MapObjectInstance : ImageObjectInstance
	{
		// Token: 0x0600079E RID: 1950 RVA: 0x0001C681 File Offset: 0x0001B681
		public MapObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.MapObjectInstance;
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0001C69C File Offset: 0x0001B69C
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x0001C6B4 File Offset: 0x0001B6B4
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

		// Token: 0x060007A1 RID: 1953 RVA: 0x0001C6C0 File Offset: 0x0001B6C0
		public override bool canDrillDown()
		{
			return this.m_GraphType == ChartDataType.GroupChart;
		}

		// Token: 0x04000FDE RID: 4062
		private ChartDataType m_GraphType = ChartDataType.GroupChart;
	}
}
