using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000C1 RID: 193
	public class HiddenAppointmentsEventArgs : EventArgs
	{
		// Token: 0x06000E3C RID: 3644 RVA: 0x0006B116 File Offset: 0x00069316
		internal HiddenAppointmentsEventArgs(DateTime date, ScheduleView view)
		{
			this.a = date;
			this.a = view;
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0006B12C File Offset: 0x0006932C
		public DateTime Date
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0006B134 File Offset: 0x00069334
		public ScheduleView ScheduleView
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000706 RID: 1798
		private DateTime a;

		// Token: 0x04000707 RID: 1799
		private ScheduleView a;
	}
}
