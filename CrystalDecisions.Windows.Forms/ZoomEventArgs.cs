using System;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000019 RID: 25
	public class ZoomEventArgs : ViewerEventArgs
	{
		// Token: 0x06000174 RID: 372 RVA: 0x00008822 File Offset: 0x00007822
		public ZoomEventArgs()
		{
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000883D File Offset: 0x0000783D
		public ZoomEventArgs(int oldZoomFactor, int newZoomFactor)
		{
			this.m_nNewZoomFactor = newZoomFactor;
			this.m_nOldZoomFactor = oldZoomFactor;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00008868 File Offset: 0x00007868
		public int NewZoomFactor
		{
			get
			{
				return this.m_nNewZoomFactor;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00008880 File Offset: 0x00007880
		public int CurrentZoomFactor
		{
			get
			{
				return this.m_nOldZoomFactor;
			}
		}

		// Token: 0x04000057 RID: 87
		private int m_nNewZoomFactor = 100;

		// Token: 0x04000058 RID: 88
		private int m_nOldZoomFactor = 100;
	}
}
