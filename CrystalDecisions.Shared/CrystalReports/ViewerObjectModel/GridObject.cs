using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000186 RID: 390
	internal class GridObject : ReportObject
	{
		// Token: 0x06000716 RID: 1814 RVA: 0x0001B874 File Offset: 0x0001A874
		internal GridObject()
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x0001B8DC File Offset: 0x0001A8DC
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x0001B8F4 File Offset: 0x0001A8F4
		internal bool DrawLabelGrid
		{
			get
			{
				return this.m_DrawLabelGrid;
			}
			set
			{
				this.m_DrawLabelGrid = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x0001B900 File Offset: 0x0001A900
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x0001B918 File Offset: 0x0001A918
		internal bool DrawCellGrid
		{
			get
			{
				return this.m_DrawCellGrid;
			}
			set
			{
				this.m_DrawCellGrid = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x0001B924 File Offset: 0x0001A924
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x0001B93C File Offset: 0x0001A93C
		internal bool DrawGridLineInstances
		{
			get
			{
				return this.m_DrawGridLineInstances;
			}
			set
			{
				this.m_DrawGridLineInstances = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x0001B948 File Offset: 0x0001A948
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x0001B960 File Offset: 0x0001A960
		internal bool UseOLAPGridTooltip
		{
			get
			{
				return this.m_UseOLAPGridTooltip;
			}
			set
			{
				this.m_UseOLAPGridTooltip = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x0001B96C File Offset: 0x0001A96C
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x0001B984 File Offset: 0x0001A984
		internal Color GridColour
		{
			get
			{
				return this.m_GridColour;
			}
			set
			{
				this.m_GridColour = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x0001B990 File Offset: 0x0001A990
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x0001B9A8 File Offset: 0x0001A9A8
		internal int NRowGroups
		{
			get
			{
				return this.m_NRowGroups;
			}
			set
			{
				this.m_NRowGroups = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x0001B9B4 File Offset: 0x0001A9B4
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x0001B9CC File Offset: 0x0001A9CC
		internal int NColumnGroups
		{
			get
			{
				return this.m_NColumnGroups;
			}
			set
			{
				this.m_NColumnGroups = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x0001B9D8 File Offset: 0x0001A9D8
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
						if (this.m_UseOLAPGridTooltip)
						{
							this.m_ToolTip = SharedSys.GetString("IDS_OLAP_GRID");
						}
						else
						{
							this.m_ToolTip = SharedSys.GetString("IDS_CROSSTAB");
						}
					}
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x0001BA64 File Offset: 0x0001AA64
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x0001BA7C File Offset: 0x0001AA7C
		internal int XOffset
		{
			get
			{
				return this.m_gridXOffset;
			}
			set
			{
				this.m_gridXOffset = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x0001BA88 File Offset: 0x0001AA88
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x0001BAA0 File Offset: 0x0001AAA0
		internal int YOffset
		{
			get
			{
				return this.m_gridYOffset;
			}
			set
			{
				this.m_gridYOffset = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x0001BAAC File Offset: 0x0001AAAC
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x0001BAC4 File Offset: 0x0001AAC4
		internal int Width
		{
			get
			{
				return this.m_gridWidth;
			}
			set
			{
				this.m_gridWidth = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0001BAD0 File Offset: 0x0001AAD0
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0001BAE8 File Offset: 0x0001AAE8
		internal int Height
		{
			get
			{
				return this.m_gridHeight;
			}
			set
			{
				this.m_gridHeight = value;
			}
		}

		// Token: 0x04000FA3 RID: 4003
		protected bool m_DrawLabelGrid = false;

		// Token: 0x04000FA4 RID: 4004
		protected bool m_DrawCellGrid = false;

		// Token: 0x04000FA5 RID: 4005
		protected bool m_DrawGridLineInstances = false;

		// Token: 0x04000FA6 RID: 4006
		protected bool m_UseOLAPGridTooltip = false;

		// Token: 0x04000FA7 RID: 4007
		protected Color m_GridColour = default(Color);

		// Token: 0x04000FA8 RID: 4008
		protected int m_NRowGroups = 0;

		// Token: 0x04000FA9 RID: 4009
		protected int m_NColumnGroups = 0;

		// Token: 0x04000FAA RID: 4010
		protected int m_gridXOffset = 0;

		// Token: 0x04000FAB RID: 4011
		protected int m_gridYOffset = 0;

		// Token: 0x04000FAC RID: 4012
		protected int m_gridWidth = 0;

		// Token: 0x04000FAD RID: 4013
		protected int m_gridHeight = 0;
	}
}
