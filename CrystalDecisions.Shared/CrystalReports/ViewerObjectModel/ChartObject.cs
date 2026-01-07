using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A1 RID: 417
	internal class ChartObject : GraphicObject
	{
		// Token: 0x06000842 RID: 2114 RVA: 0x0001E495 File Offset: 0x0001D495
		internal ChartObject()
		{
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0001E4A0 File Offset: 0x0001D4A0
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
						this.m_ToolTip = SharedSys.GetString("IDS_CHART");
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}
	}
}
