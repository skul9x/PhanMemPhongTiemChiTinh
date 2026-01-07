using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001F1 RID: 497
	internal class EPFSubreportObjectInstance : EPFReportObjectInstance
	{
		// Token: 0x06000AD2 RID: 2770 RVA: 0x00028655 File Offset: 0x00027655
		internal EPFSubreportObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.SubreportObjectInstance;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00028694 File Offset: 0x00027694
		internal override ReportObjectInstance getObjectInstance()
		{
			SubreportObjectInstance subreportObjectInstance = new SubreportObjectInstance();
			this.getInstanceProperties(subreportObjectInstance);
			subreportObjectInstance.FontColor = this.m_FontColor;
			subreportObjectInstance.TabText = this.m_TabText;
			subreportObjectInstance.IsOnDemandSubreport = this.m_OnDemandSubreport;
			if (this.m_OnDemandSubreport)
			{
				subreportObjectInstance.DisplayString = this.m_DisplayString;
				subreportObjectInstance.OnDemandSubreportIndex = this.m_OnDemandSubreportIndex;
			}
			else if (this.m_EPFFactory != null && this.m_SubreportPageIndex >= 0)
			{
				subreportObjectInstance.SubreportPage = this.m_EPFFactory.getNthPage((int)(this.m_SubreportPageIndex + 1));
				subreportObjectInstance.SubreportPage.Size = subreportObjectInstance.Size;
			}
			return subreportObjectInstance;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00028750 File Offset: 0x00027750
		internal bool loadSubreportInstance(TSLVReader tslvReader, PageObjectFactory factory, bool isOnDemand)
		{
			this.m_EPFFactory = factory;
			this.m_OnDemandSubreport = isOnDemand;
			bool flag = false;
			flag = base.load(tslvReader, factory);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				short index = tslvReader.Read8_16(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_FontColor = factory.getNthFontColour((int)index);
					if (!this.m_OnDemandSubreport)
					{
						this.m_SubreportPageIndex = tslvReader.Read8_16(ref flag);
						if (flag)
						{
							return flag;
						}
						flag = base.loadToolTip(tslvReader);
						if (flag)
						{
							return flag;
						}
						flag = base.loadHyperLink(tslvReader);
						if (flag)
						{
							return flag;
						}
						if (tslvReader.UnreadBytesForCurRec() > 0)
						{
							this.m_TabText = tslvReader.ReadString(ref flag);
							if (flag)
							{
								return flag;
							}
						}
						if (base.HasReportPartBookmark || base.HasReportPartDrillDown)
						{
							flag = base.loadReportPartBookmark(tslvReader, factory);
							if (flag)
							{
								return flag;
							}
						}
					}
					else
					{
						this.m_DisplayString = tslvReader.ReadString(ref flag);
						if (flag)
						{
							return flag;
						}
						this.m_TabText = tslvReader.ReadString(ref flag);
						if (flag)
						{
							return flag;
						}
						flag = base.loadToolTip(tslvReader);
						if (flag)
						{
							return flag;
						}
						flag = base.loadHyperLink(tslvReader);
						if (flag)
						{
							return flag;
						}
						if (base.HasReportPartBookmark || base.HasReportPartDrillDown)
						{
							flag = base.loadReportPartBookmark(tslvReader, factory);
							if (flag)
							{
								return flag;
							}
						}
						this.m_OnDemandSubreportIndex = factory.getOnDemandSubreportIndex();
					}
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x04001192 RID: 4498
		private PageObjectFactory m_EPFFactory = null;

		// Token: 0x04001193 RID: 4499
		private FontColor m_FontColor = null;

		// Token: 0x04001194 RID: 4500
		private short m_SubreportPageIndex;

		// Token: 0x04001195 RID: 4501
		private string m_TabText = null;

		// Token: 0x04001196 RID: 4502
		private bool m_OnDemandSubreport = false;

		// Token: 0x04001197 RID: 4503
		private string m_DisplayString = null;

		// Token: 0x04001198 RID: 4504
		private int m_OnDemandSubreportIndex = 0;
	}
}
