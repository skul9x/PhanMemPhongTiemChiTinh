using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B9 RID: 441
	internal class SubReportObject : ReportObject
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x0001FF6E File Offset: 0x0001EF6E
		internal SubReportObject()
		{
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0001FF80 File Offset: 0x0001EF80
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0001FF98 File Offset: 0x0001EF98
		internal string ReportName
		{
			get
			{
				return this.m_ReportName;
			}
			set
			{
				this.m_ReportName = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001FFA4 File Offset: 0x0001EFA4
		internal override string ToolTip
		{
			get
			{
				string toolTip;
				if (this.m_ToolTip != null && this.m_ToolTip.Length > 0)
				{
					toolTip = this.m_ToolTip;
				}
				else
				{
					this.m_ToolTip = "";
					if (this.m_ShowDefaultTooltip)
					{
						this.m_ToolTip = SharedSys.GetString("IDS_INPLACE_SUBREPORT");
						this.m_ToolTip = this.m_ToolTip + ":" + this.m_ReportName;
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}

		// Token: 0x0400107F RID: 4223
		private string m_ReportName = null;
	}
}
