using System;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200001C RID: 28
	public class ExceptionEventArgs : ViewerEventArgs
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00008C23 File Offset: 0x00007C23
		public ExceptionEventArgs()
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00008C3C File Offset: 0x00007C3C
		public ExceptionEventArgs(Exception e)
		{
			this.m_eException = e;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00008C5C File Offset: 0x00007C5C
		public Exception Exception
		{
			get
			{
				return this.m_eException;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00008C74 File Offset: 0x00007C74
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00008C8C File Offset: 0x00007C8C
		public object UserData
		{
			get
			{
				return this.m_UserData;
			}
			set
			{
				this.m_UserData = value;
			}
		}

		// Token: 0x04000067 RID: 103
		private Exception m_eException = null;

		// Token: 0x04000068 RID: 104
		private object m_UserData = null;
	}
}
