using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200018F RID: 399
	internal class GraphicObject : ReportObject
	{
		// Token: 0x06000799 RID: 1945 RVA: 0x0001C5DA File Offset: 0x0001B5DA
		internal GraphicObject()
		{
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0001C5E8 File Offset: 0x0001B5E8
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x0001C600 File Offset: 0x0001B600
		internal ChartDataType GraphType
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

		// Token: 0x04000FDD RID: 4061
		protected ChartDataType m_GraphType;
	}
}
