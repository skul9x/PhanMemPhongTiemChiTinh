using System;

namespace CrystalDecisions.Web
{
	// Token: 0x02000011 RID: 17
	public class ZoomEventArgs : ViewerEventArgs
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00003FAC File Offset: 0x00002FAC
		public ZoomEventArgs()
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003FC7 File Offset: 0x00002FC7
		public ZoomEventArgs(int oldZoomFactor, int newZoomFactor)
		{
			this.m_nNewZoomFactor = newZoomFactor;
			this.m_nOldZoomFactor = oldZoomFactor;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003FF0 File Offset: 0x00002FF0
		public int NewZoomFactor
		{
			get
			{
				return this.m_nNewZoomFactor;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004008 File Offset: 0x00003008
		public int CurrentZoomFactor
		{
			get
			{
				return this.m_nOldZoomFactor;
			}
		}

		// Token: 0x04000091 RID: 145
		private int m_nNewZoomFactor = 100;

		// Token: 0x04000092 RID: 146
		private int m_nOldZoomFactor = 100;
	}
}
