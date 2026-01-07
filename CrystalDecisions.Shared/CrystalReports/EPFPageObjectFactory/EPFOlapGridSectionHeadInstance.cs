using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E6 RID: 486
	internal class EPFOlapGridSectionHeadInstance : EPFReportObjectInstance
	{
		// Token: 0x06000A86 RID: 2694 RVA: 0x00027644 File Offset: 0x00026644
		internal EPFOlapGridSectionHeadInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.OlapGridSectionHeadInstance;
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x00027664 File Offset: 0x00026664
		internal EPFReportObjectInstances InGridReportObjectInstances
		{
			get
			{
				return this.m_InGridReportObjectInstances;
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0002767C File Offset: 0x0002667C
		internal override bool load(TSLVReader tslvReader, PageObjectFactory factory)
		{
			bool flag = base.load(tslvReader, factory);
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
						if (base.HasReportPartBookmark || base.HasReportPartDrillDown)
						{
							flag = base.loadReportPartBookmark(tslvReader, factory);
							if (flag)
							{
								return flag;
							}
						}
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x0400115D RID: 4445
		private EPFReportObjectInstances m_InGridReportObjectInstances = new EPFReportObjectInstances();
	}
}
