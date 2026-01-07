using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200019D RID: 413
	internal class BlobFieldObject : GraphicObject
	{
		// Token: 0x0600082D RID: 2093 RVA: 0x0001E298 File Offset: 0x0001D298
		internal BlobFieldObject()
		{
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x0001E2AC File Offset: 0x0001D2AC
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x0001E2C4 File Offset: 0x0001D2C4
		internal string FieldName
		{
			get
			{
				return this.m_FieldName;
			}
			set
			{
				this.m_FieldName = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x0001E2D0 File Offset: 0x0001D2D0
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
						this.m_ToolTip = SharedSys.GetString("IDS_BLOB");
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}

		// Token: 0x0400101D RID: 4125
		private string m_FieldName = null;
	}
}
