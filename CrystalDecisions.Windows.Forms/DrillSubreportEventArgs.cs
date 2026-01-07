using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200001A RID: 26
	public class DrillSubreportEventArgs : ViewerEventArgs
	{
		// Token: 0x06000178 RID: 376 RVA: 0x00008898 File Offset: 0x00007898
		public DrillSubreportEventArgs()
		{
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000088E4 File Offset: 0x000078E4
		internal DrillSubreportEventArgs(SubreportContext oldSubreportContext, SubreportContext newSubreportContext)
		{
			if (oldSubreportContext != null)
			{
				this.m_curSubreportName = oldSubreportContext.SubreportName;
				this.m_curPos = oldSubreportContext.Position;
				this.m_curSubreportPageN = oldSubreportContext.PageNumber;
			}
			if (newSubreportContext != null)
			{
				this.m_newSubreportName = newSubreportContext.SubreportName;
				this.m_newPos = newSubreportContext.Position;
				this.m_newSubreportPageN = newSubreportContext.PageNumber;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000898C File Offset: 0x0000798C
		public string NewSubreportName
		{
			get
			{
				return this.m_newSubreportName;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600017B RID: 379 RVA: 0x000089A4 File Offset: 0x000079A4
		public Point NewSubreportPosition
		{
			get
			{
				return this.m_newPos;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600017C RID: 380 RVA: 0x000089BC File Offset: 0x000079BC
		public int NewSubreportPageNumber
		{
			get
			{
				return this.m_newSubreportPageN;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600017D RID: 381 RVA: 0x000089D4 File Offset: 0x000079D4
		public string CurrentSubreportName
		{
			get
			{
				return this.m_curSubreportName;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600017E RID: 382 RVA: 0x000089EC File Offset: 0x000079EC
		public Point CurrentSubreportPosition
		{
			get
			{
				return this.m_curPos;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00008A04 File Offset: 0x00007A04
		public int CurrentSubreportPageNumber
		{
			get
			{
				return this.m_curSubreportPageN;
			}
		}

		// Token: 0x04000059 RID: 89
		private string m_newSubreportName = null;

		// Token: 0x0400005A RID: 90
		private Point m_newPos = new Point(0, 0);

		// Token: 0x0400005B RID: 91
		private int m_newSubreportPageN = 0;

		// Token: 0x0400005C RID: 92
		private string m_curSubreportName = null;

		// Token: 0x0400005D RID: 93
		private Point m_curPos = new Point(0, 0);

		// Token: 0x0400005E RID: 94
		private int m_curSubreportPageN = 0;
	}
}
