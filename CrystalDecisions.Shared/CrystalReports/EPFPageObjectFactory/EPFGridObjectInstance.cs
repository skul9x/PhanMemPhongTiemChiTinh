using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001DE RID: 478
	internal class EPFGridObjectInstance : EPFReportObjectInstance
	{
		// Token: 0x06000A63 RID: 2659 RVA: 0x00026C99 File Offset: 0x00025C99
		internal EPFGridObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.GridObjectInstance;
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00026CD0 File Offset: 0x00025CD0
		internal EPFGridLineInstances GridLineInstances
		{
			get
			{
				return this.m_GridLines;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00026CE8 File Offset: 0x00025CE8
		internal EPFGridRowColumnAreas RowColumnAreas
		{
			get
			{
				return this.m_RowColumnAreas;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00026D00 File Offset: 0x00025D00
		internal EPFReportObjectInstances InGridReportObjectInstances
		{
			get
			{
				return this.m_InGridReportObjectInstances;
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00026D18 File Offset: 0x00025D18
		internal override bool load(TSLVReader tslvReader, PageObjectFactory factory)
		{
			bool flag = false;
			flag = base.load(tslvReader, factory);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				flag = base.loadToolTip(tslvReader);
				if (flag)
				{
					result = flag;
				}
				else
				{
					flag = base.loadHyperLink(tslvReader);
					if (flag)
					{
						result = flag;
					}
					else
					{
						if (tslvReader.UnreadBytesForCurRec() > 0)
						{
							tslvReader.ReadTwipPoint(ref flag);
							tslvReader.ReadTwipSize(ref flag);
						}
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x04001137 RID: 4407
		private EPFGridRowColumnAreas m_RowColumnAreas = new EPFGridRowColumnAreas();

		// Token: 0x04001138 RID: 4408
		private EPFGridLineInstances m_GridLines = new EPFGridLineInstances();

		// Token: 0x04001139 RID: 4409
		private EPFReportObjectInstances m_InGridReportObjectInstances = new EPFReportObjectInstances();
	}
}
