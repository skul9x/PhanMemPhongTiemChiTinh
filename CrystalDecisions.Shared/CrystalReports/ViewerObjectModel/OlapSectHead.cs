using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000199 RID: 409
	internal class OlapSectHead : ReportObject
	{
		// Token: 0x060007F1 RID: 2033 RVA: 0x0001D248 File Offset: 0x0001C248
		internal OlapSectHead()
		{
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0001D254 File Offset: 0x0001C254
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
						this.m_ToolTip = SharedSys.GetString("IDS_OLAP_GRID");
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}
	}
}
