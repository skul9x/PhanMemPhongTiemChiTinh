using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000012 RID: 18
	public class DrillSubreportEventArgs : ViewerEventArgs
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00004020 File Offset: 0x00003020
		public DrillSubreportEventArgs()
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000406C File Offset: 0x0000306C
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00004114 File Offset: 0x00003114
		public string NewSubreportName
		{
			get
			{
				return this.m_newSubreportName;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000412C File Offset: 0x0000312C
		public Point NewSubreportPosition
		{
			get
			{
				return this.m_newPos;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00004144 File Offset: 0x00003144
		public int NewSubreportPageNumber
		{
			get
			{
				return this.m_newSubreportPageN;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000415C File Offset: 0x0000315C
		public string CurrentSubreportName
		{
			get
			{
				return this.m_curSubreportName;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00004174 File Offset: 0x00003174
		public Point CurrentSubreportPosition
		{
			get
			{
				return this.m_curPos;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008E RID: 142 RVA: 0x0000418C File Offset: 0x0000318C
		public int CurrentSubreportPageNumber
		{
			get
			{
				return this.m_curSubreportPageN;
			}
		}

		// Token: 0x04000093 RID: 147
		private string m_newSubreportName = null;

		// Token: 0x04000094 RID: 148
		private Point m_newPos = new Point(0, 0);

		// Token: 0x04000095 RID: 149
		private int m_newSubreportPageN = 0;

		// Token: 0x04000096 RID: 150
		private string m_curSubreportName = null;

		// Token: 0x04000097 RID: 151
		private Point m_curPos = new Point(0, 0);

		// Token: 0x04000098 RID: 152
		private int m_curSubreportPageN = 0;
	}
}
