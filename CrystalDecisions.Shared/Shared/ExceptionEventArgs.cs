using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000DE RID: 222
	[CLSCompliant(true)]
	public class ExceptionEventArgs : EventArgs
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x00008D42 File Offset: 0x00007D42
		public ExceptionEventArgs()
		{
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00008D62 File Offset: 0x00007D62
		public ExceptionEventArgs(Exception e)
		{
			this.m_Exception = e;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00008D8C File Offset: 0x00007D8C
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x00008DA4 File Offset: 0x00007DA4
		public bool Handled
		{
			get
			{
				return this.m_Handled;
			}
			set
			{
				this.m_Handled = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00008DB0 File Offset: 0x00007DB0
		public Exception Exception
		{
			get
			{
				return this.m_Exception;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00008DC8 File Offset: 0x00007DC8
		// (set) Token: 0x060002BC RID: 700 RVA: 0x00008DE0 File Offset: 0x00007DE0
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

		// Token: 0x04000BC8 RID: 3016
		private bool m_Handled = false;

		// Token: 0x04000BC9 RID: 3017
		private Exception m_Exception = null;

		// Token: 0x04000BCA RID: 3018
		private object m_UserData = null;
	}
}
