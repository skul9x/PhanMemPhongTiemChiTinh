using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001D8 RID: 472
	internal class EPFChartObjectInstance : EPFImageObjectInstance
	{
		// Token: 0x06000A4E RID: 2638 RVA: 0x000260F9 File Offset: 0x000250F9
		internal EPFChartObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.ChartObjectInstance;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0002610C File Offset: 0x0002510C
		internal override ReportObjectInstance getObjectInstance()
		{
			ChartObjectInstance chartObjectInstance = new ChartObjectInstance();
			this.getInstanceProperties(chartObjectInstance);
			chartObjectInstance.GraphType = ((GraphicObject)this.m_ReportObject).GraphType;
			return chartObjectInstance;
		}
	}
}
