using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000184 RID: 388
	public class GridLine
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x0001B6DC File Offset: 0x0001A6DC
		internal GridLine()
		{
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0001B6FC File Offset: 0x0001A6FC
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x0001B714 File Offset: 0x0001A714
		internal Color GridColor
		{
			get
			{
				return this.m_GridColor;
			}
			set
			{
				this.m_GridColor = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x0001B720 File Offset: 0x0001A720
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x0001B738 File Offset: 0x0001A738
		internal LineStyle LineStyle
		{
			get
			{
				return this.m_LineStyle;
			}
			set
			{
				this.m_LineStyle = value;
			}
		}

		// Token: 0x04000F9A RID: 3994
		protected Color m_GridColor = default(Color);

		// Token: 0x04000F9B RID: 3995
		protected LineStyle m_LineStyle = LineStyle.NoLine;
	}
}
