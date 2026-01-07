using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000190 RID: 400
	internal class MapObject : GraphicObject
	{
		// Token: 0x0600079C RID: 1948 RVA: 0x0001C60A File Offset: 0x0001B60A
		internal MapObject()
		{
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0001C618 File Offset: 0x0001B618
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
						this.m_ToolTip = SharedSys.GetString("IDS_MAP");
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}
	}
}
