using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200019A RID: 410
	internal class OleObject : GraphicObject
	{
		// Token: 0x060007F3 RID: 2035 RVA: 0x0001D2BD File Offset: 0x0001C2BD
		internal OleObject()
		{
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0001D2C8 File Offset: 0x0001C2C8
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
						this.m_ToolTip = SharedSys.GetString("IDS_OLEOBJECT");
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}
	}
}
